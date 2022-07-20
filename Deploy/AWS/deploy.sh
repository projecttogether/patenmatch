#!/bin/bash

echo -n "Enter DocumentDB password: "
read -r password

echo -n "Enter JWT secret: "
read -r jwt_secret

export TF_VAR_documentdb_password=$password
export TF_VAR_jwt_secret=$jwt_secret

terraform apply
