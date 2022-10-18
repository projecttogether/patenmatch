# Production API
resource "aws_lb_target_group" "prod-api" {
  name = "${var.prj_prefix}-prod-api"
  port = 80
  protocol = "HTTP"
  target_type = "ip"
  vpc_id = "${var.vpc}"

  health_check {
    path = "/healthz"
  }
}

resource "aws_lb_listener_rule" "prod-api" {
  listener_arn = aws_lb_listener.https.arn

  action {
    type = "forward"
    target_group_arn = aws_lb_target_group.prod-api.id
  }

  condition {
    host_header {
      values = ["api.patenmatch.de"]
    }
  }
}

# Production Admin Frontend
resource "aws_lb_target_group" "prod-admin-frontend" {
  name = "${var.prj_prefix}-prod-admin-frontend"
  port = 81
  protocol = "HTTP"
  target_type = "ip"
  vpc_id = "${var.vpc}"
}

resource "aws_lb_listener_rule" "prod-admin-frontend" {
  listener_arn = aws_lb_listener.https.arn

  action {
    type = "forward"
    target_group_arn = aws_lb_target_group.prod-admin-frontend.id
  }

  condition {
    host_header {
      values = ["manage.patenmatch.de"]
    }
  }
}
