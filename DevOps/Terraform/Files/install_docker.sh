#!/bin/bash
sudo apt-get install ca-certificates curl
sudo install -m 0755 -d /etc/apt/keyrings
sudo curl -fsSL https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc
sudo chmod a+r /etc/apt/keyrings/docker.asc

# Add the repository to Apt sources:
echo \
  "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.asc] https://download.docker.com/linux/ubuntu \
  $(. /etc/os-release && echo "${UBUNTU_CODENAME:-$VERSION_CODENAME}") stable" | \
  sudo tee /etc/apt/sources.list.d/docker.list > /dev/null
sudo apt-get update
sudo apt-get install -y docker-ce

sudo systemctl start docker
sudo systemctl enable docker

sleep 60
sudo mkdir -p /opt/mssql
sudo chown -R 10001:0 /opt/mssql
sudo chmod -R 770 /opt/mssql
#sudo tar czf /tmp/mysql_backup.tar.gz /opt/mssql
#sudo wget -O /tmp/mysql_backup.tar.gz https://aristomebli.com/booking/mysql_backup.tar.gz
#sudo tar xzf /tmp/mysql_backup.tar.gz -C /
sudo docker run --restart=on-failure -v /opt/mssql:/var/opt/mssql -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<DATABASE_PASSWORD>" -p 1433:1433 --name sql111 --hostname sql1 -d mcr.microsoft.com/mssql/server:2022-latest
