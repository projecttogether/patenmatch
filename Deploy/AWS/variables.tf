variable "prj_prefix" {
  type = string
  default = "buddyapp"
}

variable "vpc" {
  type = string
  default = "vpc-e038328b"
}

variable "public_subnets" {
  type = list
  default = ["subnet-789"]
}

variable "prod-api-image" {
  type = string
  default = "api-v1.1.1"
}

variable "prod-admin-frontend-image" {
  type = string
  #default = "admin-frontend-v1.1.1"
  default = "frontend-v1.1.1"
}

variable "staging-api-image" {
  type = string
  default = "api-v1.2.0-alpha4"
}

variable "staging-admin-frontend-image" {
  type = string
  #default = "admin-frontend-v1.2.0-alpha4"
  default = "frontend-v1.2.0-alpha4"
}

variable "cert-arn" {
  type = string
  default = "arn:aws:acm:eu-central-1:865207036790:certificate/d64c492a-fdc8-402c-995f-110384e2fe0f"
}

variable "postgres_password" {
  type = string
  sensitive = true
}

variable "jwt_secret" {
  type = string
  sensitive = true
}

variable "api_key" {
  type = string
  sensitive = true
}
