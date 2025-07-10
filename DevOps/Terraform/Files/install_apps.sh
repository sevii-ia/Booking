#!/bin/bash

# Оновлення списку пакетів та встановлення базових необхідних пакетів: Apache2, Fontconfig, Java JRE 21
sudo apt update
sudo apt install -y apache2
sudo apt install -y fontconfig openjdk-21-jre

# Завантаження та встановлення AWS CLI
curl "https://awscli.amazonaws.com/awscli-exe-linux-x86_64.zip" -o "awscliv2.zip"
unzip awscliv2.zip
sudo ./aws/install

# Якщо файл .env існує, експортуємо всі змінні оточення з нього, інакше виводимо помилку та завершуємо скрипт
if [ -f .env ]; then
  export $(grep -v '^#' .env | xargs)
else
  echo ".env файл не знайдено"
  exit 1
fi

# Встановлення агента AWS CloudWatch для моніторингу логів і метрик
sudo wget https://s3.amazonaws.com/amazoncloudwatch-agent/ubuntu/amd64/latest/amazon-cloudwatch-agent.deb
sudo dpkg -i -E ./amazon-cloudwatch-agent.deb

# Конфігурація агента CloudWatch:
# - збирає логи з /var/log/syslog, відправляє в лог-групу /ec2/instance/logs
# - збирає метрики по процесах apache2, dockerd, jenkins (кількість процесів)
sudo cat <<EOF | sudo tee /opt/aws/amazon-cloudwatch-agent/bin/config.json
{
  "logs": {
    "logs_collected": {
      "files": {
        "collect_list": [
          {
            "file_path": "/var/log/syslog",
            "log_group_name": "/ec2/instance/logs",
            "log_stream_name": "{instance_id}-syslog"
          }
        ]
      }
    }
  },
  "metrics": {
    "append_dimensions": {
      "InstanceId": "\${aws:InstanceId}"
    },
    "metrics_collected": {
      "procstat": [
        {
          "pattern": "apache2",
          "measurement": [
            "pid_count"
          ],
          "metrics_collection_interval": 60
        },
        {
          "pattern": "dockerd",
          "measurement": [
            "pid_count"
          ],
          "metrics_collection_interval": 60
        },
        {
          "pattern": "jenkins",
          "measurement": [
            "pid_count"
          ],
          "metrics_collection_interval": 60
        }
      ]
    }
  }
}
EOF

# Запуск агента CloudWatch з заданою конфігурацією на EC2 інстансі
sudo /opt/aws/amazon-cloudwatch-agent/bin/amazon-cloudwatch-agent-ctl \
  -a fetch-config -m ec2 -c file:/opt/aws/amazon-cloudwatch-agent/bin/config.json -s

# Встановлення Docker
sudo apt-get install ca-certificates curl
sudo install -m 0755 -d /etc/apt/keyrings
sudo curl -fsSL https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc
sudo chmod a+r /etc/apt/keyrings/docker.asc

# Додавання офіційного Docker GPG ключа
echo \
  "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.asc] https://download.docker.com/linux/ubuntu \
  $(. /etc/os-release && echo "${UBUNTU_CODENAME:-$VERSION_CODENAME}") stable" | \
  sudo tee /etc/apt/sources.list.d/docker.list > /dev/null

# Додавання Docker репозиторію для Ubuntu з підтримкою архітектури
sudo apt-get update
sudo apt-get install -y docker-ce

sudo systemctl start docker
sudo systemctl enable docker

# Встановлення Jenkins
# Додавання ключа репозиторію Jenkins
sudo wget -O /usr/share/keyrings/jenkins-keyring.asc \
  https://pkg.jenkins.io/debian-stable/jenkins.io-2023.key

# Додавання репозиторію Jenkins в список джерел apt
echo "deb [signed-by=/usr/share/keyrings/jenkins-keyring.asc]" \
  https://pkg.jenkins.io/debian-stable binary/ | sudo tee \
  /etc/apt/sources.list.d/jenkins.list > /dev/null

# Оновлення списку пакетів і встановлення Jenkins
sudo apt-get update
sudo apt-get install -y jenkins

# Включення автозапуску та запуск Jenkins
sudo systemctl enable jenkins
sudo systemctl start jenkins

# Завантаження резервної копії Jenkins з S3
sudo wget -O /tmp/jenkins_backup.tar.gz https://my-bucket-vsevolod0823.s3.eu-north-1.amazonaws.com/booking/jenkins_backup.tar.gz

# Видалення поточної Jenkins папки даних, розпакування резервної копії і установка прав власності
sudo rm -rf /var/lib/jenkins
sudo tar xzf /tmp/jenkins_backup.tar.gz -C /
sudo chown -R jenkins:jenkins /var/lib/jenkins

# Перезапуск Jenkins для застосування змін
sudo systemctl restart jenkins

# Переміщення SSH ключів у кореневу SSH директорію
sudo mv /tmp/id_ed25519 /root/.ssh/id_ed25519
sudo mv /tmp/id_ed25519.pub /root/.ssh/id_ed25519.pub

# Вивід вмісту SSH ключів для перевірки
sudo cat /root/.ssh/id_ed25519
sudo cat /root/.ssh/id_ed25519.pub

# Підготовка SSH ключів для користувача Jenkins:
# Створення .ssh директорії, копіювання ключів, встановлення власності і прав доступу
sudo mkdir -p /var/lib/jenkins/.ssh/
sudo cp /root/.ssh/id_ed25519 /var/lib/jenkins/.ssh/
sudo cp /root/.ssh/id_ed25519.pub /var/lib/jenkins/.ssh/
sudo chown -R jenkins:jenkins /var/lib/jenkins/.ssh/
sudo chmod 700 /var/lib/jenkins/.ssh/
sudo chmod 600 /var/lib/jenkins/.ssh/id_ed25519
sudo chmod 644 /var/lib/jenkins/.ssh/id_ed25519.pub

# Додавання github.com до відомих хостів Jenkins (щоб уникнути запитів підтвердження)
sudo -u jenkins ssh-keyscan -t ed25519 github.com >> /var/lib/jenkins/.ssh/known_hosts

# Додавання до sudoers файлу права для користувача jenkins виконувати команди без пароля
sudo bash -c 'echo "jenkins ALL=(ALL) NOPASSWD: ALL" >> /etc/sudoers'

# Перезапуск Jenkins після змін
sudo systemctl restart jenkins

#--------------------------------------------------------------------------------------------------

# Приклади команд для генерації SSH ключів для jenkins
#sudo ssh-keygen -t ed25519 -f /root/.ssh/id_ed25519 -C "vsevolod0823@gmail.com"

# Приклади резервного копіювання Jenkins
#sudo systemctl stop jenkins
#sudo tar czf /tmp/jenkins_backup.tar.gz /var/lib/jenkins
#sudo systemctl start jenkins
