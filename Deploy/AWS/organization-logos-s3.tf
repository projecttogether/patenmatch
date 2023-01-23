resource "aws_s3_bucket" "organization-logos" {
  bucket = "${var.prj_prefix}-organization-logos"
}

resource "aws_s3_bucket_policy" "organization-logos" {
  bucket = aws_s3_bucket.organization-logos.bucket
  policy = templatefile("templates/s3-public-policy.json", { bucket = aws_s3_bucket.organization-logos.bucket })
}

resource "aws_s3_bucket_acl" "organization-logos" {
  bucket = aws_s3_bucket.organization-logos.bucket
  acl = "public-read"
}

resource "aws_s3_bucket_website_configuration" "organization-logos" {
  bucket = aws_s3_bucket.organization-logos.bucket

  index_document {
    suffix = "index.html"
  }
  error_document {
    key = "404.html"
  }
}
