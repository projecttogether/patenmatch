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
  default = "api-v1.4.1"
}

variable "prod-admin-frontend-image" {
  type = string
  default = "admin-frontend-v1.4.1"
}

variable "staging-api-image" {
  type = string
  default = "api-v2.0.0-alpha3"
}

variable "staging-admin-frontend-image" {
  type = string
  default = "admin-frontend-v2.0.0-alpha3"
}

variable "cert-arn" {
  type = string
  default = "arn:aws:acm:eu-central-1:865207036790:certificate/d64c492a-fdc8-402c-995f-110384e2fe0f"
}

variable "cert-arn_cloud_distribution" {
  type = string
  default = "arn:aws:acm:us-east-1:865207036790:certificate/74e12d77-2f9b-410e-8dba-338d7a6148c8"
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

variable "domain" {
  type = string
  default = "patenmatch.de"
}

variable "grafana-cname" {
  type = string
  default = "ec2-3-120-235-222.eu-central-1.compute.amazonaws.com."
}

variable "hcaptcha-secret" {
  type = string
  sensitive = true
}
