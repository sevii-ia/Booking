# Створення VPC з CIDR блоком 192.168.1.0/24 для ізольованої мережі додатку
resource "aws_vpc" "main" {
  cidr_block = "192.168.1.0/24"

  tags = {
    Name        = "main-vpc"
    Description = "VPC for main infrastructure"
  }
}

# Публічні підмережі у двох зонах доступності з автоматичним призначенням публічних IP
resource "aws_subnet" "public_1" {
  vpc_id                  = aws_vpc.main.id
  cidr_block              = "192.168.1.0/26"
  availability_zone       = "eu-north-1a"
  map_public_ip_on_launch = true

  tags = {
    Name        = "public-subnet-1"
    Description = "Public Subnet 1 in eu-north-1a"
  }
}

resource "aws_subnet" "public_2" {
  vpc_id                  = aws_vpc.main.id
  cidr_block              = "192.168.1.64/26"
  availability_zone       = "eu-north-1b"
  map_public_ip_on_launch = true

  tags = {
    Name        = "public-subnet-2"
    Description = "Public Subnet 2 in eu-north-1b"
  }
}

# Приватні підмережі у двох зонах доступності без публічного IP
resource "aws_subnet" "private_1" {
  vpc_id            = aws_vpc.main.id
  cidr_block        = "192.168.1.128/26"
  availability_zone = "eu-north-1a"

  tags = {
    Name        = "private-subnet-1"
    Description = "Private Subnet 1 in eu-north-1a"
  }
}

resource "aws_subnet" "private_2" {
  vpc_id            = aws_vpc.main.id
  cidr_block        = "192.168.1.192/26"
  availability_zone = "eu-north-1b"

  tags = {
    Name        = "private-subnet-2"
    Description = "Private Subnet 2 in eu-north-1b"
  }
}

# Інтернет-шлюз для надання доступу в інтернет публічним підмережам
resource "aws_internet_gateway" "gw" {
  vpc_id = aws_vpc.main.id

  tags = {
    Name        = "main-igw"
    Description = "Internet Gateway for public access"
  }
}

# Таблиця маршрутизації для публічних підмереж, яка направляє весь трафік в інтернет через інтернет-шлюз
resource "aws_route_table" "public" {
  vpc_id = aws_vpc.main.id

  tags = {
    Name        = "public-route-table"
    Description = "Route table for public subnets"
  }

  route {
    cidr_block = "0.0.0.0/0"
    gateway_id = aws_internet_gateway.gw.id
  }
}

# Прив’язка таблиці маршрутизації до публічних підмереж
resource "aws_route_table_association" "public_1" {
  subnet_id      = aws_subnet.public_1.id
  route_table_id = aws_route_table.public.id
}

resource "aws_route_table_association" "public_2" {
  subnet_id      = aws_subnet.public_2.id
  route_table_id = aws_route_table.public.id
}

# Група безпеки для інстансів з правилами дозволу входячого трафіку на порти 22, 80, 81, 5034 і відкритим виходом
resource "aws_security_group" "instance_sg" {
  name        = "instance_sg"
  vpc_id      = aws_vpc.main.id

  ingress {
    from_port   = 80
    to_port     = 80
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
    description = "Default HTTP access"
  }

  ingress {
    from_port   = 443
    to_port     = 443
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
    description = "Default HTTPS access"
  }

  ingress {
    from_port   = 22
    to_port     = 22
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
    description = "SSH access"
  }

  egress {
    from_port   = 0
    to_port     = 0
    protocol    = "-1"
    cidr_blocks = ["0.0.0.0/0"]
    description = "Allow all outbound traffic"
  }
}

# Application Load Balancer, публічний, на публічних підмережах з підключеною групою безпеки
resource "aws_lb" "app" {
  name               = "app-lb"
  internal           = false
  load_balancer_type = "application"
  security_groups    = [aws_security_group.instance_sg.id]
  subnets            = [aws_subnet.public_1.id, aws_subnet.public_2.id]
}

# Цільова група для фронтенду (порт 80) з перевіркою здоров’я на корені ("/")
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

# Лістенер для фронтенду (порт 80), що пересилає запити в відповідну цільову групу
resource "aws_lb_listener" "front_end" {
  load_balancer_arn = aws_lb.app.arn
  port              = "80"
  protocol          = "HTTP"

  default_action {
    type             = "forward"
    target_group_arn = aws_lb_target_group.app_tg.arn
  }
}

# Шаблон запуску EC2 інстансів з вказівкою образу, типу, ключа, диска, мережевих налаштувань, та скриптом ініціалізації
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
              git clone --branch dev --single-branch https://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@github.com/sevii-ia/Booking.git >> /tmp/install.log 2>&1

              echo "Docker login status: $?" >> /tmp/install.log
              sudo docker login -u vsevolod0823 -p "${var.docker_password}" >> /tmp/install.log 2>&1

              echo "Docker build status: $?" >> /tmp/install.log
              sudo mv ./Booking/DevOps/Docker/Dockerfile ./Booking/Programmers/BookingApp/Dockerfile 2>&1
              sudo docker build -t livoapp ./Booking/Programmers/BookingApp/ >> /tmp/install.log 2>&1
              sudo docker tag livoapp vsevolod0823/livoapp:latest >> /tmp/install.log 2>&1
              sudo docker push vsevolod0823/livoapp:latest >> /tmp/install.log 2>&1
              sleep 30

              echo "Docker run status: $?" >> /tmp/install.log
              sudo docker run -d --restart=on-failure -v /Programmers/BookingApp/BookingApp/wwwroot:/wwwroot --name livoapp -p 80:8080 vsevolod0823/livoapp:latest >> /tmp/install.log 2>&1
              EOF
  )
}

# Група автоскейлінгу з мінімум 1 інстансами і максимум 2, що підтримує 1 інстанс при виході з ладу
resource "aws_autoscaling_group" "app" {
  vpc_zone_identifier = [aws_subnet.public_1.id, aws_subnet.public_2.id]
  desired_capacity    = 1
  max_size            = 2
  min_size            = 1

  launch_template {
    id      = aws_launch_template.app.id
    version = "$Latest"
  }

  target_group_arns = [
    aws_lb_target_group.app_tg.arn
  ]
  health_check_type = "EC2"

  force_delete = "true"
}

# Політика автошкалування для збільшення кількості інстансів
resource "aws_autoscaling_policy" "scale_up" {
  name                   = "scale-up-policy"
  autoscaling_group_name = aws_autoscaling_group.app.name
  scaling_adjustment     = 1
  adjustment_type        = "ChangeInCapacity"
}

# Створює public hosted zone для домену livoapp.pp.ua в AWS Route53
resource "aws_route53_zone" "livo" {
  name    = "livoapp.pp.ua"
  comment = "Hosted zone for livoapp.pp.ua (managed by Terraform)"
  tags = {
    ManagedBy = "terraform"
    Project   = "livo"
  }
}

# Створює A-запис для кореневого домену, який вказує на ALB через alias
resource "aws_route53_record" "alb_alias" {
  zone_id = aws_route53_zone.livo.id
  name    = "livoapp.pp.ua"
  type    = "A"

  alias {
    name                   = aws_lb.app.dns_name
    zone_id                = aws_lb.app.zone_id
    evaluate_target_health = true
  }
}

# Вивід DNS-імені ALB (Application Load Balancer)
output "alb_dns_name" {
  value = aws_lb.app.dns_name
}

# Виводить список name servers, які призначені hosted zone
output "livo_name_servers" {
  value       = aws_route53_zone.livo.name_servers
  description = "Name servers for livoapp.pp.ua"
}