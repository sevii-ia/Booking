# Налаштування та використання Docker

У цьому каталозі знаходиться Dockerfile для створення образу застосунку.

## Інструкція

1. Зберіть Docker-образ:
   ```sh
   sudo docker build -t livoapp BookingApp/BookingApp/
   sudo docker tag livoapp vsevolod0823/livoapp:latest
   sudo docker push vsevolod0823/livoapp:latest
   ```
2. Запустіть контейнер:
   ```sh
   sudo docker run -d --restart=on-failure -v /Booking/DevOps/Test/BookingApp/wwwroot/images/:/wwwroot/images/ --name livoapp -p 80:8080 vsevolod0823/livoapp:latest
   ```

> **Примітка:** Docker встановлюється автоматично скриптом у межах Terraform.