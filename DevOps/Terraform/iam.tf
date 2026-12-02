# Declare the variable containing users and their roles.
variable "users" {
  description = "Map of users and their roles"
  type = map(string)
  default = {
    "Sasha"   = "admins"
    "Dima"     = "billing"
    "Vitaliy" = "manager"
  }
}

# Map application roles to AWS policies.
locals {
  role_policies = {
    admins  = "arn:aws:iam::aws:policy/AdministratorAccess"
    billing = "arn:aws:iam::aws:policy/job-function/Billing"
    manager = "arn:aws:iam::aws:policy/IAMUserChangePassword"
  }
}

# Generate random passwords for each user.
resource "random_password" "user_passwords" {
  for_each = var.users
  length   = 16
  special  = true
}

# Create IAM users.
resource "aws_iam_user" "users" {
  for_each = var.users
  name     = each.key
}

# Configure login profiles and require a password change on first sign-in.
resource "aws_iam_user_login_profile" "login_profiles" {
  for_each                = aws_iam_user.users
  user                    = each.value.name
  password_reset_required = true
}

# Attach policies to users according to their roles.
resource "aws_iam_user_policy_attachment" "user_policies" {
  for_each   = var.users
  user       = each.key
  policy_arn = local.role_policies[each.value]
  depends_on = [aws_iam_user.users]
}

# Store generated login details in a local file.
resource "local_file" "credentials_file" {
  filename = "${path.module}/user_credentials.txt"

  content = join("\n", [
    for user in keys(var.users) :
    "${user}: ${random_password.user_passwords[user].result}"
  ])
}

# IAM role for EC2 instances with permissions for the CloudWatch agent.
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

# Attach CloudWatchAgentServerPolicy to the role.
resource "aws_iam_role_policy_attachment" "cloudwatch_attach" {
  role       = aws_iam_role.ec2_cloudwatch_role.name
  policy_arn = "arn:aws:iam::aws:policy/CloudWatchAgentServerPolicy"
}

# EC2 instance profile for the CloudWatch role.
resource "aws_iam_instance_profile" "ec2_cloudwatch_profile" {
  name = "ec2-cloudwatch-profile"
  role = aws_iam_role.ec2_cloudwatch_role.name
}

# Read-only S3 policy for the bucket.
resource "aws_iam_policy" "s3_read_policy" {
  name        = "S3ReadOnlyPolicy"
  description = "Policy allowing read-only access to my S3 bucket"

  policy = jsonencode({
    Version = "2012-10-17",
    Statement = [
      {
        Effect = "Allow",
        Action = [
          "s3:GetObject",
          "s3:ListBucket"
        ],
        Resource = [
"${aws_s3_bucket.my_bucket.arn}",    # ListBucket
"${aws_s3_bucket.my_bucket.arn}/*"  # GetObject
        ]
      }
    ]
  })
}

# Attach the S3 policy to the existing EC2 CloudWatch role.
resource "aws_iam_role_policy_attachment" "s3_read_attach" {
  role       = aws_iam_role.ec2_cloudwatch_role.name
  policy_arn = aws_iam_policy.s3_read_policy.arn
}
