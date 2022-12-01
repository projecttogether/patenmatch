# S3 bucket for website.
resource "aws_s3_bucket" "user-frontend-staging" {
  bucket = "${var.prj_prefix}-user-frontend-staging"
  acl = "public-read"
  policy = templatefile("templates/s3-public-policy.json", { bucket = "${var.prj_prefix}-user-frontend-staging" })

  cors_rule {
    allowed_headers = ["Authorization", "Content-Length"]
    allowed_methods = ["GET", "POST"]
    allowed_origins = ["https://staging.patenmatch.de"]
    max_age_seconds = 3000
  }

  website {
    index_document = "index.html"
    error_document = "404.html"
  }
}
