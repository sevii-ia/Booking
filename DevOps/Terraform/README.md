# Terraform - Автоматизація Інфраструктури AWS

Цей проєкт використовує Terraform для автоматичного розгортання та управління інфраструктурою в AWS. Він включає створення EC2 інстансу, налаштування правил безпеки, управління IAM користувачами та створення S3 bucket. Також реалізована інтеграція з Amazon CloudWatch для моніторингу ресурсів та логування, а для контейнеризації застосунків використовується Elastic Container Service (ECS), що забезпечує масштабоване та кероване середовище для запуску контейнерів.

## Опис

У файлах `.tf` визначено наступні ресурси:

*   **EC2 Instance:** Створення віртуальної машини в регіоні `eu-north-1a`. Скрипт `install_apps.sh` використовується для встановлення необхідного програмного забезпечення (Apache2, Docker, Jenkins тощо).
*   **Security Group:** Налаштування групи безпеки для дозволу трафіку через порти 22, 80, 443, 8080, 1433 та 5034 (SSH, HTTP, HTTPS, Jenkins, MSSQL, Backend).
*   **IAM Users:** Створення користувачів Sasha, Dima та Vitaliy з відповідними ролями (admins, billing, manager). Згенеровані паролі зберігаються у файлі `user_credentials.txt`.
*   **S3 Bucket:** Створення S3 bucket для зберігання фотографій та інших даних.
*   **AWS CloudWatch:** 
    * EC2 інстанс надсилає системні логи (`/var/log/syslog`) у CloudWatch Log Group.
    * CloudWatch Agent збирає метрики для процесів `apache2`, `dockerd`, `jenkins`.
    * Автоматично створюється CloudWatch Dashboard з графіком помилок у логах.
    * Налаштовані CloudWatch Alarms, які спрацьовують, якщо сервіси Apache2, Docker або Jenkins перестають працювати.
*   **Amazon ECS:** Створення кластеру для запуску та управління контейнеризованими застосунками. Дозволяє автоматично масштабувати Docker-контейнери, забезпечує балансування навантаження та інтеграцію з іншими сервісами AWS.


## Структура проєкту


```
Terraform/
│── Terraform.pem             # Приватний ключ для доступу до AWS EC2 інстансу
│── Files/install.sh          # Скрипт для встановлення Terraform на Linux сервери
│── Files/install_apps.sh     # Скрипт для встановлення Apache2, Docker, Jenkins та іншого ПЗ
│── variable.tf               # Файл змінних Terraform
│── provider.tf               # Основний файл конфігурації Terraform
│── ec2.tf                    # Основний файл конфігурації EC2
│── s3.tf                     # Основний файл конфігурації S3
│── iam.tf                    # Основний файл конфігурації IAM
│── cloudwatch.tf             # Основний файл конфігурації CloudWatch
│── cluster.tf                # Основний файл конфігурації Elastic Container Service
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
```
.\terraform.exe apply -auto-approve
```

**Видалення ресурсів**
```
.\terraform.exe destroy
```
```
.\terraform.exe destroy -auto-approve
```
