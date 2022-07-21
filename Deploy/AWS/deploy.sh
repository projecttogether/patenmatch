#!/bin/bash

echo -n "Enter Postgres RDS password: "
read -r password

echo -n "Enter JWT secret: "
read -r jwt_secret

export TF_VAR_postgres_password=$password
export TF_VAR_jwt_secret=$jwt_secret

terraform apply
