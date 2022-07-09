resource "aws_ecs_cluster" "staging" {
  name = "${var.prj_prefix}-staging-cluster"
  setting {
    name  = "containerInsights"
    value = "enabled"
  }
}

resource "aws_ecs_cluster_capacity_providers" "staging" {
  cluster_name = aws_ecs_cluster.staging.name
  capacity_providers = ["FARGATE_SPOT"]
}

resource "aws_ecs_task_definition" "staging-api" {
  family = "${var.prj_prefix}-staging-api"
  container_definitions = jsonencode([{
    "name": "api",
    "image": "${aws_ecr_repository.main.repository_url}:${var.image-staging-api}",
    #"cpu": 256,
    #"memory": 512,
    "portMappings": [
      {
        "containerPort": 80,
        "hostPort": 80,
        "protocol": "tcp"
      }
    ],
    "essential": true,
    "environment": [],
    "logConfiguration": {
      "logDriver": "awslogs",
      "options": {
        "awslogs-group": "buddyapp-container",
        "awslogs-region": "eu-central-1",
        "awslogs-create-group": "true",
        "awslogs-stream-prefix": "buddyapp-api"
      }
    }
  }])
  task_role_arn = aws_iam_role.api-task-role.arn
  execution_role_arn = aws_iam_role.task-execution-role.arn
  requires_compatibilities = [ "FARGATE" ]
  network_mode = "awsvpc"
  cpu = 256
  memory = 512
}

resource "aws_ecs_service" "staging-api" {
  name = "${var.prj_prefix}-staging-api-service"
  cluster = aws_ecs_cluster.staging.id
  task_definition = aws_ecs_task_definition.staging-api.arn
  desired_count = 1
  depends_on = [
    aws_lb_listener.http
  ]

  # Only use SPOT instances for now
  capacity_provider_strategy {
    base = 0
    weight = 100
    capacity_provider = "FARGATE_SPOT"
  }

  network_configuration {
    security_groups = [aws_security_group.task.id]
    subnets = [ "subnet-0f5daf65", "subnet-4b0e2636", "subnet-44556a09" ]
    assign_public_ip = true
  }

  load_balancer {
    target_group_arn = aws_lb_target_group.main.id
    container_name = "api"
    container_port = 80
  }
}
