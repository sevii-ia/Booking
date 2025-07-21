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
    from_port   = 81
    to_port     = 81
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
    description = "Frontend HTTP access"
  }

  ingress {
    from_port   = 80
    to_port     = 80
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
    description = "Default HTTP access"
  }

  ingress {
    from_port   = 22
    to_port     = 22
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
    description = "SSH access"
  }

  ingress {
    from_port   = 5034
    to_port     = 5034
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
    description = "Backend HTTP access"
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

# Цільова група для фронтенду (порт 81) з перевіркою здоров’я на корені ("/")
resource "aws_lb_target_group" "app_tg" {
  name     = "app-tg"
  port     = 81
  protocol = "HTTP"
  vpc_id   = aws_vpc.main.id
  health_check {
    path = "/"
    port = "81"
  }
}

# Цільова група для бекенду (порт 5034) з перевіркою здоров’я на корені ("/")
resource "aws_lb_target_group" "backend_tg" {
  name     = "backend-tg"
  port     = 5034
  protocol = "HTTP"
  vpc_id   = aws_vpc.main.id
  health_check {
    path = "/"
    port = "5034"
  }
}

# Лістенер для фронтенду (порт 81), що пересилає запити в відповідну цільову групу
resource "aws_lb_listener" "front_end" {
  load_balancer_arn = aws_lb.app.arn
  port              = "81"
  protocol          = "HTTP"

  default_action {
    type             = "forward"
    target_group_arn = aws_lb_target_group.app_tg.arn
  }
}

# Лістенер для бекенду (порт 5034), що пересилає запити в відповідну цільову групу
resource "aws_lb_listener" "backend" {
  load_balancer_arn = aws_lb.app.arn
  port              = "5034"
  protocol          = "HTTP"

  default_action {
    type             = "forward"
    target_group_arn = aws_lb_target_group.backend_tg.arn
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

              echo "DNS status: $?" >> /tmp/install.log
              ALB_DNS="${aws_lb.app.dns_name}"
              echo "ALB DNS: $ALB_DNS" > /tmp/alb_dns.txt >> /tmp/install.log 2>&1

              echo "Git clone status: $?" >> /tmp/install.log
              git clone https://github.com/Cyber1993/cloud.git >> /tmp/install.log 2>&1

              echo "Change frontend status: $?" >> /tmp/install.log
              sudo sed -i "s/localhost/$ALB_DNS/g" ./cloud/FrontEnd/my-app/src/api/axios.js >> /tmp/install.log 2>&1
              sudo mv ./cloud/Dockerfile-front ./cloud/FrontEnd/my-app/Dockerfile >> /tmp/install.log 2>&1

              echo "Docker login status: $?" >> /tmp/install.log
              sudo docker login -u vsevolod0823 -p "${var.docker_password}" >> /tmp/install.log 2>&1

              echo "Docker build status: $?" >> /tmp/install.log
              sudo docker build -t frontendtest ./cloud/FrontEnd/my-app/ >> /tmp/install.log 2>&1
              sudo docker tag frontendtest vsevolod0823/booking:frontendtest >> /tmp/install.log 2>&1
              sudo docker push vsevolod0823/booking:frontendtest >> /tmp/install.log 2>&1

              echo "Docker run status: $?" >> /tmp/install.log
              sudo docker run -d --restart=on-failure --name backendtest -p 5034:5034 vsevolod0823/booking:backendtest >> /tmp/install.log 2>&1
              sudo docker run -d --restart=on-failure --name frontendtest -p 81:80 vsevolod0823/booking:frontendtest >> /tmp/install.log 2>&1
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
    aws_lb_target_group.app_tg.arn,
    aws_lb_target_group.backend_tg.arn
  ]
  health_check_type = "EC2"

  force_delete = "true"
}

resource "aws_autoscaling_policy" "scale_up" {
  name                   = "scale-up-policy"
  autoscaling_group_name = aws_autoscaling_group.app.name
  scaling_adjustment     = 1
  adjustment_type        = "ChangeInCapacity"
}

output "alb_dns_name" {
  value = aws_lb.app.dns_name
}
