# Створення VPC з CIDR блоком 192.168.1.0/24 для ізольованої мережі додатку
resource "aws_vpc" "main" {
  cidr_block = "192.168.1.0/24"

  tags = {
    Name        = "main-vpc"
    Description = "VPC for main infrastructure"
  }
}

# Публічні підмережі у двох зонах доступності з автоматичним призначенням публічних IP
resource "aws_subnet" "public_1" {
  vpc_id                  = aws_vpc.main.id
  cidr_block              = "192.168.1.0/26"
  availability_zone       = "eu-north-1a"
  map_public_ip_on_launch = true

  tags = {
    Name        = "public-subnet-1"
    Description = "Public Subnet 1 in eu-north-1a"
  }
}

resource "aws_subnet" "public_2" {
  vpc_id                  = aws_vpc.main.id
  cidr_block              = "192.168.1.64/26"
  availability_zone       = "eu-north-1b"
  map_public_ip_on_launch = true

  tags = {
    Name        = "public-subnet-2"
    Description = "Public Subnet 2 in eu-north-1b"
  }
}

# Приватні підмережі у двох зонах доступності без публічного IP
resource "aws_subnet" "private_1" {
  vpc_id            = aws_vpc.main.id
  cidr_block        = "192.168.1.128/26"
  availability_zone = "eu-north-1a"

  tags = {
    Name        = "private-subnet-1"
    Description = "Private Subnet 1 in eu-north-1a"
  }
}

resource "aws_subnet" "private_2" {
  vpc_id            = aws_vpc.main.id
  cidr_block        = "192.168.1.192/26"
  availability_zone = "eu-north-1b"

  tags = {
    Name        = "private-subnet-2"
    Description = "Private Subnet 2 in eu-north-1b"
  }
}

# Elastic IP для NAT Gateway
resource "aws_eip" "nat" {
  depends_on = [aws_internet_gateway.gw]
}

# NAT Gateway у першій публічній підмережі
resource "aws_nat_gateway" "nat" {
  allocation_id = aws_eip.nat.id
  subnet_id     = aws_subnet.public_1.id

  tags = {
    Name = "main-nat-gateway"
  }
}

# Таблиця маршрутизації для приватних підмереж
resource "aws_route_table" "private" {
  vpc_id = aws_vpc.main.id

  route {
    cidr_block     = "0.0.0.0/0"
    nat_gateway_id = aws_nat_gateway.nat.id
  }

  tags = {
    Name = "private-route-table"
  }
}

# Прив’язка таблиці маршрутизації до приватних підмереж
resource "aws_route_table_association" "private_1" {
  subnet_id      = aws_subnet.private_1.id
  route_table_id = aws_route_table.private.id
}

resource "aws_route_table_association" "private_2" {
  subnet_id      = aws_subnet.private_2.id
  route_table_id = aws_route_table.private.id
}

# Інтернет-шлюз для надання доступу в інтернет публічним підмережам
resource "aws_internet_gateway" "gw" {
  vpc_id = aws_vpc.main.id

  tags = {
    Name        = "main-igw"
    Description = "Internet Gateway for public access"
  }
}

# Таблиця маршрутизації для публічних підмереж, яка направляє весь трафік в інтернет через інтернет-шлюз
resource "aws_route_table" "public" {
  vpc_id = aws_vpc.main.id

  tags = {
    Name        = "public-route-table"
    Description = "Route table for public subnets"
  }

  route {
    cidr_block = "0.0.0.0/0"
    gateway_id = aws_internet_gateway.gw.id
  }
}

# Прив’язка таблиці маршрутизації до публічних підмереж
resource "aws_route_table_association" "public_1" {
  subnet_id      = aws_subnet.public_1.id
  route_table_id = aws_route_table.public.id
}

resource "aws_route_table_association" "public_2" {
  subnet_id      = aws_subnet.public_2.id
  route_table_id = aws_route_table.public.id
}