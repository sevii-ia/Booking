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

resource "random_password" "user_passwords" {
  for_each = var.users
  length   = 16
  special  = true
}

resource "aws_iam_user" "users" {
  for_each = var.users
  name     = each.key
}

resource "aws_iam_user_login_profile" "login_profiles" {
  for_each                = aws_iam_user.users
  user                    = each.value.name
  password_reset_required = true
}

resource "aws_iam_user_policy_attachment" "user_policies" {
  for_each   = var.users
  user       = each.key
  policy_arn = local.role_policies[each.value]
  depends_on = [aws_iam_user.users]
}

resource "local_file" "credentials_file" {
  filename = "${path.module}/user_credentials.txt"

  content = join("\n", [
    for user in keys(var.users) :
    "${user}: ${random_password.user_passwords[user].result}"
  ])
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