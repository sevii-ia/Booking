resource "aws_vpc" "main" {
  cidr_block           = "10.0.0.0/16"
  enable_dns_support   = true
  enable_dns_hostnames = true
  tags = { Name = "main-vpc" }
}

resource "aws_subnet" "public_1" {
  vpc_id                  = aws_vpc.main.id
  cidr_block              = "10.0.1.0/24"
  availability_zone       = "eu-north-1a"
  map_public_ip_on_launch = true
  tags = { Name = "public-subnet-1" }
}

resource "aws_subnet" "public_2" {
  vpc_id                  = aws_vpc.main.id
  cidr_block              = "10.0.2.0/24"
  availability_zone       = "eu-north-1b"
  map_public_ip_on_launch = true
  tags = { Name = "public-subnet-2" }
}

resource "aws_subnet" "private_1" {
  vpc_id                  = aws_vpc.main.id
  cidr_block              = "10.0.11.0/24"
  availability_zone       = "eu-north-1a"
  map_public_ip_on_launch = false
  tags = { Name = "private-subnet-1" }
}

resource "aws_subnet" "private_2" {
  vpc_id                  = aws_vpc.main.id
  cidr_block              = "10.0.12.0/24"
  availability_zone       = "eu-north-1b"
  map_public_ip_on_launch = false
  tags = { Name = "private-subnet-2" }
}

resource "aws_internet_gateway" "main" {
  vpc_id = aws_vpc.main.id
  tags   = { Name = "main-igw" }
}

resource "aws_eip" "nat" {
  domain = "vpc"
}

resource "aws_nat_gateway" "gw" {
  allocation_id = aws_eip.nat.id
  subnet_id     = aws_subnet.public_1.id
  depends_on    = [aws_internet_gateway.main]
}

resource "aws_route_table" "public" {
  vpc_id = aws_vpc.main.id
  route {
    cidr_block = "0.0.0.0/0"
    gateway_id = aws_internet_gateway.main.id
  }
  tags = { Name = "public-rt" }
}

resource "aws_route_table" "private" {
  vpc_id = aws_vpc.main.id
  route {
    cidr_block     = "0.0.0.0/0"
    nat_gateway_id = aws_nat_gateway.gw.id
  }
  tags = { Name = "private-rt" }
}

resource "aws_route_table_association" "public_1" {
  subnet_id      = aws_subnet.public_1.id
  route_table_id = aws_route_table.public.id
}

resource "aws_route_table_association" "public_2" {
  subnet_id      = aws_subnet.public_2.id
  route_table_id = aws_route_table.public.id
}

resource "aws_route_table_association" "private_1" {
  subnet_id      = aws_subnet.private_1.id
  route_table_id = aws_route_table.private.id
}

resource "aws_route_table_association" "private_2" {
  subnet_id      = aws_subnet.private_2.id
  route_table_id = aws_route_table.private.id
}

locals {
  sg_configs = {
    jenkins = {
      name        = "jenkins-sg"
      description = "Jenkins SG"
      ports       = [22, 8080]
    }
    mysql = {
      name        = "mysql-sg"
      description = "MySQL SG"
      ports       = [22, 1433]
    }
    app = {
      name        = "app-sg"
      description = "App SG"
      ports       = [80, 81, 443, 5034]
    }
  }
}

resource "aws_security_group" "custom" {
  for_each    = local.sg_configs
  name        = each.value.name
  description = each.value.description
  vpc_id      = aws_vpc.main.id
}

resource "aws_security_group_rule" "custom_ingress" {
  for_each = {
    for pair in flatten([
      for sg_key, sg in local.sg_configs : [
        for port in sg.ports : {
          sg_key = sg_key
          port   = port
        }
      ]
    ]) : "${pair.sg_key}-${pair.port}" => pair
  }
  type              = "ingress"
  from_port         = each.value.port
  to_port           = each.value.port
  protocol          = "tcp"
  cidr_blocks       = ["0.0.0.0/0"]
  security_group_id = aws_security_group.custom[each.value.sg_key].id
}

resource "aws_security_group_rule" "custom_egress" {
  for_each          = aws_security_group.custom
  type              = "egress"
  from_port         = 0
  to_port           = 0
  protocol          = "-1"
  cidr_blocks       = ["0.0.0.0/0"]
  security_group_id = each.value.id
}

resource "aws_launch_template" "app" {
  name_prefix   = "app-"
  image_id      = "ami-09a9858973b288bdd"
  instance_type = "t3.micro"
  key_name      = "Terraform"
  vpc_security_group_ids = [aws_security_group.custom["app"].id]

  iam_instance_profile {
    name = aws_iam_instance_profile.ec2_cloudwatch_profile.name
  }

  block_device_mappings {
    device_name = "/dev/xvda"
    ebs {
      volume_size = 20
      volume_type = "gp2"
      delete_on_termination = true
    }
  }

  user_data = base64encode(<<-EOF
#!/bin/bash
set -e

apt-get update -y
apt-get install -y curl unzip software-properties-common

cd /tmp
wget https://s3.amazonaws.com/amazoncloudwatch-agent/ubuntu/amd64/latest/amazon-cloudwatch-agent.deb
dpkg -i amazon-cloudwatch-agent.deb

cat <<EOT > /opt/aws/amazon-cloudwatch-agent/bin/config.json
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

curl -fsSL https://download.docker.com/linux/ubuntu/gpg | apt-key add -
add-apt-repository \
  "deb [arch=amd64] https://download.docker.com/linux/ubuntu \
  $(lsb_release -cs) \
  stable"

apt-get update -y
apt-get install -y docker-ce

systemctl start docker
systemctl enable docker

git clone https://github.com/sevii-ia/Booking.git
sudo sed -i 's/10.10.13.27/10.0.1.10/g' /var/lib/jenkins/workspace/Start_System/Booking/DevOps/Test/BackEnd/Amazon-clone/ShopApi/appsettings.json
sudo mv /var/lib/jenkins/workspace/Start_System/Booking/Dockerfile-bek /var/lib/jenkins/workspace/Start_System/Booking/DevOps/Test/BackEnd/Amazon-clone/Dockerfile
sudo mv /var/lib/jenkins/workspace/Start_System/Booking/Dockerfile-front /var/lib/jenkins/workspace/Start_System/Booking/DevOps/Test/FrontEnd/my-app/Dockerfile

docker run -d -p 5034:5034 vsevolod0823/booking:backendtest
docker run -d -p 81:80 vsevolod0823/booking:frontendtest
EOF
  )
}

resource "aws_autoscaling_group" "app_asg" {
  name                = "app-asg"
  max_size            = 3
  min_size            = 1
  desired_capacity    = 1
  vpc_zone_identifier = [aws_subnet.private_1.id, aws_subnet.private_2.id]
  launch_template {
    id      = aws_launch_template.app.id
    version = "$Latest"
  }
  target_group_arns = [
    aws_lb_target_group.app_tg_80.arn,
    aws_lb_target_group.app_tg_81.arn,
    aws_lb_target_group.app_tg_5034.arn
  ]
  tag {
    key                 = "Name"
    value               = "app-instance"
    propagate_at_launch = true
  }
  force_delete = true
}

resource "aws_autoscaling_policy" "scale_out" {
  name                   = "scale-out"
  scaling_adjustment     = 1
  adjustment_type        = "ChangeInCapacity"
  cooldown               = 300
  autoscaling_group_name = aws_autoscaling_group.app_asg.name
}

resource "aws_lb" "app_alb" {
  name               = "app-alb"
  internal           = false
  load_balancer_type = "application"
  security_groups    = [aws_security_group.custom["app"].id]
  subnets            = [aws_subnet.public_1.id, aws_subnet.public_2.id]
}

resource "aws_lb_target_group" "app_tg_80" {
  name        = "app-tg-80"
  port        = 80
  protocol    = "HTTP"
  vpc_id      = aws_vpc.main.id
  target_type = "instance"
  health_check {
    path = "/"
    port = "80"
  }
}

resource "aws_lb_target_group" "app_tg_81" {
  name        = "app-tg-81"
  port        = 81
  protocol    = "HTTP"
  vpc_id      = aws_vpc.main.id
  target_type = "instance"
  health_check {
    path = "/"
    port = "81"
  }
}

resource "aws_lb_target_group" "app_tg_5034" {
  name        = "app-tg-5034"
  port        = 5034
  protocol    = "HTTP"
  vpc_id      = aws_vpc.main.id
  target_type = "instance"
  health_check {
    path = "/"
    port = "5034"
  }
}

resource "aws_lb_listener" "app_listener_80" {
  load_balancer_arn = aws_lb.app_alb.arn
  port              = "80"
  protocol          = "HTTP"
  default_action {
    type             = "forward"
    target_group_arn = aws_lb_target_group.app_tg_80.arn
  }
}

resource "aws_lb_listener" "app_listener_81" {
  load_balancer_arn = aws_lb.app_alb.arn
  port              = "81"
  protocol          = "HTTP"
  default_action {
    type             = "forward"
    target_group_arn = aws_lb_target_group.app_tg_81.arn
  }
}

resource "aws_lb_listener" "app_listener_5034" {
  load_balancer_arn = aws_lb.app_alb.arn
  port              = "5034"
  protocol          = "HTTP"
  default_action {
    type             = "forward"
    target_group_arn = aws_lb_target_group.app_tg_5034.arn
  }
}

output "alb_dns_name" {
  description = "DNS name of the Application Load Balancer"
  value       = aws_lb.app_alb.dns_name
}