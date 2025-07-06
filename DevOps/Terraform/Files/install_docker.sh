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

sudo wget -qO- https://packages.microsoft.com/keys/microsoft.asc | sudo tee /etc/apt/trusted.gpg.d/microsoft.asc > /dev/null
sudo echo "deb [arch=amd64,arm64,armhf signed-by=/etc/apt/trusted.gpg.d/microsoft.asc] https://packages.microsoft.com/ubuntu/24.04/prod noble main" | sudo tee /etc/apt/sources.list.d/mssql-release.list
sudo apt-get update
sudo ACCEPT_EULA=Y apt-get install -y mssql-tools18 unixodbc-dev

sudo wget -O /tmp/mysql_backup.tar.gz https://aristomebli.com/booking/mysql_backup.tar.gz
sudo tar xzf /tmp/mysql_backup.tar.gz -C /

sudo wget -O /opt/mssql/asdd_backup.bak https://aristomebli.com/booking/asdd_backup.bak
sudo chmod 777 /opt/mssql/asdd_backup.bak

sudo docker run --restart=on-failure -v /opt/mssql:/var/opt/mssql -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<DATABASE_PASSWORD>" -p 1433:1433 --name sql111 --hostname sql1 -d mcr.microsoft.com/mssql/server:2022-latest

sleep 30
sudo /opt/mssql-tools18/bin/sqlcmd -S 192.168.1.60 -U sa -P '<DATABASE_PASSWORD>' -Q "RESTORE DATABASE [asdd] FROM DISK = N'/var/opt/mssql/asdd_backup.bak' WITH REPLACE" -C

#sudo docker exec -it sql111 bash
#sudo /opt/mssql-tools18/bin/sqlcmd -S 192.168.1.60 -U sa -P '<DATABASE_PASSWORD>' -Q "BACKUP DATABASE [asdd] TO DISK = N'/var/opt/mssql/asdd_backup.bak' WITH INIT"
#sudo /opt/mssql-tools18/bin/sqlcmd -S 192.168.1.60 -U sa -P '<DATABASE_PASSWORD>' -Q "SELECT name FROM sys.databases WHERE name = N'asdd';" -C
#sudo /opt/mssql-tools18/bin/sqlcmd -S 192.168.1.60 -U sa -P '<DATABASE_PASSWORD>' -d asdd -Q "SELECT name FROM sys.tables;" -C
#sudo /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "<DATABASE_PASSWORD>" -Q "ALTER DATABASE asdd SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE asdd;" -C

#curl -X POST http://192.168.1.103:5034/api/Account/login -H "Content-Type: application/json" -d '{"email":"admin@gmail.com","password":"123456"}'
#curl -X POST http://app-lb-647882260.eu-north-1.elb.amazonaws.com:5034/api/Account/login -H "Content-Type: application/json" -d '{"email":"admin@gmail.com","password":"123456"}'