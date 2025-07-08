resource "aws_s3_bucket" "my_bucket" {
  bucket = "my-bucket-vsevolod0823"
  
  tags = {
    Name = "My Terraform Bucket"
  }
}

resource "aws_s3_bucket_public_access_block" "public_access" {
  bucket                  = aws_s3_bucket.my_bucket.id
  block_public_acls       = false
  ignore_public_acls      = false
  block_public_policy     = false
  restrict_public_buckets = false
}

resource "aws_s3_bucket_policy" "allow_public_read" {
  bucket = aws_s3_bucket.my_bucket.id

  policy = jsonencode({
    Version = "2012-10-17",
    Statement = [
      {
        Sid       = "PublicReadGetObject",
        Effect    = "Allow",
        Principal = "*",
        Action    = "s3:GetObject",
        Resource  = "${aws_s3_bucket.my_bucket.arn}/*"
      }
    ]
  })

  depends_on = [aws_s3_bucket_public_access_block.public_access]
}

resource "aws_s3_object" "object_folder" {
  bucket = aws_s3_bucket.my_bucket.id
  key    = "booking/"
  content = ""

  tags = {
    Name = "Booking"
  }
}

resource "aws_s3_object" "jenkins_backup" {
  bucket = aws_s3_bucket.my_bucket.id
  key    = "booking/jenkins_backup.tar.gz"
  source = "./Access/jenkins_backup.tar.gz"

  tags = {
    Name = "Jenkins BackUp"
  }
}

resource "aws_s3_object" "mysql_backup" {
  bucket = aws_s3_bucket.my_bucket.id
  key    = "booking/asdd_backup.bak"
  source = "./Access/asdd_backup.bak"

  tags = {
    Name = "MySql BackUp"
  }
}