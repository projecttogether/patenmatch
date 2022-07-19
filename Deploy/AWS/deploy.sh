#!/bin/bash

echo "Enter DocumentDB password: "
read -r password

export TF_VAR_documentdb_password=$password
terraform apply
