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
  default = "api-v1.1.0"
}

variable "prod-frontend-image" {
  type = string
  default = "frontend-v1.1.0"
}

variable "cert-arn" {
  type = string
  default = "arn:aws:acm:eu-central-1:865207036790:certificate/079ddee4-459e-4f49-95eb-548c24353b50"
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
