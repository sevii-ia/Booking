# Security Group для Jenkins
resource "aws_security_group" "jenkins_sg" {
  name        = "jenkins_sg"
  description = "Security group for Jenkins"
  vpc_id      = aws_vpc.main.id

  ingress {
    from_port   = 22
    to_port     = 22
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
    description = "SSH access"
  }

  ingress {
    from_port   = 8080
    to_port     = 8080
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
    description = "Allow Jenkins traffic on 8080"
  }

  egress {
    from_port   = 0
    to_port     = 0
    protocol    = "-1"
    cidr_blocks = ["0.0.0.0/0"]
    description = "Allow all outbound traffic"
  }
}

# Security Group для MySQL
resource "aws_security_group" "mysql_sg" {
  name        = "mysql_sg"
  description = "Security group for MySQL"
  vpc_id      = aws_vpc.main.id

  ingress {
    from_port   = 22
    to_port     = 22
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
    description = "SSH access"
  }

  ingress {
    from_port   = 1433
    to_port     = 1433
    protocol    = "tcp"
    security_groups = [aws_security_group.instance_sg.id]
    #cidr_blocks = ["0.0.0.0/0"]
    description = "Allow MySQL traffic on 1433"
  }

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
    vpc_security_group_ids = [aws_security_group.jenkins_sg.id]
    subnet_id = aws_subnet.public_1.id
    iam_instance_profile = aws_iam_instance_profile.ec2_cloudwatch_profile.name

    depends_on = [aws_security_group.jenkins_sg]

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

# EC2 інстанс Bastion Host
resource "aws_instance" "bastion" {
  ami                         = "ami-09a9858973b288bdd"
  instance_type               = "t3.micro"
  subnet_id                   = aws_subnet.public_1.id
  key_name                    = "Terraform"
  associate_public_ip_address = true
  vpc_security_group_ids      = [aws_security_group.instance_sg.id]

  tags = {
    Name = "BastionHost"
  }
}

# EC2 інстанс для MySQL
resource "aws_instance" "EC2_Instance_MySQL" {
    tags = {
      Name = "MySQL"
    }
    availability_zone = "eu-north-1a"
    ami = "ami-09a9858973b288bdd"
    instance_type = "t3.medium"
    key_name = "Terraform"
    vpc_security_group_ids = [aws_security_group.mysql_sg.id]
    subnet_id = aws_subnet.private_1.id
    private_ip = "192.168.1.132"
    iam_instance_profile = aws_iam_instance_profile.ec2_cloudwatch_profile.name

    depends_on = [aws_security_group.mysql_sg]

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
            type                = "ssh"
            user                = "ubuntu"
            private_key         = file("Terraform.pem")
            host                = self.private_ip
            bastion_host        = aws_instance.bastion.public_ip
            bastion_user        = "ubuntu"
            bastion_private_key = file("Terraform.pem")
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
            type                = "ssh"
            user                = "ubuntu"
            private_key         = file("Terraform.pem")
            host                = self.private_ip
            bastion_host        = aws_instance.bastion.public_ip
            bastion_user        = "ubuntu"
            bastion_private_key = file("Terraform.pem")
        }
    }
}