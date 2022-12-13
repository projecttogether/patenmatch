# Verteilungssicht
Die Anwendung läuft in der AWS Cloud und wird, soweit möglich, als *Infrastructure as Code* mittles [Terraform](https://www.terraform.io/) beschrieben.

![Cloud Deployment Diagram](./Diagrams/cloud_deployment.drawio.svg)

## Terraform
Der Großteil der Cloud-Infrastruktur ist mit Terraform abgebildet, dessen Konfiguration im Unterordner `Docs/AWS` zu finden ist.

## Externe Dienste
Die im folgenden aufgelisteten Dienste werden nicht über Terraform provisioniert, da sie mit anderen Diensten geteilt werden und die Kosten so besser verwaltet werden können.

* **AWS RDS:** Bessere Kostenkontrolle und ggf. geteilt zwischen mehreren Projekten
* **VPC und Subnets:** Geteilt mit anderen Diensten (z.B. Grafana)
* **Cert Manager:** Stellt TLS Certs bereit (in *eu-central-1* UND *us-east-1*). Weiterhin müssen die Validierungsrecords einmalig bei der Einrichtung in Route S3 angelegt werden. Dies geht über die AWS Weboberfläche im Cert Manager.
* **Grafana:** Betrieben über eine EC2-Instanz. Zurzeit hauptächlich zu Test-/Evaluierungszwecken.

## Environments
Für die Anwendung (Komponenten: API und Admin-Frontend) existieren mehrere Deployment Umgebungen.

**Production**   
Dies ist die Produktions-Umgebung (erreichbar unter [api.patenmatch.de](https://api.patenmatch.de) und [manage.patenmatch.de](https://manage.patenmatch.de)).
Da die Umgebung von allen Integrations-Frontends verwendet wird, ist hier auf Stabilität zu achten und soweit wie möglich nicht für Tests benutzt werden.   
In der Produktions-Umgebung läuft die jeweils aktuelle stabile Version (i.d.R. höchste SemVer ohne Suffix).

**Staging**   
Die Staging-Umgebung (erreichbar unter [api.staging.patenmatch.de](https://api.staging.patenmatch.de) und [manage.staging.patenmatch.de](https://manage.staging.patenmatch.de)). Diese Umgebung steht explizit für Tests zur Verfügung und läuft über eine separate Datenbank.   
In der Staging-Umgebung laufen auch neurere Zwischenreleases, die noch nicht als stabil betrachtet werden können (gekennzeichnet durch ein Suffix, das die Maturität abbildet).

## QA-Prozess via AWS Lambda Function
Die Implementierung des QA-Prozesses ist Teil des API-Backends. Die Ausführung wird jedoch über den API-Endpunkt `/v1/qa/launch_process` getriggert.
Dies kann zum einen manuell über das Admin-Frontend geschehen oder automatisiert über eine externe AWS Lambda Function.

![Cloud QA Process Deployment Diagram](./Diagrams/cloud_deployment_qa_process.drawio.svg)

Eine AWS (CloudWatch) EventBridge Regel (zurzeit 1 pro Tag ausgeführt, ggf. in Zukunft öfter zur Lastreduzierung) löst eine AWS Lambda Function aus. Diese Lambda Function
ist ein für Node.js entwickeltes (minimales) Tool), das unter `/Tools/qa-process-launcher` zu finden ist.
