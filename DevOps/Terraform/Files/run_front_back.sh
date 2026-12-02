#!/bin/bash

# Update the system and install basic tools.
sudo apt-get update -y
sudo apt-get install -y curl unzip software-properties-common

# Install the CloudWatch Agent.
sudo wget https://s3.amazonaws.com/amazoncloudwatch-agent/ubuntu/amd64/latest/amazon-cloudwatch-agent.deb
sudo dpkg -i amazon-cloudwatch-agent.deb

# Configure CloudWatch to collect memory usage.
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

# Start the CloudWatch Agent with the local configuration.
/opt/aws/amazon-cloudwatch-agent/bin/amazon-cloudwatch-agent-ctl \
-a fetch-config -m ec2 -c file:/opt/aws/amazon-cloudwatch-agent/bin/config.json -s

# Install required packages.
sudo apt-get install ca-certificates curl
sudo install -m 0755 -d /etc/apt/keyrings
sudo curl -fsSL https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc
sudo chmod a+r /etc/apt/keyrings/docker.asc

# Add the Docker signing key and repository.
echo \
  "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.asc] https://download.docker.com/linux/ubuntu \
  $(. /etc/os-release && echo "${UBUNTU_CODENAME:-$VERSION_CODENAME}") stable" | \
  sudo tee /etc/apt/sources.list.d/docker.list > /dev/null

# Install Docker.
sudo apt-get update
sudo apt-get install -y docker-ce
sudo systemctl start docker
sudo systemctl enable docker
sleep 60

# Clone the source repository.
sudo apt install git -y
git clone --branch main --single-branch https://github.com/sevii-ia/Booking.git

# Log in to Docker Hub.
: "${DOCKERHUB_USERNAME:?Set DOCKERHUB_USERNAME before running this script}"
: "${DOCKERHUB_TOKEN:?Set DOCKERHUB_TOKEN before running this script}"
printf '%s' "$DOCKERHUB_TOKEN" | sudo docker login --username "$DOCKERHUB_USERNAME" --password-stdin

# Build and push the Docker image.
sudo mv ./Booking/DevOps/Docker/Dockerfile ./Booking/Programmers/BookingApp/Dockerfile
sudo docker build -t livoapp ./Booking/Programmers/BookingApp/
sudo docker tag livoapp vsevolod0823/livoapp:latest
sudo docker push vsevolod0823/livoapp:latest
sleep 30

# Start the container.
sudo docker run -d --restart=on-failure -v /Booking/Programmers/BookingApp/BookingApp/wwwroot:/app/wwwroot --name livoapp -p 80:8080 vsevolod0823/livoapp:latest
