resource "aws_s3_bucket" "my_bucket" {
  bucket = "my-bucket-vsevolod0823"
  tags = {
    Name = "My Terraform Bucket"
  }
}

resource "aws_s3_object" "object_folder" {
  bucket = aws_s3_bucket.my_bucket.id
  key    = "booking/"
  content = ""
  tags = {
    Name = "Booking"
  }
}

resource "aws_s3_object" "object_image" {
  bucket = aws_s3_bucket.my_bucket.id
  key    = "booking/jenkins_backup.tar.gz"
  source = "Access/jenkins_backup.tar.gz"
  tags = {
    Name = "Jenkins BackUp"
  }
}