###### API
resource "aws_ecs_task_definition" "staging-api" {
  family = "${var.prj_prefix}-staging-api"
  cpu = 256
  memory = 512
  container_definitions = jsonencode([{
    "name": "api",
    "image": "${aws_ecr_repository.main.repository_url}:${var.staging-api-image}",
    "portMappings": [
      {
        "containerPort": 80,
        "hostPort": 80,
        "protocol": "tcp"
      }
    ],
    "essential": true,
    "environment": [
      { "name": "AWS__ProjectPrefix", "value": var.prj_prefix },
      { "name": "AWS__LogoUploadBucketName", "value": aws_s3_bucket.organization-logos.bucket },
      { "name": "AWS__LogoUploadBucketUrl", "value": "https://${aws_s3_bucket.organization-logos.bucket_domain_name}" },
      { "name": "DatabaseType", "value": "Postgres" },
      { "name": "Postgres__ConnectionString", "value": "Host=patenmatch-db.cwpvzmpcmxwe.eu-central-1.rds.amazonaws.com;Database=patenmatch-staging;Username=patenmatch;Password=${var.postgres_password};SSL Mode=VerifyFull;Root Certificate=global-bundle.p7b" },
      { "name": "Jwt__Secret", "value": var.jwt_secret },
      { "name": "Api__ApiKey", "value": var.api_key },
      { "name": "Api__BaseUrl", "value": "https://api.staging.patenmatch.de" },
      { "name": "HCaptcha__Secret", "value": var.hcaptcha-secret },
      { "name": "ASPNETCORE_ENVIRONMENT", "value": "Staging" }
    ],
    "logConfiguration": {
      "logDriver": "awslogs",
      "options": {
        "awslogs-group": "buddyapp-container-staging",
        "awslogs-region": "eu-central-1",
        "awslogs-create-group": "true",
        "awslogs-stream-prefix": "buddyapp-api-staging"
      }
    }
  }])
  task_role_arn = aws_iam_role.api-task-role.arn
  execution_role_arn = aws_iam_role.task-execution-role.arn
  requires_compatibilities = [ "FARGATE" ]
  network_mode = "awsvpc"
}

resource "aws_ecs_service" "staging-api" {
  name = "${var.prj_prefix}-staging-api"
  cluster = aws_ecs_cluster.prod.id
  task_definition = aws_ecs_task_definition.staging-api.arn
  desired_count = 1
  depends_on = [
    aws_lb_listener.http
  ]

  capacity_provider_strategy {
    base = 0
    weight = 30
    capacity_provider = "FARGATE_SPOT"
  }

  network_configuration {
    security_groups = [aws_security_group.task.id]
    subnets = [ "subnet-0f5daf65", "subnet-4b0e2636", "subnet-44556a09" ]
    assign_public_ip = true
  }

  load_balancer {
    target_group_arn = aws_lb_target_group.staging-api.id
    container_name = "api"
    container_port = 80
  }
}

###### Frontend
resource "aws_ecs_task_definition" "staging-admin-frontend" {
  family = "${var.prj_prefix}-staging-admin-frontend"
  cpu = 256
  memory = 512
  container_definitions = jsonencode([{
    "name": "admin-frontend",
    "image": "${aws_ecr_repository.main.repository_url}:${var.staging-admin-frontend-image}",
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
        "awslogs-group": "buddyapp-container-staging",
        "awslogs-region": "eu-central-1",
        "awslogs-create-group": "true",
        "awslogs-stream-prefix": "buddyapp-api-staging"
      }
    }
  }])
  task_role_arn = aws_iam_role.api-task-role.arn
  execution_role_arn = aws_iam_role.task-execution-role.arn
  requires_compatibilities = [ "FARGATE" ]
  network_mode = "awsvpc"
}

resource "aws_ecs_service" "staging-admin-frontend" {
  name = "${var.prj_prefix}-staging-admin-frontend"
  cluster = aws_ecs_cluster.prod.id
  task_definition = aws_ecs_task_definition.staging-admin-frontend.arn
  desired_count = 1
  depends_on = [
    aws_lb_listener.http
  ]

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
    target_group_arn = aws_lb_target_group.staging-admin-frontend.id
    container_name = "admin-frontend"
    container_port = 80
  }
}
