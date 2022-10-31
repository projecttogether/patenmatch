# ProjectTogether Patenmatch
Match not only Ukranian refugees with regional tandem programs -- [patenmatch.de](https://patenmatch.de) / [patenmatch.org](https://patenmatch.org).

## Directories / Components
- [AdminFrontend](./Frontend/): Admin frontend
    - prod deployment: https://manage.patenmatch.de
    - staging deployment: https://manage.staging.patenmatch.de
- [Api](./Api/): Backend API implementation (that exposes the public API)
    - prod deployment: https://api.patenmatch.de
    - staging deployment: https://api.staging.patenmatch.de
- [ApiIntegrationTests](./ApiIntegrationTests/): Integration tests that test the REST API
- [Deploy](./Deploy/): Deploy configurations (e.g. for AWS)
- [Docs](./Docs/): Detailed documentation

## Domain Workflow Overview
The following activity diagram illustrates what domain problem the application tries to solve:
![Domain Workflow Activity Diagram](./Docs/src/Diagrams/workflow.svg)

Further information can be found in the [architecture documentation](./Docs/src/SUMMARY.md).

## Docs
For the full architecture documentation, [see here](./Docs/src/SUMMARY.md).

This is a documentation that is based on [mdBook](https://rust-lang.github.io/mdBook/).

To build it, run:
```
cargo install mdbook
mdbook serve --open
```
This requires the Rust toolchain to be installed. Alternatively, mdbook can be [installed via binaries](https://rust-lang.github.io/mdBook/guide/installation.html).

## Development
### Launch dependencies
There is a `docker-compose.yaml` in the top-level directory that launches the external dependencies required to develop the application. This is essentially the database server (PostgreSQL) with default credentials.

**Initial setup**
```shell
docker-compose up -d
```

**On each start**
```shell
docker-compose start
```

### Launch components
Check the README in the corresponding folders:
- [AdminFrontend](./AdminFrontend/)
- [Api](./Api/)
- [ApiIntegrationTests](./ApiIntegrationTests/)

## Production Deployment
### AWS Terraform
The Terraform configuration for the AWS cloud can be found at `Docs/AWS`. After setting up Terraform for the AWS account, you can
apply changes to the infrastructure as usual via:

```shell
terraform apply
```
The Terraform state is stored in a AWS S3 bucket. When the command is executed, it asks for a couple of secrets. These are stored in a password manager vault.

In addition, some external services are required to successfully launch the application:
* AWS RDS (credentials are requested when executing `terraform apply`)
* AWS VPC (configured via `variables.tf`)
* TLS Cert via AWS cert manager (ARN configurable in `variables.tf`)

![Cloud Deployment Diagram](./Docs/src/Diagrams/cloud_deployment.drawio.svg)

### Docker-compose
Alternatively, you can launch a semi-production deployment via _docker-compose_. This might be a good starting point for porting the app to a different cloud platform, Kubernetes, ....

If this is used for production, it is strongly recommended though to:
* Change the database credentials in `docker-compose.yaml`
* Set `ASPNETCORE_ENVIRONMENT` to `Production` in `docker-compose.yaml`

```shell
docker-compose --profile with-full build
docker-compose --profile with-full up -d
```
