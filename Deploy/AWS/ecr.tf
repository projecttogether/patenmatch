resource "aws_ecr_repository" "main" {
  name = "${var.prj_prefix}-container-registry"
}
