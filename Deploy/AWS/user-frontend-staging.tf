#
# S3 bucket that holds the contents for the staging user frontend environment.
#

resource "aws_s3_bucket" "user-frontend-staging" {
  bucket = "${var.prj_prefix}-user-frontend-staging"
}

resource "aws_s3_bucket_policy" "user-frontend-staging" {
  bucket = aws_s3_bucket.user-frontend-staging.bucket
  policy = templatefile("templates/s3-public-policy.json", { bucket = "${var.prj_prefix}-user-frontend-staging" })
}

resource "aws_s3_bucket_acl" "user-frontend-staging" {
  bucket = aws_s3_bucket.user-frontend-staging.bucket
  acl = "public-read"
}

resource "aws_s3_bucket_website_configuration" "user-frontend-staging" {
  bucket = aws_s3_bucket.user-frontend-staging.bucket

  index_document {
    suffix = "index.html"
  }
  error_document {
    key = "404.html"
  }
}

# Distributes the files with a TLS cert
resource "aws_cloudfront_distribution" "user-frontend-staging" {
  origin {
    domain_name = aws_s3_bucket_website_configuration.user-frontend-staging.website_endpoint
    origin_id = "S3-user-frontend-staging"
    custom_origin_config {
      http_port = 80
      https_port = 443
      origin_protocol_policy = "http-only"
      origin_ssl_protocols = ["TLSv1", "TLSv1.1", "TLSv1.2"]
    }
  }

  enabled = true
  is_ipv6_enabled = true

  aliases = ["staging.patenmatch.de"]

  # The smallest price class is sufficient, because our viewers are Europe only
  price_class = "PriceClass_100"

  default_cache_behavior {
    allowed_methods = ["GET", "HEAD"]
    cached_methods = ["GET", "HEAD"]
    target_origin_id = "S3-user-frontend-staging"

    forwarded_values {
      query_string = true

      cookies {
        forward = "none"
      }

      headers = ["Origin"]
    }

    viewer_protocol_policy = "redirect-to-https"
    min_ttl = 0
    default_ttl = 86400
    max_ttl = 31536000
  }

  restrictions {
    geo_restriction {
      restriction_type = "none"
    }
  }

  viewer_certificate {
    acm_certificate_arn = var.cert-arn_cloud_distribution
    ssl_support_method = "sni-only"
    minimum_protocol_version = "TLSv1.1_2016"
  }
}
