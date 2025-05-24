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
    vpc_security_group_ids = [aws_security_group.Default_Traffic.id]
    iam_instance_profile = aws_iam_instance_profile.ec2_cloudwatch_profile.name

    depends_on = [
      aws_security_group.Default_Traffic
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

// Create security group
resource "aws_security_group" "Default_Traffic" {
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

  type             = "ingress"
  from_port        = each.value.from_port
  to_port          = each.value.to_port
  protocol         = "tcp"
  cidr_blocks      = ["0.0.0.0/0"]
  security_group_id = aws_security_group.Default_Traffic.id
}

resource "aws_security_group_rule" "egress_rule" {
  type              = "egress"
  from_port         = 0
  to_port           = 0
  protocol          = "-1"
  cidr_blocks       = ["0.0.0.0/0"]
  security_group_id = aws_security_group.Default_Traffic.id
}

variable "users" {
  description = "Map of users and their roles"
  type = map(string)
  default = {
    "Sasha"   = "admins"
    "Dima"     = "billing"
    "Vitaliy" = "manager"
  }
}

locals {
  role_policies = {
    admins  = "arn:aws:iam::aws:policy/AdministratorAccess"
    billing = "arn:aws:iam::aws:policy/job-function/Billing"
    manager = "arn:aws:iam::aws:policy/IAMUserChangePassword"
  }
}

//Generation of unique passwords
resource "random_password" "user_passwords" {
  for_each = var.users
  length   = 16
  special  = true
}

//Creating an IAM user
resource "aws_iam_user" "users" {
  for_each = var.users
  name     = each.key
}

//Creating a login with a password
resource "aws_iam_user_login_profile" "login_profiles" {
  for_each                = aws_iam_user.users
  user                    = each.value.name
  password_reset_required = true
}

//Binding policies to users
resource "aws_iam_user_policy_attachment" "user_policies" {
  for_each   = var.users
  user       = each.key
  policy_arn = local.role_policies[each.value]
  depends_on = [aws_iam_user.users]
}

//Output to file
resource "local_file" "credentials_file" {
  filename = "${path.module}/user_credentials.txt"

  content = join("\n", [
    for user in keys(var.users) :
    "${user}: ${random_password.user_passwords[user].result}"
  ])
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
  source = "Files/devops.jpg"
  tags = {
    Name = "devops.jpg Image"
  }
}

// CloudWatch Log Group
resource "aws_cloudwatch_log_group" "ec2_log_group" {
  name              = "/ec2/instance/logs"
  retention_in_days = 7
}

// IAM Role для EC2 для CloudWatch
resource "aws_iam_role" "ec2_cloudwatch_role" {
  name = "ec2-cloudwatch-role"

  assume_role_policy = jsonencode({
    Version = "2012-10-17"
    Statement = [{
      Effect = "Allow"
      Principal = {
        Service = "ec2.amazonaws.com"
      }
      Action = "sts:AssumeRole"
    }]
  })
}

resource "aws_iam_role_policy_attachment" "cloudwatch_attach" {
  role       = aws_iam_role.ec2_cloudwatch_role.name
  policy_arn = "arn:aws:iam::aws:policy/CloudWatchAgentServerPolicy"
}

resource "aws_iam_instance_profile" "ec2_cloudwatch_profile" {
  name = "ec2-cloudwatch-profile"
  role = aws_iam_role.ec2_cloudwatch_role.name
}

// CloudWatch Metric Filter для підрахунку ERROR у логах
resource "aws_cloudwatch_log_metric_filter" "error_count" {
  name           = "ErrorCount"
  log_group_name = aws_cloudwatch_log_group.ec2_log_group.name
  pattern        = "ERROR"

  metric_transformation {
    name      = "ErrorCount"
    namespace = "EC2App"
    value     = "1"
  }
}

// CloudWatch Dashboard з графіком помилок
resource "aws_cloudwatch_dashboard" "main" {
  dashboard_name = "EC2LogsDashboard"
  dashboard_body = jsonencode({
    widgets = [
      {
        type = "metric"
        x = 0
        y = 0
        width = 12
        height = 6
        properties = {
          metrics = [
            [ "EC2App", "ErrorCount" ]
          ]
          period = 300
          stat = "Sum"
          region = "eu-north-1"
          title = "Error Count in Logs"
        }
      }
    ]
  })
}

resource "aws_cloudwatch_metric_alarm" "apache2_down" {
  alarm_name          = "apache2-down"
  comparison_operator = "LessThanThreshold"
  evaluation_periods  = 1
  metric_name         = "procstat_pid_count"
  namespace           = "CWAgent"
  period              = 60
  statistic           = "Average"
  threshold           = 1
  alarm_description   = "Apache2 process is not running"
  dimensions = {
    InstanceId = aws_instance.EC2_Instance.id
    pattern    = "apache2"
  }
}

resource "aws_cloudwatch_metric_alarm" "docker_down" {
  alarm_name          = "docker-down"
  comparison_operator = "LessThanThreshold"
  evaluation_periods  = 1
  metric_name         = "procstat_pid_count"
  namespace           = "CWAgent"
  period              = 60
  statistic           = "Average"
  threshold           = 1
  alarm_description   = "Docker process is not running"
  dimensions = {
    InstanceId = aws_instance.EC2_Instance.id
    pattern    = "dockerd"
  }
}

resource "aws_cloudwatch_metric_alarm" "jenkins_down" {
  alarm_name          = "jenkins-down"
  comparison_operator = "LessThanThreshold"
  evaluation_periods  = 1
  metric_name         = "procstat_pid_count"
  namespace           = "CWAgent"
  period              = 60
  statistic           = "Average"
  threshold           = 1
  alarm_description   = "Jenkins process is not running"
  dimensions = {
    InstanceId = aws_instance.EC2_Instance.id
    pattern    = "jenkins"
  }
}

