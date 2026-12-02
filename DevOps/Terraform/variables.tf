variable "aws_region" {
  description = "AWS region used for the deployment."
  type        = string
  default     = "eu-north-1"
}

variable "ssh_private_key_path" {
  description = "Absolute path to the SSH private key used by Terraform provisioners."
  type        = string
  sensitive   = true
}

variable "database_password" {
  description = "SQL Server administrator password."
  type        = string
  sensitive   = true
}

variable "dockerhub_username" {
  description = "Docker Hub username used by the deployment."
  type        = string
}

variable "docker_password" {
  description = "Docker Hub access token, supplied through a secrets store or tfvars outside Git."
  type        = string
  sensitive   = true
}

variable "users" {
  description = "IAM users and their policy names."
  type        = map(string)
  default     = {}
}
