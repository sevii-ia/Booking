variable "access_key" {
    type = string
    default = "AKIAST6S7DR56GLW4BGZ"
}

variable "secret_key" {
    type = string
    default = "N+VUgOZfvYMPZJV3EC6yevjQFz8TjOZkXjGx3lam"
}

variable "docker_password" {
    type = string
    default = "dckr_pat_lMOkT-Bsl-aRjq3xSN_ASis8jIQ"
}

variable "create_mysql_instance" {
  description = "Створювати EC2 для MySQL"
  type        = bool
  default     = false
}