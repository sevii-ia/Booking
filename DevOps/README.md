# DevOps

This directory contains the container, CI/CD, and AWS infrastructure configuration for Livo.

## Structure

```text
DevOps/
├── Docker/       # Application container configuration
├── Jenkins/      # Build and deployment pipelines
└── Terraform/    # AWS infrastructure and provisioning scripts
```

## Deployment overview

- Terraform provisions networking, EC2, S3, IAM, CloudWatch, Auto Scaling, and load-balancing resources.
- Jenkins builds the application image and deploys it to the target servers.
- Docker packages the ASP.NET Core application for repeatable deployments.

## DNS

Route 53 can be used to connect a domain to the application load balancer. Create the hosted zone, update the registrar with the generated name servers, and verify propagation with:

```text
nslookup -type=NS <YOUR_DOMAIN> 1.1.1.1
```

Keep AWS credentials, SSH keys, CI/CD tokens, `.env` files, Terraform state, and generated IAM credentials outside Git.
