#!/bin/bash

if [ -f integration_guide.zip ]; then
    rm integration_guide.zip
fi

zip -r -j integration_guide.zip \
    IntegrationExample \
    public-api-spec.yaml \
    src/Integration_Guide.md
