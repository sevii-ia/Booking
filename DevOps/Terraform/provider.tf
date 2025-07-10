# Конфігурація AWS провайдера для роботи в регіоні eu-north-1 (Стокгольм)
provider "aws" {
    region     = "eu-north-1"
    access_key = var.access_key
    secret_key = var.secret_key
}
