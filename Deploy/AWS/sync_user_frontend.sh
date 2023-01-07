#!/bin/bash

env=$1

# The CloudFront distrubition IDs can be extracted from the AWS web console.
# Alternatively, they're also available via Terraform (since the resources are created via Terraform)

case $env in
  staging)
    aws s3 sync ../../UserFrontend/out s3://buddyapp-user-frontend-staging
    aws cloudfront create-invalidation --distribution-id E2995S9UX1X2RU --paths "/*"
    ;;
  prod)
    aws s3 sync ../../UserFrontend/out s3://buddyapp-user-frontend-prod
    aws cloudfront create-invalidation --distribution-id E2CFHNIGNDIZBA --paths "/*"
    ;;
  *)
    echo "Missing environment. Available environments: staging, prod."
    echo "Syntax: ./sync_user_frontend.sh <env>"
esac
