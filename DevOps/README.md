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
* Terraform запускає всю інфраструктуру три інстанса: Jenkins, MySQL, AutoScalling Group
* Jenkins запускається вже з готового іміджа і в середині має ключі до GitHub і DockerHub і також налаштований пайплайн
* MySQL має приватну IP "192.168.1.60" і ми її вказуємо для BackEnd в AutoScalling Group (обережно тому що image backend уже білдиться з цією IP)
* AutoScalling Group не видаляється через terraform тому що desired_capacity стоїть 1
* В кінці Terraform видасть DNS щоб зайти на проект треба вказати (http://DNS:81) тому що FrontEnd запускається саме на 81 порті
```
│── DevOps/Terraform/Files/id_ed25519          # Приватний ключ до GitHub для Jenkins
│── DevOps/Terraform/Files/id_ed25519.pub      # Публічний ключ до GitHub для Jenkins
│── DevOps/Terraform/Terraform.pem             # Приватний ключ до AWS
│── DevOps/Terraform/variable.tf               # Access до AWS
```
