#!/bin/bash

# Оновлення системи та встановлення базових інструментів
sudo apt-get update -y
sudo apt-get install -y curl unzip software-properties-common

# Встановлення CloudWatch Agent
sudo wget https://s3.amazonaws.com/amazoncloudwatch-agent/ubuntu/amd64/latest/amazon-cloudwatch-agent.deb
sudo dpkg -i amazon-cloudwatch-agent.deb

# Налаштування CloudWatch для збору використання памʼяті
sudo cat <<EOT > /opt/aws/amazon-cloudwatch-agent/bin/config.json
{
"metrics": {
    "metrics_collected": {
    "mem": {
        "measurement": [
        "mem_used_percent"
        ],
        "metrics_collection_interval": 60
    }
    }
}
}
EOT

# Запуск CloudWatch Agent з локальною конфігурацією
/opt/aws/amazon-cloudwatch-agent/bin/amazon-cloudwatch-agent-ctl \
-a fetch-config -m ec2 -c file:/opt/aws/amazon-cloudwatch-agent/bin/config.json -s

# Встановлення необхідних пакетів
sudo apt-get install ca-certificates curl
sudo install -m 0755 -d /etc/apt/keyrings
sudo curl -fsSL https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc
sudo chmod a+r /etc/apt/keyrings/docker.asc

# Додавання ключа та репозиторію Docker
echo \
  "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.asc] https://download.docker.com/linux/ubuntu \
  $(. /etc/os-release && echo "${UBUNTU_CODENAME:-$VERSION_CODENAME}") stable" | \
  sudo tee /etc/apt/sources.list.d/docker.list > /dev/null

# Встановлення Docker
sudo apt-get update
sudo apt-get install -y docker-ce
sudo systemctl start docker
sudo systemctl enable docker
sleep 60

# Підготовка директорії для проекту
sudo mkdir -p /wwwroot
sudo chown -R 10001:0 /wwwroot
sudo chmod -R 770 /wwwroot

# Клонування репозиторію з кодом
sudo apt install git -y
git clone --branch main --single-branch https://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@github.com/sevii-ia/Booking.git

# Логін у Docker Hub
sudo docker login -u vsevolod0823 -p "${var.docker_password}"

# Збірка та пуш docker-образу
sudo mv ./Booking/DevOps/Docker/Dockerfile ./Booking/Programmers/BookingApp/Dockerfile
sudo docker build -t livoapp ./Booking/Programmers/BookingApp/
sudo docker tag livoapp vsevolod0823/livoapp:latest
sudo docker push vsevolod0823/livoapp:latest
sleep 30

# Запуск контейнера
sudo docker run -d --restart=on-failure -v /wwwroot:/app/wwwroot --name livoapp -p 80:8080 vsevolod0823/livoapp:latest