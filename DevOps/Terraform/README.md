# Terraform infrastructure

This directory defines the AWS infrastructure used by Livo. It includes networking, EC2 instances, security groups, S3 backup storage, IAM, CloudWatch, Auto Scaling, load balancing, and provisioning scripts.

## Files

```text
Terraform/
├── provider.tf                    # AWS provider configuration
├── variables.tf                   # Input variables
├── terraform.tfvars.example       # Placeholder values for local setup
├── vpc.tf                         # VPC, subnets, routes, and gateways
├── ec2.tf                         # EC2 instances and provisioning
├── s3.tf                          # Backup bucket and objects
├── iam.tf                         # IAM users and policies
├── cloudwatch.tf                  # Logs, metrics, dashboards, and alarms
├── autoscaling.tf                 # Auto Scaling and load balancing
└── Files/                         # Provisioning shell scripts
```

## Setup

1. Install Terraform.
2. Configure AWS through a named profile or `AWS_ACCESS_KEY_ID` and `AWS_SECRET_ACCESS_KEY` environment variables.
3. Copy `terraform.tfvars.example` to `terraform.tfvars` and replace every placeholder locally.
4. Provide the SSH private-key path and deployment credentials through the local tfvars file or a secrets manager.

```powershell
terraform init
terraform fmt -check
terraform validate
terraform plan
terraform apply
```

Destroy infrastructure only when it is safe to do so:

```powershell
terraform destroy
```

## Security

The repository intentionally contains no AWS keys, passwords, private keys, registry tokens, `.env` files, Terraform state, or generated IAM credentials. Rotate any credentials that were previously exposed and keep all replacements outside Git.
