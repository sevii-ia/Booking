# AWS provider configuration. Credentials must come from an AWS profile or
# AWS_ACCESS_KEY_ID/AWS_SECRET_ACCESS_KEY environment variables.
provider "aws" {
  region = var.aws_region
}
