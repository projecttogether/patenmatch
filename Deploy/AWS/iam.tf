# Role the task runs with
resource "aws_iam_role" "api-task-role" {
  name = "${var.prj_prefix}-api-task-role"
  assume_role_policy = jsonencode({
    "Version": "2012-10-17",
    "Statement": [
      {
        "Action": "sts:AssumeRole",
        "Principal": {
          "Service": "ecs-tasks.amazonaws.com"
        },
        "Effect": "Allow",
        "Sid": ""
      }
    ]
  })

  inline_policy {
    name = "${var.prj_prefix}-api-policy"
    policy = jsonencode({
      "Version": "2012-10-17",
      "Statement": [
        {
          "Effect": "Allow",
          "Action": [
            "ses:SendTemplatedEmail",
            "ses:SendEmail"
          ],
          "Resource": "*"
        }
      ]
    })
  }
}

# Role that is used to create the ECS task (i.e. requires access to ECS)
resource "aws_iam_role" "task-execution-role" {
  name = "${var.prj_prefix}-ecsTaskExecutionRole"

  assume_role_policy = jsonencode({
    "Version": "2012-10-17",
    "Statement": [
      {
        "Action": "sts:AssumeRole",
        "Principal": {
          "Service": "ecs-tasks.amazonaws.com"
        },
        "Effect": "Allow",
        "Sid": ""
      }
    ]
  })
}

resource "aws_iam_role_policy_attachment" "ecsTaskExecutionRole-ecsTaskExecution" {
  role = aws_iam_role.task-execution-role.name
  policy_arn = "arn:aws:iam::aws:policy/service-role/AmazonECSTaskExecutionRolePolicy"
}

resource "aws_iam_role_policy_attachment" "ecsTaskExecutionRole-cloudwatchlogs" {
  role = aws_iam_role.task-execution-role.name
  policy_arn = "arn:aws:iam::aws:policy/CloudWatchLogsFullAccess"
}
