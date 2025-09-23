# Оголошення змінної для користувачів та їхніх ролей
variable "users" {
  description = "Map of users and their roles"
  type = map(string)
  default = {
    "Sasha"   = "admins"
    "Dima"     = "billing"
    "Vitaliy" = "manager"
  }
}

# Локальна змінна з відповідністю ролей і політик AWS
locals {
  role_policies = {
    admins  = "arn:aws:iam::aws:policy/AdministratorAccess"
    billing = "arn:aws:iam::aws:policy/job-function/Billing"
    manager = "arn:aws:iam::aws:policy/IAMUserChangePassword"
  }
}

# Генеруємо випадкові паролі для кожного користувача
resource "random_password" "user_passwords" {
  for_each = var.users
  length   = 16
  special  = true
}

# Створюємо IAM користувачів
resource "aws_iam_user" "users" {
  for_each = var.users
  name     = each.key
}

# Налаштовуємо профіль входу з паролем (з примусовою зміною пароля при першому вході)
resource "aws_iam_user_login_profile" "login_profiles" {
  for_each                = aws_iam_user.users
  user                    = each.value.name
  password_reset_required = true
}

# Прикріплюємо політики до користувачів згідно їх ролей
resource "aws_iam_user_policy_attachment" "user_policies" {
  for_each   = var.users
  user       = each.key
  policy_arn = local.role_policies[each.value]
  depends_on = [aws_iam_user.users]
}

# Зберігаємо логіни і паролі у локальному файлі
resource "local_file" "credentials_file" {
  filename = "${path.module}/user_credentials.txt"

  content = join("\n", [
    for user in keys(var.users) :
    "${user}: ${random_password.user_passwords[user].result}"
  ])
}

# IAM роль для EC2 інстансів з правами для CloudWatch агента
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

# Прикріплення політики CloudWatchAgentServerPolicy до ролі
resource "aws_iam_role_policy_attachment" "cloudwatch_attach" {
  role       = aws_iam_role.ec2_cloudwatch_role.name
  policy_arn = "arn:aws:iam::aws:policy/CloudWatchAgentServerPolicy"
}

# Профіль інстансу EC2 для ролі CloudWatch
resource "aws_iam_instance_profile" "ec2_cloudwatch_profile" {
  name = "ec2-cloudwatch-profile"
  role = aws_iam_role.ec2_cloudwatch_role.name
}

# Політика S3 read-only для твого бакету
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
          "${aws_s3_bucket.my_bucket.arn}",    # для ListBucket
          "${aws_s3_bucket.my_bucket.arn}/*"  # для GetObject
        ]
      }
    ]
  })
}

# Прикріплюємо політику S3 до існуючої ролі EC2 CloudWatch
resource "aws_iam_role_policy_attachment" "s3_read_attach" {
  role       = aws_iam_role.ec2_cloudwatch_role.name
  policy_arn = aws_iam_policy.s3_read_policy.arn
}