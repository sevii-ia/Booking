resource "aws_s3_bucket" "my_bucket" {
  bucket = "my-bucket-vsevolod0823"
  tags = {
    Name = "My Terraform Bucket"
  }
}

resource "aws_s3_object" "object_folder" {
  bucket = aws_s3_bucket.my_bucket.id
  key    = "myfolder-test/"
  content = ""
  tags = {
    Name = "My Folder"
  }
}

resource "aws_s3_object" "object_image" {
  bucket = aws_s3_bucket.my_bucket.id
  key    = "myfolder-test/devops.jpg"
  source = "Files/devops.jpg"
  tags = {
    Name = "devops.jpg Image"
  }
}