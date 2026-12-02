# Livo Booking Platform

Livo is a full-stack booking platform for discovering properties, creating listings, and managing reservations. The repository also contains the infrastructure and CI/CD configuration used to run the application in AWS.

## Features

- Account registration and sign-in with email/password or Google OAuth
- Separate workflows for guests, hosts, and administrators
- Property search, filtering, listing management, favorites, reviews, and ratings
- Multi-step booking flow with booking confirmation emails
- Password reset and account verification flows
- Docker, Jenkins, Terraform, AWS, and CloudWatch deployment tooling

## Technology stack

- ASP.NET Core 8 MVC
- Entity Framework Core and Microsoft SQL Server 2022
- ASP.NET Core Identity with cookie authentication
- Google OAuth 2.0
- Razor views, JavaScript, Bootstrap, and Tailwind CSS
- Docker, Jenkins, Terraform, and AWS

## Repository layout

```text
.
├── DevOps/
│   ├── Docker/       # Application container configuration
│   ├── Jenkins/      # CI/CD pipelines
│   └── Terraform/    # AWS infrastructure and provisioning scripts
└── Programmers/
    └── BookingApp/   # ASP.NET Core application and solution
```

## Run locally

### Prerequisites

- .NET 8 SDK
- SQL Server 2022 or a compatible SQL Server instance
- Git

### Configure the application

All credentials are intentionally represented by placeholders in `appsettings.json`. Supply real values through .NET user secrets or environment variables; never commit them to the repository.

From the application directory:

```powershell
cd Programmers/BookingApp/BookingApp
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<YOUR_CONNECTION_STRING>"
dotnet user-secrets set "SmtpSettings:Username" "<YOUR_SMTP_USERNAME>"
dotnet user-secrets set "SmtpSettings:Password" "<YOUR_SMTP_PASSWORD>"
dotnet user-secrets set "GoogleOAuth:ClientId" "<YOUR_GOOGLE_CLIENT_ID>"
dotnet user-secrets set "GoogleOAuth:ClientSecret" "<YOUR_GOOGLE_CLIENT_SECRET>"
```

Apply database migrations and start the application:

```powershell
dotnet ef database update
dotnet run
```

The application reads configuration from `appsettings.json`, `appsettings.Development.json`, user secrets, and environment variables. Environment variables use the ASP.NET Core `__` separator, for example `ConnectionStrings__DefaultConnection`.

## Docker

The application Dockerfile is in `DevOps/Docker/Dockerfile`. Build and run it from the repository root after configuring the required environment variables:

```powershell
docker build -f DevOps/Docker/Dockerfile -t livo-booking .
docker run --rm -p 8080:8080 livo-booking
```

## Infrastructure and deployment

The `DevOps/Terraform` directory contains Terraform resources for networking, EC2, S3, IAM, CloudWatch, Auto Scaling, and load balancing. Jenkins pipelines are stored in `DevOps/Jenkins`.

Before using Terraform:

1. Install Terraform and configure AWS credentials with an AWS profile or environment variables.
2. Copy `DevOps/Terraform/terraform.tfvars.example` to `terraform.tfvars`.
3. Set local paths and deployment credentials in `terraform.tfvars` or through a secrets manager.
4. Run `terraform init`, `terraform validate`, and `terraform plan`.

Do not commit `terraform.tfvars`, Terraform state, private keys, `.env` files, generated credentials, or access tokens.

## Security notes

- Treat any credential that was previously committed as compromised and rotate it at the provider immediately.
- Keep production secrets in a secrets manager, CI/CD credential store, or local user-secrets store.
- Use Docker Hub `--password-stdin` and AWS profiles/environment variables instead of command-line passwords.
- Review the repository with a secret scanner before pushing changes.

## License

See [LICENSE](LICENSE).
