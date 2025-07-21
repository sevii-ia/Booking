# Створення двох Security Groups:
# - Для Jenkins (з портами 22, 8080)
# - Для MySQL (з портами 22, 1433)
resource "aws_security_group" "custom" {
  for_each = {
    jenkins = "Jenkins SG"
    mysql   = "MySQL SG"
  }
  name        = each.value
  description = "Custom security group for ${each.key}"
  vpc_id      = aws_vpc.main.id

  # Вхідні правила для Jenkins
  dynamic "ingress" {
    for_each = each.key == "jenkins" ? [22, 8080] : []
    content {
      from_port   = ingress.value
      to_port     = ingress.value
      protocol    = "tcp"
      cidr_blocks = ["0.0.0.0/0"]
      description = "Allow ${ingress.value} TCP traffic for Jenkins"
    }
  }

  # Вхідні правила для MySQL
  dynamic "ingress" {
    for_each = each.key == "mysql" ? [22, 1433] : []
    content {
      from_port   = ingress.value
      to_port     = ingress.value
      protocol    = "tcp"
      cidr_blocks = ["0.0.0.0/0"]
      description = "Allow ${ingress.value} TCP traffic for MySQL"
    }
  }

  # Вихідні правила — дозволити весь трафік
  egress {
    from_port   = 0
    to_port     = 0
    protocol    = "-1"
    cidr_blocks = ["0.0.0.0/0"]
    description = "Allow all outbound traffic"
  }
}

# EC2 інстанс для Jenkins
resource "aws_instance" "EC2_Instance_Jenkins" {
    tags = {
      Name = "Jenkins"
    }
    availability_zone = "eu-north-1a"
    ami = "ami-09a9858973b288bdd"
    instance_type = "t3.medium"
    key_name = "Terraform"
    vpc_security_group_ids = [aws_security_group.custom["jenkins"].id]
    subnet_id = aws_subnet.public_1.id
    iam_instance_profile = aws_iam_instance_profile.ec2_cloudwatch_profile.name

    # Залежність — інстанс створюється після SG
    depends_on = [
      aws_security_group.custom
    ]

    # Основний диск
    root_block_device {
        volume_size = 15
        volume_type = "gp3"
    }

    # Завантаження скриптів та SSH ключів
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
        source      = "Files/.env"
        destination = "/tmp/.env"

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

    # Запуск скрипта встановлення Jenkins і додатків
    provisioner "remote-exec" {
        inline = [
            "sudo chmod +x /tmp/install_apps.sh",
            "sudo sed -i 's/\r$//' /tmp/install_apps.sh",
            "sudo sed -i 's/\r$//' /tmp/.env",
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

# EC2 інстанс для MySQL
resource "aws_instance" "EC2_Instance_MySQL" {
    count = var.create_mysql_instance ? 1 : 0
    tags = {
      Name = "MySQL"
    }
    availability_zone = "eu-north-1a"
    ami = "ami-09a9858973b288bdd"
    instance_type = "t3.medium"
    key_name = "Terraform"
    vpc_security_group_ids = [aws_security_group.custom["mysql"].id]
    subnet_id = aws_subnet.public_1.id
    private_ip = "192.168.1.60"
    iam_instance_profile = aws_iam_instance_profile.ec2_cloudwatch_profile.name

    # Залежність — інстанс створюється після SG
    depends_on = [
      aws_security_group.custom
    ]

    # Основний диск
    root_block_device {
        volume_size = 15
        volume_type = "gp3"
    }

    # Завантаження скрипта встановлення MySQL
    provisioner "file" {
        source      = "Files/install_mysql.sh"
        destination = "/tmp/install_mysql.sh"

        connection {
            type        = "ssh"
            user        = "ubuntu"
            private_key = file("Terraform.pem")
            host        = self.public_ip
        }
    }

    # Запуск скрипта встановлення MySQL
    provisioner "remote-exec" {
        inline = [
            "sudo chmod +x /tmp/install_mysql.sh",
            "sudo sed -i 's/\r$//' /tmp/install_mysql.sh",
            "sudo sh /tmp/install_mysql.sh"
        ]

        connection {
            type        = "ssh"
            user        = "ubuntu"
            private_key = file("Terraform.pem")
            host        = self.public_ip
        }
    }
}
