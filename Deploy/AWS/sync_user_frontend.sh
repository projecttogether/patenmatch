#!/bin/bash

env=$1

case $env in
  staging)
    aws s3 sync ../../UserFrontend/out s3://buddyapp-user-frontend-staging
    ;;
  prod)
    aws s3 sync ../../UserFrontend/out s3://buddyapp-user-frontend-prod
    ;;
  *)
    echo "Missing environment. Available environments: staging, prod."
    echo "Syntax: ./sync_user_frontend.sh <env>"
esac
