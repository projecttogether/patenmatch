# Staging API
resource "aws_lb_target_group" "staging-api" {
  name = "${var.prj_prefix}-staging-api"
  port = 82
  protocol = "HTTP"
  target_type = "ip"
  vpc_id = "${var.vpc}"

  health_check {
    path = "/healthz"
  }
}

resource "aws_lb_listener_rule" "staging-api" {
  listener_arn = aws_lb_listener.https.arn

  action {
    type = "forward"
    target_group_arn = aws_lb_target_group.staging-api.id
  }

  condition {
    host_header {
      values = ["api.staging.patenmatch.de"]
    }
  }
}

# Staging Frontend
resource "aws_lb_target_group" "staging-admin-frontend" {
  name = "${var.prj_prefix}-staging-admin-frontend"
  port = 83
  protocol = "HTTP"
  target_type = "ip"
  vpc_id = "${var.vpc}"
}

resource "aws_lb_listener_rule" "staging-admin-frontend" {
  listener_arn = aws_lb_listener.https.arn

  action {
    type = "forward"
    target_group_arn = aws_lb_target_group.staging-admin-frontend.id
  }

  condition {
    host_header {
      values = ["manage.staging.patenmatch.de"]
    }
  }
}
