#!/bin/bash

java -jar plantuml.jar -tsvg use_cases.puml
java -jar plantuml.jar -tsvg domain_scope.puml
java -jar plantuml.jar -tsvg technical_scope.puml
java -jar plantuml.jar -tsvg level1.puml
java -jar plantuml.jar -tsvg level2_domain_services.puml
java -jar plantuml.jar -tsvg level2_application_services.puml

java -jar plantuml.jar -tsvg matching_process.puml
java -jar plantuml.jar -tsvg workflow.puml
java -jar plantuml.jar -tsvg qa_process.puml
java -jar plantuml.jar -tsvg qa_state_machine.puml
