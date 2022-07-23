resource "aws_wafv2_web_acl" "web_acl" {
  name = "${var.prj_prefix}-lb-protect"
  description = "Web ACL to rate-limit the requests to the loadbalancer by IP"
  scope = "REGIONAL"

  default_action {
    allow {}
  }

  rule {
    name = "ip-rate-limit-rule"
    priority = 1

    action {
      block {}
    }

    statement {
      rate_based_statement {
        limit = 100 # Limit to 100 per 5 minutes
        aggregate_key_type = "IP"
      }
    }

    # Disable sending metrics
    visibility_config {
      cloudwatch_metrics_enabled = false
      metric_name                = "ip-rate-limit-rule-metric"
      sampled_requests_enabled   = false
    }
  }

  # Disable sending metrics
  visibility_config {
    cloudwatch_metrics_enabled = false
    metric_name                = "ip-rate-limit-metric"
    sampled_requests_enabled   = false
  }
}

resource "aws_wafv2_web_acl_association" "web_acl_accociation" {
  resource_arn = aws_lb.main.arn
  web_acl_arn = aws_wafv2_web_acl.web_acl.arn
}
