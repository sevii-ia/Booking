# DevOps

Ця папка містить конфігурацію та налаштування для всього проєкту

## Структура

```
DevOps/
│── Docker/        # Налаштування для Docker
│── Jenkins/       # Налаштування для Jenkins
│── Terraform/     # Налаштування для Terraform
│── Test/          # Тестовий проєкт
```

## Manual
* Terraform запускає всю інфраструктуру три інстанса: Jenkins, MySQL, AutoScalling Group
* Jenkins запускається вже з готового іміджа і в середині має ключі до GitHub і DockerHub і також налаштовані пайплайни
* MySQL має приватну IP "192.168.1.60" і ми її вказуємо для BackEnd в AutoScalling Group (обережно тому що image backend уже білдиться з цією IP)
* AutoScalling Group не видаляється через terraform тому що desired_capacity стоїть 1
* Фото об'єктів у реальному часі зберігати в папці на сервері через Docker volume — просто примонтувати потрібну директорію.
```
│── DevOps/Terraform/Files/id_ed25519          # Приватний ключ до GitHub для Jenkins
│── DevOps/Terraform/Files/id_ed25519.pub      # Публічний ключ до GitHub для Jenkins
│── DevOps/Terraform/Terraform.pem             # Приватний ключ до AWS
│── DevOps/Terraform/variable.tf               # Access до AWS
```


### Додавання домену через AWS Route53

1. **Вручну створити Hosted Zone на AWS Route53** для вашого домену `livoapp.pp.ua`
2. **Скопіювати всі 4 NS-сервери**, які Route53 згенерує для Hosted Zone.
3. **Вказати ці NS-сервери у налаштуваннях домену** у вашого реєстратора.
4. **Дочекатися оновлення DNS** — це може зайняти приблизно годину.
5. **Перевірити, чи NS-сервери оновились** командою:
   ```
   nslookup -type=NS livoapp.pp.ua 1.1.1.1
   ```
   Якщо у відповіді будуть ті самі NS, що й у Hosted Zone — все налаштовано правильно.