#!/bin/bash

java -jar plantuml.jar -tsvg domain_scope.puml
java -jar plantuml.jar -tsvg matching_process.puml
java -jar plantuml.jar -tsvg workflow.puml
