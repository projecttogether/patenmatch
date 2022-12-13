resource "aws_route53_zone" "main" {
  name = var.domain
}

resource "aws_route53_record" "prod-user-frontend" {
  zone_id = aws_route53_zone.main.zone_id
  name    = "${var.domain}"
  type    = "A"

  alias {
    name = aws_cloudfront_distribution.user-frontend-prod.domain_name
    zone_id = aws_cloudfront_distribution.user-frontend-prod.hosted_zone_id
    evaluate_target_health = false # cannot be enabled for Cloudfront
  }
}

resource "aws_route53_record" "staging-user-frontend" {
  zone_id = aws_route53_zone.main.zone_id
  name    = "staging.${var.domain}"
  type    = "A"

  alias {
    name = aws_cloudfront_distribution.user-frontend-staging.domain_name
    zone_id = aws_cloudfront_distribution.user-frontend-staging.hosted_zone_id
    evaluate_target_health = false # cannot be enabled for Cloudfront
  }
}

resource "aws_route53_record" "prod-api" {
  zone_id = aws_route53_zone.main.zone_id
  name    = "api.${var.domain}"
  type    = "A"

  alias {
    name = aws_lb.main.dns_name
    zone_id = aws_lb.main.zone_id
    evaluate_target_health = true
  }
}

resource "aws_route53_record" "staging-api" {
  zone_id = aws_route53_zone.main.zone_id
  name    = "api.staging.${var.domain}"
  type    = "A"

  alias {
    name = aws_lb.main.dns_name
    zone_id = aws_lb.main.zone_id
    evaluate_target_health = true
  }
}

resource "aws_route53_record" "prod-admin-frontend" {
  zone_id = aws_route53_zone.main.zone_id
  name    = "manage.${var.domain}"
  type    = "A"

  alias {
    name = aws_lb.main.dns_name
    zone_id = aws_lb.main.zone_id
    evaluate_target_health = true
  }
}

resource "aws_route53_record" "staging-admin-frontend" {
  zone_id = aws_route53_zone.main.zone_id
  name    = "manage.staging.${var.domain}"
  type    = "A"

  alias {
    name = aws_lb.main.dns_name
    zone_id = aws_lb.main.zone_id
    evaluate_target_health = true
  }
}

resource "aws_route53_record" "grafana" {
  zone_id = aws_route53_zone.main.zone_id
  name    = "grafana.${var.domain}"
  type    = "CNAME"
  ttl = 3600
  records = [var.grafana-cname]
}
