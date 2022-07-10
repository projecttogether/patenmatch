# projecttogether-buddy-matching
Match Ukranian refugees with regional buddy programs

## Directories
- [Api](./Api/): Backend API implementation (that exposes the public API)
- [ApiIntegrationTests](./ApiIntegrationTests/): Integration tests that test the REST API
- [Deploy](./Deploy/): Deploy configurations (e.g. for AWS)
- [Docs](./Docs/): Detailed documentation
- [Frontend](./Frontend/): Admin frontend

## Domain Workflow Overview
The following activity diagram illustrates what domain problem the application tries to solve:
![Domain Workflow Activity Diagram](./Docs/Diagrams/workflow.svg)

Further information can be found in the [architecture documentation](./Docs/Architecture.md).

## Architecture Overview
For the full architecture documentation, [see here](./Docs/Architecture.md).

*TODO*

## Development
### Launch dependencies
There is a `docker-compose.yaml` in the top-level directory that launches the external dependencies (especially the database server).

**Initial setup:**
```
docker-compose up -d
```

**On each start:**
```
docker-compose start
```

### Launch components
Check the README in the corresponding folders:
- [Api](./Api/)
- [ApiIntegrationTests](./ApiIntegrationTests/)
- [Frontend](./Frontend/)

## Test Strategy
Since the admin frontend is not exposed to users and also only uses the REST API, there are no automated tests for the frontend.

For the API backend there are a bunch of tests targetting several layers (following the test pyramide):
- Mosts tests are unit tests that test domain services and infrastructure
- A couple of integration tests that test
    - REST API endpoints
    - Entire use-cases (e.g. the match workflow)
- Few manual tests

### Dependencies of Integration Tests
Integration tests use the official AWS DynamoDB local emulator that is accurate enough to behave just like the production AWS.

The email service (AWS SES) does not provide such an emulator. Therefore, the email service is mocked out for the integration tests. Instead, there is a stub implementation that stores and exposes the last sent email.

### Manual Tests
The scope of the manual tests is to replace full system tests for now. Automated email testing services and a fully automated AWS test deployment currently is not worth the effort and the costs.   
Therefore, we leave this part to manual tests within the staging deployment.
As the service scales up, it might be worth re-considering this decision though.
