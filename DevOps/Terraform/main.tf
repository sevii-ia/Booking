resource "aws_instance" "EC2_Instance_Jenkins" {
    tags = {
    Name = "Jenkins"
    }
    availability_zone = "eu-north-1a"
    ami = "ami-09a9858973b288bdd"
    instance_type = "t3.micro"
    key_name = "Terraform"
    vpc_security_group_ids = [aws_security_group.custom["jenkins"].id]
    subnet_id                   = aws_subnet.public_1.id
    iam_instance_profile = aws_iam_instance_profile.ec2_cloudwatch_profile.name

    depends_on = [
      aws_security_group.custom
    ]

    root_block_device {
        volume_size = 15
        volume_type = "gp3"
    }

    provisioner "file" {
        source      = "Files/install_apps.sh"
        destination = "/tmp/install_apps.sh"

        connection {
            type        = "ssh"
            user        = "ubuntu"
            private_key = file("Terraform.pem")
            host        = self.public_ip
        }
    }

    provisioner "file" {
        source      = "Files/id_ed25519"
        destination = "/tmp/id_ed25519"

        connection {
            type        = "ssh"
            user        = "ubuntu"
            private_key = file("Terraform.pem")
            host        = self.public_ip
        }
    }

    provisioner "file" {
        source      = "Files/id_ed25519.pub"
        destination = "/tmp/id_ed25519.pub"

        connection {
            type        = "ssh"
            user        = "ubuntu"
            private_key = file("Terraform.pem")
            host        = self.public_ip
        }
    }

    provisioner "remote-exec" {
        inline = [
            "sudo chmod +x /tmp/install_apps.sh",
            "sudo sed -i 's/\r$//' /tmp/install_apps.sh",
            "sudo sh /tmp/install_apps.sh"
        ]

        connection {
            type        = "ssh"
            user        = "ubuntu"
            private_key = file("Terraform.pem")
            host        = self.public_ip
        }
    }
}

resource "aws_instance" "EC2_Instance_MySQL" {
    tags = {
    Name = "MySQL"
    }
    availability_zone = "eu-north-1a"
    ami = "ami-09a9858973b288bdd"
    instance_type = "t3.micro"
    key_name = "Terraform"
    vpc_security_group_ids = [aws_security_group.custom["mysql"].id]
    subnet_id                   = aws_subnet.public_1.id
    private_ip        = "10.0.1.10"
    iam_instance_profile = aws_iam_instance_profile.ec2_cloudwatch_profile.name

    depends_on = [
      aws_security_group.custom
    ]

    root_block_device {
        volume_size = 15
        volume_type = "gp3"
    }

    provisioner "remote-exec" {
        inline = [
            "sudo apt update",
            "sudo apt install -y docker.io",
            "sudo systemctl start docker",
            "sudo systemctl enable docker",
            "sudo docker run -v /opt/mssql:/var/opt/mssql -e \"ACCEPT_EULA=Y\" -e \"MSSQL_SA_PASSWORD=<DATABASE_PASSWORD>" -p 1433:1433 --name sql111 --hostname sql1 -d mcr.microsoft.com/mssql/server:2022-latest"
        ]

        connection {
            type        = "ssh"
            user        = "ubuntu"
            private_key = file("Terraform.pem")
            host        = self.public_ip
        }
    }
}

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

resource "aws_internet_gateway" "main" {
  vpc_id = aws_vpc.main.id
  tags   = { Name = "main-igw" }
}

resource "aws_route_table" "public" {
  vpc_id = aws_vpc.main.id
  route {
    cidr_block = "0.0.0.0/0"
    gateway_id = aws_internet_gateway.main.id
  }
  tags = { Name = "public-rt" }
}

resource "aws_route_table_association" "public_1" {
  subnet_id      = aws_subnet.public_1.id
  route_table_id = aws_route_table.public.id
}

resource "aws_route_table_association" "public_2" {
  subnet_id      = aws_subnet.public_2.id
  route_table_id = aws_route_table.public.id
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
      ports       = [80, 443, 5034]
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

  user_data = base64encode(<<EOF
#!/bin/bash
sudo apt update

sudo yum install -y amazon-cloudwatch-agent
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
sudo /opt/aws/amazon-cloudwatch-agent/bin/amazon-cloudwatch-agent-ctl \
  -a fetch-config -m ec2 -c file:/opt/aws/amazon-cloudwatch-agent/bin/config.json -s

sudo apt install -y docker.io
sudo systemctl start docker
sudo systemctl enable docker

sudo docker run -d -p 5034:5034 vsevolod0823/booking:backend
sudo docker run -d -p 81:80 vsevolod0823/booking:frontend
EOF
  )
}

resource "aws_autoscaling_group" "app_asg" {
  name                = "app-asg"
  max_size            = 3
  min_size            = 1
  desired_capacity    = 1
  vpc_zone_identifier = [aws_subnet.public_1.id, aws_subnet.public_2.id]
  launch_template {
    id      = aws_launch_template.app.id
    version = "$Latest"
  }
  tag {
    key                 = "Name"
    value               = "app-instance"
    propagate_at_launch = true
  }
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

resource "aws_lb_target_group" "app_tg" {
  name        = "app-tg"
  port        = 80
  protocol    = "HTTP"
  vpc_id      = aws_vpc.main.id
  target_type = "instance"
  health_check {
    path = "/"
    port = "80"
  }
}

resource "aws_lb_listener" "app_listener" {
  load_balancer_arn = aws_lb.app_alb.arn
  port              = "80"
  protocol          = "HTTP"
  default_action {
    type             = "forward"
    target_group_arn = aws_lb_target_group.app_tg.arn
  }
}

resource "aws_autoscaling_attachment" "asg_alb" {
  autoscaling_group_name = aws_autoscaling_group.app_asg.id
  lb_target_group_arn   = aws_lb_target_group.app_tg.arn
}

output "alb_dns_name" {
  description = "DNS name of the Application Load Balancer"
  value       = aws_lb.app_alb.dns_name
}