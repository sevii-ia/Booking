# Security group for instances with inbound ports 80 and 443 and unrestricted egress.
resource "aws_security_group" "instance_sg" {
  name        = "instance_sg"
  vpc_id      = aws_vpc.main.id

  ingress {
    from_port   = 22
    to_port     = 22
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
    description = "SSH access"
  }

  ingress {
    from_port   = 80
    to_port     = 80
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
    description = "HTTP access"
  }

  ingress {
    from_port   = 443
    to_port     = 443
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
    description = "HTTPS access"
  }

  egress {
    from_port   = 0
    to_port     = 0
    protocol    = "-1"
    cidr_blocks = ["0.0.0.0/0"]
    description = "Allow all outbound traffic"
  }
}

# Public Application Load Balancer in public subnets with the security group attached.
resource "aws_lb" "app" {
  name               = "app-lb"
  internal           = false
  load_balancer_type = "application"
  security_groups    = [aws_security_group.instance_sg.id]
  subnets            = [aws_subnet.public_1.id, aws_subnet.public_2.id]
}

# Target group for the frontend on port 80 with a health check at the root path.
resource "aws_lb_target_group" "app_tg" {
  name     = "app-tg"
  port     = 80
  protocol = "HTTP"
  vpc_id   = aws_vpc.main.id
  health_check {
    path = "/"
    port = "80"
  }
}

# Frontend listener on port 80 forwarding requests to the target group.
resource "aws_lb_listener" "front_end" {
  load_balancer_arn = aws_lb.app.arn
  port              = "80"
  protocol          = "HTTP"

  default_action {
    type             = "forward"
    target_group_arn = aws_lb_target_group.app_tg.arn
  }
}

# Launch template defining the AMI, instance type, key, storage, network settings, and initialization script.
resource "aws_launch_template" "app" {
  name_prefix   = "app-"
  image_id      = "ami-09a9858973b288bdd"
  instance_type = "t3.medium"
  key_name = "Terraform"

  block_device_mappings {
    device_name = "/dev/sda1"

    ebs {
      volume_size = 15
      volume_type = "gp3"
    }
  }

  network_interfaces {
    security_groups = [aws_security_group.instance_sg.id]
    associate_public_ip_address = true
  }

  lifecycle {
    create_before_destroy = true
  }
  
  tag_specifications {
    resource_type = "instance"
    tags = {
      Name = "app"
    }
  }

  user_data = base64encode(<<-EOF
              #!/bin/bash
              sudo apt-get update -y
              sudo apt-get install -y curl unzip software-properties-common

              sudo wget https://s3.amazonaws.com/amazoncloudwatch-agent/ubuntu/amd64/latest/amazon-cloudwatch-agent.deb
              sudo dpkg -i amazon-cloudwatch-agent.deb

              sudo cat <<EOT > /opt/aws/amazon-cloudwatch-agent/bin/config.json
              {
              "metrics": {
                  "metrics_collected": {
                  "mem": {
                      "measurement": [
                      "mem_used_percent"
                      ],
                      "metrics_collection_interval": 60
                  }
                  }
              }
              }
              EOT

              /opt/aws/amazon-cloudwatch-agent/bin/amazon-cloudwatch-agent-ctl \
              -a fetch-config -m ec2 -c file:/opt/aws/amazon-cloudwatch-agent/bin/config.json -s

              sudo apt-get install ca-certificates curl
              sudo install -m 0755 -d /etc/apt/keyrings
              sudo curl -fsSL https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc
              sudo chmod a+r /etc/apt/keyrings/docker.asc

              # Add the repository to Apt sources:
              echo \
                "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.asc] https://download.docker.com/linux/ubuntu \
                $(. /etc/os-release && echo "$${UBUNTU_CODENAME:-$${VERSION_CODENAME}}") stable" | \
                sudo tee /etc/apt/sources.list.d/docker.list > /dev/null
              sudo apt-get update
              sudo apt-get install -y docker-ce

              sudo systemctl start docker
              sudo systemctl enable docker
              sleep 60

              echo "Git clone status: $?" >> /tmp/install.log
              sudo apt install git -y >> /tmp/install.log 2>&1
              git clone --branch main --single-branch https://github.com/sevii-ia/Booking.git >> /tmp/install.log 2>&1

              echo "Docker login status: $?" >> /tmp/install.log
              printf '%s' "${var.docker_password}" | sudo docker login --username "${var.dockerhub_username}" --password-stdin >> /tmp/install.log 2>&1

              echo "Docker build status: $?" >> /tmp/install.log
              sudo mv ./Booking/DevOps/Docker/Dockerfile ./Booking/Programmers/BookingApp/Dockerfile 2>&1
              sudo docker build -t livoapp ./Booking/Programmers/BookingApp/ >> /tmp/install.log 2>&1
              sudo docker tag livoapp vsevolod0823/livoapp:latest >> /tmp/install.log 2>&1
              sudo docker push vsevolod0823/livoapp:latest >> /tmp/install.log 2>&1
              sleep 30

              echo "Docker run status: $?" >> /tmp/install.log
              sudo docker run -d --restart=on-failure -v /Booking/Programmers/BookingApp/BookingApp/wwwroot:/app/wwwroot --name livoapp -p 80:8080 vsevolod0823/livoapp:latest >> /tmp/install.log 2>&1
              EOF
  )
}

# Auto Scaling group with one to two instances that maintains one instance after a failure.
resource "aws_autoscaling_group" "app" {
  vpc_zone_identifier = [aws_subnet.public_1.id, aws_subnet.public_2.id]
  desired_capacity    = 1
  max_size            = 2
  min_size            = 1

  launch_template {
    id      = aws_launch_template.app.id
    version = "$Latest"
  }

  target_group_arns = [aws_lb_target_group.app_tg.arn]

  health_check_type = "EC2"
}

# Auto Scaling policy for increasing the instance count.
resource "aws_autoscaling_policy" "scale_up" {
  name                   = "scale-up-policy"
  autoscaling_group_name = aws_autoscaling_group.app.name
  scaling_adjustment     = 1
  adjustment_type        = "ChangeInCapacity"
}

# Retrieve the Route 53 public zone for the configured domain.
data "aws_route53_zone" "livo" {
  name         = "livoapp.pp.ua"
  private_zone = false
}

# Create an A record for the root domain pointing to the ALB through an alias.
resource "aws_route53_record" "alb_alias" {
  zone_id = data.aws_route53_zone.livo.id
  name    = "livoapp.pp.ua"
  type    = "A"

  alias {
    name                   = aws_lb.app.dns_name
    zone_id                = aws_lb.app.zone_id
    evaluate_target_health = true
  }
}

# Output the ALB DNS name.
output "alb_dns_name" {
  value = aws_lb.app.dns_name
}

# Output the name servers assigned to the hosted zone.
output "livo_name_servers" {
  value       = data.aws_route53_zone.livo.name_servers
  description = "Name servers for livoapp.pp.ua"
}
