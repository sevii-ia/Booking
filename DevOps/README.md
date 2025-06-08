# DevOps

Ця папка містить конфігурацію та налаштування для всього проєкту

## Структура

```
DevOps/
│── AWS/           # Налаштування для AWS
│── Docker/        # Налаштування для Docker
│── Jenkins/       # Налаштування для Jenkins
│── Terraform/     # Налаштування для Terraform
```

## Manual
```
│── DevOps/Terraform/Files/id_ed25519          # Приватний ключ до GitHub для Jenkins
│── DevOps/Terraform/Files/id_ed25519.pub      # Публічний ключ до GitHub для Jenkins
│── DevOps/Terraform/Terraform.pem             # Приватний ключ до AWS
│── DevOps/Terraform/variable.tf               # Access до AWS
```
* Ключ до DockerHub лежить в Jenkins і також там зберігається ключ до GitHub
