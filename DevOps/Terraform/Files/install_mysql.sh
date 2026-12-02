#!/bin/bash

# Встановлення необхідних пакетів
sudo apt-get install ca-certificates curl
sudo install -m 0755 -d /etc/apt/keyrings
sudo curl -fsSL https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc
sudo chmod a+r /etc/apt/keyrings/docker.asc

# Завантаження та встановлення AWS CLI
sudo apt install -y unzip
curl "https://awscli.amazonaws.com/awscli-exe-linux-x86_64.zip" -o "awscliv2.zip"
unzip awscliv2.zip
sudo ./aws/install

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

# Підготовка директорії для MSSQL
sudo mkdir -p /opt/mssql
sudo chown -R 10001:0 /opt/mssql
sudo chmod -R 770 /opt/mssql

# Додавання репозиторію Microsoft та встановлення SQL tools
sudo wget -qO- https://packages.microsoft.com/keys/microsoft.asc | sudo tee /etc/apt/trusted.gpg.d/microsoft.asc > /dev/null
sudo echo "deb [arch=amd64,arm64,armhf signed-by=/etc/apt/trusted.gpg.d/microsoft.asc] https://packages.microsoft.com/ubuntu/24.04/prod noble main" | sudo tee /etc/apt/sources.list.d/mssql-release.list
sudo apt-get update
sudo ACCEPT_EULA=Y apt-get install -y mssql-tools18 unixodbc-dev

# Завантаження резервної копії БД
aws s3 cp s3://my-bucket-vsevolod0823/booking/bookinkdb_backup.bak /opt/mssql/bookinkdb_backup.bak
sudo chmod 777 /opt/mssql/bookinkdb_backup.bak

# Запуск MSSQL контейнера
: "${MSSQL_SA_PASSWORD:?Set MSSQL_SA_PASSWORD before running this script}"
sudo docker run --restart=on-failure -v /opt/mssql:/var/opt/mssql -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=${MSSQL_SA_PASSWORD}" -p 1433:1433 --name sql111 --hostname sql1 -d mcr.microsoft.com/mssql/server:2022-latest

# Відновлення БД з бекапу
sleep 30
sudo docker exec sql111 /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -N -C -Q "RESTORE DATABASE [BookingDb] FROM DISK = N'/var/opt/mssql/bookinkdb_backup.bak' WITH MOVE 'BookingDb_Data' TO '/var/opt/mssql/data/asdd.mdf', MOVE 'BookingDb_Logs' TO '/var/opt/mssql/data/asdd_log.ldf', REPLACE"
