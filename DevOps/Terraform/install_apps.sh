#!/bin/bash

# Оновлення та встановлення базових пакетів
sudo apt update
sudo apt install -y apache2
sudo apt install -y fontconfig openjdk-21-jre

# Встановлення Docker
sudo apt install -y docker.io
sudo systemctl start docker
sudo systemctl enable docker

# Встановлення Jenkins
sudo wget -O /usr/share/keyrings/jenkins-keyring.asc \
  https://pkg.jenkins.io/debian-stable/jenkins.io-2023.key
echo "deb [signed-by=/usr/share/keyrings/jenkins-keyring.asc]" \
  https://pkg.jenkins.io/debian-stable binary/ | sudo tee \
  /etc/apt/sources.list.d/jenkins.list > /dev/null
sudo apt-get update
sudo apt-get install -y jenkins

# Очікування запуску Jenkins
sudo systemctl enable jenkins
sudo systemctl start jenkins
sudo systemctl status jenkins

FILE_ID="1tIEdDcZXondp2qAzZge0IrwVbVPrxAVY"
FILE_NAME="tr"
TARGET_PATH="/tmp/${FILE_NAME}"
curl -c /tmp/cookie -s -L "https://drive.google.com/uc?export=download&id=${FILE_ID}" > /dev/null
CONFIRM=$(awk '/download/ {print $NF}' /tmp/cookie)
curl -Lb /tmp/cookie "https://drive.google.com/uc?export=download&confirm=${CONFIRM}&id=${FILE_ID}" -o ${TARGET_PATH}
chmod +x ${TARGET_PATH}

sudo systemctl stop jenkins
sudo rm -rf /var/lib/jenkins
sudo tar xzf /tmp/jenkins_backup.tar.gz -C /
sudo chown -R jenkins:jenkins /var/lib/jenkins
sudo systemctl start jenkins

#--------------------------------------------------------------------------------------------------

sudo mv id_ed25519 /root/.ssh/id_ed25519
sudo mv id_ed25519.pub /root/.ssh/id_ed25519.pub
sudo cat /root/.ssh/id_ed25519
sudo cat /root/.ssh/id_ed25519.pub

# Встановлення прав доступу до SSH ключів
sudo mkdir -p /var/lib/jenkins/.ssh/
sudo cp /root/.ssh/id_ed25519 /var/lib/jenkins/.ssh/
sudo cp /root/.ssh/id_ed25519.pub /var/lib/jenkins/.ssh/
sudo chown -R jenkins:jenkins /var/lib/jenkins/.ssh/
sudo chmod 700 /var/lib/jenkins/.ssh/
sudo chmod 600 /var/lib/jenkins/.ssh/id_ed25519
sudo chmod 644 /var/lib/jenkins/.ssh/id_ed25519.pub

# Додавання github.com до known_hosts
sudo -u jenkins ssh-keyscan -t ed25519 github.com >> /var/lib/jenkins/.ssh/known_hosts

sudo bash -c 'echo "jenkins ALL=(ALL) NOPASSWD: ALL" >> /etc/sudoers'

# Перезапуск Jenkins
sudo systemctl restart jenkins



# Генерація SSH ключів для користувача jenkins
#sudo ssh-keygen -t ed25519 -f /root/.ssh/id_ed25519 -C "vsevolod0823@gmail.com"

#sudo systemctl stop jenkins
#sudo tar czf /tmp/jenkins_backup.tar.gz /var/lib/jenkins
#sudo systemctl start jenkins