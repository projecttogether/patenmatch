resource "aws_lb" "main" {
  name = "${var.prj_prefix}-lb"
  internal = false
  security_groups = [aws_security_group.lb.id]
  subnets = [ "subnet-0f5daf65", "subnet-4b0e2636", "subnet-44556a09" ]
}

# Redirect all HTTP requests to HTTPS
resource "aws_lb_listener" "http" {
  load_balancer_arn = aws_lb.main.id
  port = 80
  protocol = "HTTP"

  default_action {
    type = "redirect"

    redirect {
      port = "443"
      protocol = "HTTPS"
      status_code = "HTTP_301"
    }
  }
}

resource "aws_lb_listener" "https" {
  load_balancer_arn = aws_lb.main.id
  port = 443
  protocol = "HTTPS"
  certificate_arn = var.cert-arn

  default_action {
    type = "fixed-response"

    fixed_response {
      content_type = "text/plain"
      message_body = "Not Found"
      status_code = "404"
    }
  }
}

# Staging API
resource "aws_lb_target_group" "staging-api" {
  name = "${var.prj_prefix}-staging-api"
  port = 80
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
      values = ["api.patenmatch.de", "api.staging.patenmatch.de"]
    }
  }
}

# Staging Frontend
resource "aws_lb_target_group" "staging-frontend" {
  name = "${var.prj_prefix}-staging-frontend"
  port = 81
  protocol = "HTTP"
  target_type = "ip"
  vpc_id = "${var.vpc}"
}

resource "aws_lb_listener_rule" "staging-frontend" {
  listener_arn = aws_lb_listener.https.arn

  action {
    type = "forward"
    target_group_arn = aws_lb_target_group.staging-frontend.id
  }

  condition {
    host_header {
      values = ["manage.patenmatch.de", "manage.staging.patenmatch.de"]
    }
  }
}
