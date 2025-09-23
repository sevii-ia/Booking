# Terraform - Автоматизація Інфраструктури AWS

Цей проєкт використовує Terraform для автоматичного розгортання та управління інфраструктурою в AWS. Він включає створення VPC для ізольованої мережевої інфраструктури, EC2 інстансу, налаштування правил безпеки, управління IAM користувачами та створення S3 bucket. Також реалізована інтеграція з Amazon CloudWatch для моніторингу ресурсів та логування, а також реалізовано автоматичне масштабування EC2 інстансів за допомогою Auto Scaling Group та балансування навантаження через Application Load Balancer для забезпечення високої доступності та гнучкості інфраструктури.

## Опис

У файлах `.tf` визначено наступні ресурси:

*   **EC2 Instance:** Створення віртуальної машини в регіоні `eu-north-1a`. Скрипт `install_apps.sh` використовується для встановлення необхідного програмного забезпечення (Jenkins, Docker, AWS тощо).
*   **Security Group:** Налаштування групи безпеки для дозволу трафіку через порти 22, 80, 443 (SSH, HTTP, HTTPS).
*   **IAM Users:** Створення користувачів Sasha, Dima та Vitaliy з відповідними ролями (admins, billing, manager). Згенеровані паролі зберігаються у файлі `user_credentials.txt`.
*   **S3 Bucket:** **S3 Bucket:** Створення S3 bucket для зберігання бекапів.
*   **AWS CloudWatch:** 
    * EC2 інстанс надсилає системні логи (`/var/log/syslog`) у CloudWatch Log Group.
    * CloudWatch Agent збирає метрики для процесів `apache2`, `docker`, `jenkins`.
    * Автоматично створюється CloudWatch Dashboard з графіком помилок у логах.
    * Налаштовані CloudWatch Alarms, які спрацьовують, якщо сервіси Apache2, Docker або Jenkins перестають працювати.
*   **Auto Scaling та Load Balancer:** Реалізовано автоматичне масштабування EC2 інстансів за допомогою Auto Scaling Group, що дозволяє динамічно збільшувати або зменшувати кількість серверів залежно від навантаження. Для розподілу трафіку використовується Application Load Balancer, який забезпечує балансування навантаження між усіма активними інстансами та підвищує
*   **Route 53:** Автоматично отримується інформація про публічну зону для домену `livoapp.pp.ua` та створюється A-запис, який через alias вказує на Application Load Balancer для кореневого домену.
*   **VPC:** Створення ізольованої VPC з публічними та приватними підмережами в регіоні eu-north-1. Налаштовано маршрути, Internet Gateway для доступу до інтернету та NAT Gateway для приватних підмереж.

## Структура проєкту

```
Terraform/
│── Files/install_apps.sh         # Скрипт для встановлення Apache2, Openjdk, AWS CLI, AWS CloudWatch Agent, Docker та Jenkins
│── Files/install_mysql.sh        # Скрипт для встановлення та запуску Microsoft SQL Server 2020 у Docker
│── Files/run_front_back.sh       # Скрипт для розгортання бекенду-контейнера та оновлення і запуск фронтенд-контейнера в Docker
│── provider.tf                   # Основний файл конфігурації Terraform
│── ec2.tf                        # Основний файл конфігурації EC2
│── s3.tf                         # Основний файл конфігурації S3
│── iam.tf                        # Основний файл конфігурації IAM
│── cloudwatch.tf                 # Основний файл конфігурації CloudWatch
│── autoscaling.tf                # Основний файл конфігурації Auto Scaling Group, Load Balancer та Route53
│── vpc.tf                        # Основний файл конфігурації VPC

Чутливі дані
│── Access/                       # Папка з резервними копіями
│── Files/.env                    # Змінні середовища з доступами до AWS
│── Files/id_ed25519              # Приватний ключ до GitHub для Jenkins
│── Files/id_ed25519.pub          # Публічний ключ до GitHub для Jenkins
│── Terraform.pem                 # Приватний ключ до AWS
│── variable.tf                   # Конфігураційні змінні Terraform з доступами до AWS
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
