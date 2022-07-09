resource "aws_security_group" "task" {
  name = "${var.prj_prefix}-task"
  description = "Allow connections from internal resources while allowing to connect to all external resources"
}

resource "aws_security_group_rule" "egress_rule" {
  description = "Allows task to establish connections to all resources"
  cidr_blocks = ["0.0.0.0/0"]
  type = "egress"
  from_port = "0"
  to_port = "0"
  protocol = "-1"
  security_group_id = aws_security_group.task.id
}


resource "aws_security_group" "lb" {
  name = "${var.prj_prefix}-lb"
  description = "Allow connections from external while limiting connections to internal resources"
}

resource "aws_security_group_rule" "lb_ingress_rule" {
  description = "Allow HTTP connections to the load balancer"
  type  = "ingress"
  from_port  = 80
  to_port = 80
  protocol = "tcp"
  source_security_group_id = aws_security_group.lb.id
  security_group_id = aws_security_group.task.id
}

resource "aws_security_group_rule" "lb_egress_rule" {
  description = "Allow HTTP connections from lb to container"
  type = "egress"
  from_port = 80
  to_port = 80
  protocol = "tcp"
  source_security_group_id = aws_security_group.task.id
  security_group_id = aws_security_group.lb.id
}

resource "aws_security_group_rule" "ingress_lb_http" {
  type              = "ingress"
  description       = "Allow HTTP connections to loadbalancer from everywhere"
  from_port         = 80
  to_port           = 80
  protocol          = "tcp"
  cidr_blocks       = ["0.0.0.0/0"]
  security_group_id = aws_security_group.lb.id
}

resource "aws_security_group_rule" "ingress_lb_https" {
  type              = "ingress"
  description       = "Allow HTTP connections to loadbalancer from everywhere"
  from_port         = 443
  to_port           = 443
  protocol          = "tcp"
  cidr_blocks       = ["0.0.0.0/0"]
  security_group_id = aws_security_group.lb.id
}
