resource "aws_cloudwatch_log_group" "ec2_log_group" {
  name              = "/ec2/instance/logs"
  retention_in_days = 7
}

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