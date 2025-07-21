# Створюємо групу логів CloudWatch для EC2 додатку з збереженням логів 7 днів
resource "aws_cloudwatch_log_group" "ec2_log_group" {
  name              = "/ec2/app/logs"
  retention_in_days = 7
}

# Створюємо фільтр метрик для підрахунку кількості записів з текстом "ERROR"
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

# Дашборд CloudWatch з двома віджетами:
# 1. Підрахунок помилок у логах за 5 хвилин
# 2. Середнє завантаження CPU для EC2 AutoScaling Group за 1 хвилину
# 3. Середнє завантаження RAM для EC2 AutoScaling Group за 1 хвилину
resource "aws_cloudwatch_dashboard" "main" {
  dashboard_name = "EC2AppDashboard"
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
      },
      {
        type = "metric"
        x = 0
        y = 7
        width = 12
        height = 6
        properties = {
          metrics = [
            [ "AWS/EC2", "CPUUtilization", "AutoScalingGroupName", aws_autoscaling_group.app.name ]
          ]
          period = 60
          stat = "Average"
          region = "eu-north-1"
          title = "EC2 ASG CPU Utilization"
        }
      },
      {
        type = "metric"
        x = 0
        y = 14
        width = 12
        height = 6
        properties = {
          metrics = [
            [ "CWAgent", "mem_used_percent", "AutoScalingGroupName", aws_autoscaling_group.app.name ]
          ]
          period = 60
          stat = "Average"
          region = "eu-north-1"
          title = "EC2 ASG Memory Utilization"
        }
      }
    ]
  })
}

# Тривога CloudWatch, що спрацьовує, якщо середнє використання пам'яті ASG вище 80% протягом 4 хвилин
resource "aws_cloudwatch_metric_alarm" "asg_memory_high" {
  alarm_name          = "asg-memory-high"
  comparison_operator = "GreaterThanThreshold"
  evaluation_periods  = 2
  metric_name         = "mem_used_percent"
  namespace           = "CWAgent"
  period              = 120
  statistic           = "Average"
  threshold           = 80
  alarm_description   = "ASG average memory > 80% for 4 minutes"
  dimensions = {
    AutoScalingGroupName = aws_autoscaling_group.app.name
  }
  alarm_actions = [aws_autoscaling_policy.scale_up.arn]
}

# Тривога CloudWatch, що спрацьовує, якщо середнє завантаження CPU ASG вище 80% протягом 4 хвилин
resource "aws_cloudwatch_metric_alarm" "asg_cpu_high" {
  alarm_name          = "asg-cpu-high"
  comparison_operator = "GreaterThanThreshold"
  evaluation_periods  = 2
  metric_name         = "CPUUtilization"
  namespace           = "AWS/EC2"
  period              = 120
  statistic           = "Average"
  threshold           = 80
  alarm_description   = "ASG average CPU > 80% for 4 minutes"
  dimensions = {
    AutoScalingGroupName = aws_autoscaling_group.app.name
  }
  alarm_actions = [aws_autoscaling_policy.scale_up.arn]
}