#!/bin/bash

# Оновлення та встановлення базових пакетів
sudo apt update
sudo apt install -y apache2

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

# Встановлення Java
sleep 30
sudo apt install -y fontconfig openjdk-21-jre
sleep 30

# Очікування запуску Jenkins
sudo systemctl enable jenkins
sleep 120
echo 'JAVA_ARGS="-Djenkins.install.runSetupWizard=false"' | sudo tee -a /etc/default/jenkins
sudo mkdir -p /var/lib/jenkins/init.groovy.d
sudo mv basic-security.groovy /var/lib/jenkins/init.groovy.d/basic-security.groovy
sudo chown jenkins:jenkins /var/lib/jenkins/init.groovy.d/basic-security.groovy
sudo chmod 644 /var/lib/jenkins/init.groovy.d/basic-security.groovy
sudo systemctl start jenkins
sudo systemctl status jenkins
sudo rm /var/lib/jenkins/secrets/initialAdminPassword

GITHUB_TOKEN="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"
REPO_OWNER="sevii-ia"
REPO_NAME="Booking"
KEY_TITLE="Jenkins CI key"
EMAIL="vsevolod0823@gmail.com"

# Генерація SSH ключів для користувача jenkins
sudo ssh-keygen -t ed25519 -f /root/.ssh/id_ed25519 -C "$EMAIL" -N "" -q

sudo cat /root/.ssh/id_ed25519.pub
sudo cat /root/.ssh/id_ed25519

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

# Додавання SSH ключа до GitHub
PUBKEY=$(cat /root/.ssh/id_ed25519.pub)

curl -X POST -H "Authorization: token $GITHUB_TOKEN" \
  -H "Accept: application/vnd.github+json" \
  https://api.github.com/repos/$REPO_OWNER/$REPO_NAME/keys \
  -d "{\"title\":\"$KEY_TITLE\",\"key\":\"$PUBKEY\",\"read_only\":true}"

echo "SSH key added to GitHub repo $REPO_OWNER/$REPO_NAME as '$KEY_TITLE'"

# Перезапуск Jenkins
#sudo systemctl restart jenkins

#sudo ssh-keygen -t ed25519 -f /root/.ssh/id_ed25519 -C "vsevolod0823@gmail.com"
