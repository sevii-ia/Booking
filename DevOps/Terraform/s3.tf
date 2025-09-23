# Створюємо S3 бакет з унікальним іменем
resource "aws_s3_bucket" "my_bucket" {
  bucket = "my-bucket-vsevolod0823"
  
  tags = {
    Name = "My Terraform Bucket"
    Description = "S3 bucket for backups and storage managed by Terraform"
  }
}

# Налаштовуємо правила публічного доступу до бакету
resource "aws_s3_bucket_public_access_block" "public_access" {
  bucket                  = aws_s3_bucket.my_bucket.id
  block_public_acls       = true
  ignore_public_acls      = true
  block_public_policy     = true
  restrict_public_buckets = true
}

# Створюємо порожню папку booking у бакеті для організації файлів
resource "aws_s3_object" "object_folder" {
  bucket = aws_s3_bucket.my_bucket.id
  key    = "booking/"
  content = ""

  tags = {
    Name = "Booking"
    Description = "Folder placeholder in S3 bucket"
  }
}

# Додаємо файл резервної копії Jenkins у папку booking
resource "aws_s3_object" "jenkins_backup" {
  bucket = aws_s3_bucket.my_bucket.id
  key    = "booking/jenkins_backup.tar.gz"
  source = "./Access/jenkins_backup.tar.gz"

  tags = {
    Name = "Jenkins BackUp"
    Description = "Backup archive of Jenkins data"
  }
}

# Додаємо файл резервної копії MySQL у папку booking
resource "aws_s3_object" "mysql_backup" {
  bucket = aws_s3_bucket.my_bucket.id
  key    = "booking/bookinkdb_backup.bak"
  source = "./Access/bookinkdb_backup.bak"

  tags = {
    Name = "MySql BackUp"
    Description = "Backup file for MySQL database"
  }
}