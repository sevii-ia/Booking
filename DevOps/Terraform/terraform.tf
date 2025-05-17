//configure the aws provider
provider "aws" {
    region = "eu-north-1"
    access_key = var.access_key
    secret_key = var.secret_key
}

//create ec2 instance
resource "aws_instance" "EC2_Instance" {
    availability_zone = "eu-north-1a"
    ami = "ami-09a9858973b288bdd"
    instance_type = "t3.micro"
    key_name = "Terraform"
    vpc_security_group_ids = [aws_security_group.EC2_Security_Group.id]

    root_block_device {
        volume_size = 15
        volume_type = "gp3"
    }

    provisioner "file" {
        source      = "install_jenkins.sh"
        destination = "/tmp/install_jenkins.sh"

        connection {
            type        = "ssh"
            user        = "ubuntu"
            private_key = file("Terraform.pem")
            host        = self.public_ip
        }
    }

    provisioner "remote-exec" {
        inline = [
            "chmod +x /tmp/install_jenkins.sh",
            "sudo /tmp/install_jenkins.sh",
        ]

        connection {
            type        = "ssh"
            user        = "ubuntu"
            private_key = file("Terraform.pem")
            host        = self.public_ip
        }
    }
}

resource "aws_eip_association" "eip_assoc" {
  instance_id   = aws_instance.EC2.Instance.id
  allocation_id = var.public_ip
}

// Create security group
resource "aws_security_group" "DefaultTerraformSG" {
  name        = "DefaultTerraformSG"
  description = "Allow 22, 80, 443, 1433, 5034, 8080 inbound traffic"
}

// Define the ingress rules
resource "aws_security_group_rule" "ingress_rules" {
  for_each = {
    "http"     = { from_port = 80,   to_port = 80,   description = "Allow HTTP" }
    "https"    = { from_port = 443,  to_port = 443,  description = "Allow HTTPS" }
    "jenkins"  = { from_port = 8080, to_port = 8080, description = "Allow Jenkins" }
    "mssql"    = { from_port = 1433, to_port = 1433, description = "Allow MSSQL" }
    "backend"  = { from_port = 5034, to_port = 5034, description = "Allow Backend" }
    "ssh"      = { from_port = 22,   to_port = 22,   description = "Allow SSH" }
  }
}


//create s3 bucket
resource "aws_s3_bucket" "my_bucket" {
  bucket = "my-bucket-vsevolod0823"
  tags = {
    Name = "My Terraform Bucket"
  }
}

resource "aws_s3_object" "object_folder" {
  bucket = aws_s3_bucket.my_bucket.id
  key    = "myfolder-test/"
  content = ""
  tags = {
    Name = "My Folder"
  }
}

resource "aws_s3_object" "object_image" {
  bucket = aws_s3_bucket.my_bucket.id
  key    = "myfolder-test/devops.jpg"
  source = "devops.jpg"
  tags = {
    Name = "devops.jpg Image"
  }
}