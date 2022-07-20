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

variable "staging-api-image" {
  type = string
  default = "api-v1.0.0-rc8"
}

variable "staging-frontend-image" {
  type = string
  default = "frontend-v1.0.0-rc8"
}

variable "cert-arn" {
  type = string
  default = "arn:aws:acm:eu-central-1:865207036790:certificate/079ddee4-459e-4f49-95eb-548c24353b50"
}

variable "documentdb_username" {
  type = string
  default = "patenmatch"
  sensitive = true
}

variable "documentdb_password" {
  type = string
  sensitive = true
}

variable "jwt_secret" {
  type = string
  sensitive = true
}
