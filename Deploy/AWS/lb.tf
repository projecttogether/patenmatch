resource "aws_lb" "main" {
  name = "${var.prj_prefix}-lb"
  internal = false
  security_groups = [aws_security_group.lb.id]
  subnets = [ "subnet-0f5daf65", "subnet-4b0e2636", "subnet-44556a09" ]
}

resource "aws_lb_target_group" "main" {
  name = "${var.prj_prefix}"
  port = 80
  protocol = "HTTP"
  target_type = "ip"
  vpc_id = "${var.vpc}"

  health_check {
    path = "/healthz"
  }
}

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
  certificate_arn = var.api-cert-arn

  default_action {
    type = "forward"
    target_group_arn = aws_lb_target_group.main.id
  }
}
