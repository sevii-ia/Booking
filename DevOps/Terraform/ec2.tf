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

        provisioner "file" {
        source      = "Files/install_docker.sh"
        destination = "/tmp/install_docker.sh"

        connection {
            type        = "ssh"
            user        = "ubuntu"
            private_key = file("Terraform.pem")
            host        = self.public_ip
        }
    }

    provisioner "remote-exec" {
        inline = [
            "sudo chmod +x /tmp/install_docker.sh",
            "sudo sed -i 's/\r$//' /tmp/install_docker.sh",
            "sudo sh /tmp/install_docker.sh"
        ]

        connection {
            type        = "ssh"
            user        = "ubuntu"
            private_key = file("Terraform.pem")
            host        = self.public_ip
        }
    }
}