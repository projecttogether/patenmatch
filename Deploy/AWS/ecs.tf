resource "aws_ecs_cluster" "prod" {
  name = "${var.prj_prefix}-prod-cluster"
  setting {
    name  = "containerInsights"
    value = "enabled"
  }
}

resource "aws_ecs_cluster_capacity_providers" "prod" {
  cluster_name = aws_ecs_cluster.prod.name
  capacity_providers = ["FARGATE", "FARGATE_SPOT"]
}
