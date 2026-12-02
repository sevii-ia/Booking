# Create an S3 bucket with a unique name.
resource "aws_s3_bucket" "my_bucket" {
  bucket = "my-bucket-vsevolod0823"
  
  tags = {
    Name = "My Terraform Bucket"
    Description = "S3 bucket for backups and storage managed by Terraform"
  }
}

# Configure the bucket public-access settings.
resource "aws_s3_bucket_public_access_block" "public_access" {
  bucket                  = aws_s3_bucket.my_bucket.id
  block_public_acls       = true
  ignore_public_acls      = true
  block_public_policy     = true
  restrict_public_buckets = true
}

# Create an empty booking prefix for organizing files.
resource "aws_s3_object" "object_folder" {
  bucket = aws_s3_bucket.my_bucket.id
  key    = "booking/"
  content = ""

  tags = {
    Name = "Booking"
    Description = "Folder placeholder in S3 bucket"
  }
}

# Upload the Jenkins backup to the booking prefix.
resource "aws_s3_object" "jenkins_backup" {
  bucket = aws_s3_bucket.my_bucket.id
  key    = "booking/jenkins_backup.tar.gz"
  source = "./Access/jenkins_backup.tar.gz"

  tags = {
    Name = "Jenkins BackUp"
    Description = "Backup archive of Jenkins data"
  }
}

# Upload the database backup to the booking prefix.
resource "aws_s3_object" "mysql_backup" {
  bucket = aws_s3_bucket.my_bucket.id
  key    = "booking/bookinkdb_backup.bak"
  source = "./Access/bookinkdb_backup.bak"

  tags = {
    Name = "MySql BackUp"
    Description = "Backup file for MySQL database"
  }
}
