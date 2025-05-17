# Terraform - Автоматизація Інфраструктури AWS

Цей проєкт використовує Terraform для автоматичного розгортання та управління інфраструктурою в AWS. Він включає створення EC2 інстансу, налаштування правил безпеки, управління IAM користувачами та створення S3 bucket.

## Опис

У файлі `terraform.tf` визначено наступні ресурси:

*   **EC2 Instance:** Створення віртуальної машини в регіоні `eu-north-1a`. Скрипт `install_apps.sh` використовується для встановлення необхідного програмного забезпечення (Apache2, Docker, Jenkins тощо).
*   **Security Group:** Налаштування групи безпеки для дозволу трафіку через порти 22, 80, 443, 8080, 1433 та 5034 (SSH, HTTP, HTTPS, Jenkins, MSSQL, Backend).
*   **IAM Users:** Створення користувачів Sasha, Dima та Vitaliy з відповідними ролями (admins, billing, manager). Згенеровані паролі зберігаються у файлі `user_credentials.txt`.
*   **S3 Bucket:** Створення S3 bucket для зберігання фотографій та інших даних.

## Структура проєкту


```
Terraform/
│── Terraform.pem       # Приватний ключ для доступу до AWS EC2 інстансу
│── install.sh          # Скрипт для встановлення Terraform на Linux сервери
│── install_apps.sh     # Скрипт для встановлення Apache2, Docker, Jenkins та іншого ПЗ
│── terraform.tf        # Основний файл конфігурації Terraform
│── variable.tf         # Файл змінних Terraform
```

## Встановлення Terraform

```cmd
choco install terraform
```

## Використання

**Ініціалізація середовища**
```
.\terraform.exe init
```

**Перегляд майбутніх змін**
```
.\terraform.exe plan
```

**Застосування змін**
```
.\terraform.exe apply
```

**Видалення ресурсів**
```
.\terraform.exe destroy
```
