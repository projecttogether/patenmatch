variable "prj_prefix" {
  type = string
  default = "buddyapp"
}

variable "image-staging-api" {
  type = string
  default = "api-ed09210bc6b48ca1f96c1a01c1f067a13edca139"
}

variable "vpc" {
  type = string
  default = "vpc-e038328b"
}

variable "public_subnets" {
  type = list
  default = ["subnet-789"]
}

variable "api-cert-arn" {
  type = string
  default = "arn:aws:acm:eu-central-1:865207036790:certificate/e00a301c-c3ac-43f2-9fa9-f8a7cb3cf3ab"
}
