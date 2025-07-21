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

# Встановлення Docker
sudo apt-get install ca-certificates curl
sudo install -m 0755 -d /etc/apt/keyrings
sudo curl -fsSL https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc
sudo chmod a+r /etc/apt/keyrings/docker.asc

echo \
  "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.asc] https://download.docker.com/linux/ubuntu \
  $(. /etc/os-release && echo "${UBUNTU_CODENAME:-$VERSION_CODENAME}") stable" | \
  sudo tee /etc/apt/sources.list.d/docker.list > /dev/null
sudo apt-get update
sudo apt-get install -y docker-ce

sudo systemctl start docker
sudo systemctl enable docker
sleep 60

# Зчитування DNS ALB (повинен передаватися через змінну середовища або Terraform)
#ALB_DNS="${aws_lb.app.dns_name}"
#echo "ALB DNS: $ALB_DNS" > /tmp/alb_dns.txt

# Клонування репозиторію з кодом
#git clone https://github.com/sevii-ia/Booking.git
sudo wget -O BookingApp.zip https://aristomebli.com/BookingApp.zip
unzip BookingApp.zip -d BookingApp

# Замінюємо localhost на ALB DNS у фронтенді
#sudo sed -i 's/localhost/$ALB_DNS/g' cloud/FrontEnd/my-app/src/api/axios.js

# Логін у Docker Hub
sudo docker login -u vsevolod0823 -p "${var.docker_password}"

# Збірка та пуш frontend-образу
sudo docker build -t livoapp BookingApp/BookingApp/
sudo docker tag livoapp vsevolod0823/livoapp:latest
sudo docker push vsevolod0823/livoapp:latest

# Запуск контейнерів backend та frontend
sudo docker run -d --restart=on-failure --name livoapp -p 80:8080 vsevolod0823/livoapp:latest

#sudo nano BookingApp/BookingApp/Dockerfile
#sudo docker stop livoapp
#sudo docker rm livoapp
#sudo docker rmi livoapp
#sudo docker build -t livoapp BookingApp/BookingApp/
#sudo docker build --no-cache -t livoapp BookingApp/BookingApp/
#sudo docker logs livoapp