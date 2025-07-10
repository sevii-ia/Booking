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
ALB_DNS="${aws_lb.app.dns_name}"
echo "ALB DNS: $ALB_DNS" > /tmp/alb_dns.txt

# Клонування репозиторію з кодом
git clone https://github.com/Cyber1993/cloud.git

# Замінюємо localhost на ALB DNS у фронтенді
sudo sed -i 's/localhost/$ALB_DNS/g' cloud/FrontEnd/my-app/src/api/axios.js

# Перенос Dockerfile на потрібне місце
sudo mv cloud/Dockerfile-front cloud/FrontEnd/my-app/Dockerfile

# Логін у Docker Hub
sudo docker login -u vsevolod0823 -p "${var.docker_password}"

# Збірка та пуш frontend-образу
sudo docker build -t frontendtest cloud/FrontEnd/my-app/
sudo docker tag frontendtest vsevolod0823/booking:frontendtest
sudo docker push vsevolod0823/booking:frontendtest

# Запуск контейнерів backend та frontend
sudo docker run -d --restart=on-failure --name backendtest -p 5034:5034 vsevolod0823/booking:backendtest
sudo docker run -d --restart=on-failure --name frontendtest -p 81:80 vsevolod0823/booking:frontendtest

#sudo rm -rf cloud
#git clone https://github.com/Cyber1993/cloud.git

#sudo sed -i 's/10.10.13.27/192.168.1.60/g' cloud/BackEnd/Amazon-clone/ShopApi/appsettings.json
#sudo sed -i 's/localhost/0.0.0.0/g' cloud/BackEnd/Amazon-clone/ShopApi/Properties/launchSettings.json
#sudo rm cloud/BackEnd/Amazon-clone/ShopApi/Program.cs
#sudo nano cloud/BackEnd/Amazon-clone/ShopApi/Program.cs
#sudo mv cloud/Dockerfile-bek cloud/BackEnd/Amazon-clone/Dockerfile

#sudo docker rm sql111
#sudo docker run --restart=on-failure -v /opt/mssql:/var/opt/mssql -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<DATABASE_PASSWORD>" -p 1433:1433 --name sql111 --hostname sql1 -d mcr.microsoft.com/mssql/server:2022-latest
#sudo docker rm backendtest
#sudo docker rmi backendtest
#sudo docker rmi vsevolod0823/booking:backendtest
#sudo docker build -t backendtest cloud/BackEnd/Amazon-clone/
#sudo docker tag backendtest vsevolod0823/booking:backendtest
#sudo docker push vsevolod0823/booking:backendtest

#---------------------------------------------------------------------------------------------------------------------------------

#sudo sed -i 's/localhost/booking.aristomebli.com/g' cloud/FrontEnd/my-app/src/api/axios.js
#sudo mv cloud/Dockerfile-front cloud/FrontEnd/my-app/Dockerfile

#sudo docker rm frontendtest
#sudo docker rmi frontendtest
#sudo docker rmi vsevolod0823/booking:frontendtest
#sudo docker build -t frontendtest cloud/FrontEnd/my-app/
#sudo docker tag frontendtest vsevolod0823/booking:frontendtest
#sudo docker push vsevolod0823/booking:frontendtest
