# Bausteinsicht
## Level 1
Das unten liegende Diagramm stellt die interne Struktur des API Backends dar. Es folgt dabei dem Architekturmuster [Onion Architektur](https://www.innoq.com/de/blog/ddd-mit-onion-architecture-umsetzen/). Das bedeutet, es gibt ein technologiefreies Domänenmodell im inneren Ring und die Infrastruktur befindet sich im äußeren Ring. Abhängigkeiten sind nur nach Innen zulässig.

Dies sorgt dafür, dass die Infrastruktur (e.g. Cloud-Plattform, Auswahl der Datenbankdienste) leicht austauschbar ist und sorgt gleichzeitig für eine gute Erweiterbarkeit und Testbarkeit (Qualitätsziel *Wartbarkeit*).

![Level 1](./Diagrams/level1.svg)

## Level 2
### Domain Model
Das Domänenmodell ist hinreichend einfach, daher sei hier auf den Code verwiesen. Im Wesentlichen enthält es:

* reine Datenmodelle der Entitäten
* Geschäftslogik für Berechnung der Match-Scores

### Domain Services
![Level 2 Domain Services](./Diagrams/level2_domain_services.svg)

Die Domänenservices ergänzen das Domänenmodell und bilden die Services und Invarianten der Domäne ab. Dies sind im Wesentlichen Services, die auf den Datensätzen der Domäne arbeiten.
* **Match Stats Service:** Speichert Statistiken über durchgeführte Matchces
* **Match Service:** Führt Matching durch (berechnet mithilfe des Domänenmodells die Scores und wählt dann die passende Organisation aus)
* **Organization Service:** Bildet die Operationen rund um Organisationen ab (CRUD-Operationen + Anreicherung mit weiteren Daten aus Auflösen der eingegebenen Adressen in Geo-Koordinaten)

### Application Services
![Level 2 Application Services](./Diagrams/level2_application_services.svg)

Gemäß des Onion Architekturmusters bilden die Application Services die Use-Cases und Services, die nicht in der Kerndomäne liegen, ab.

Dazu gehören:
* **Match Process Service:** Führt "Match-Workflow" durch (siehe dazu _Laufzeitsicht_). Dies schließt unter anderem auch das Verschicken der E-Mails und Auflösen von Postadressen mit ein.
* **Token Service:** Generiert und verarbeitet Tokens für Bestätigungslinks, die generischen Payload tragen können (als JWT)
* **QA Process Service:** Realisiert den QA Prozess Use-Case

### Infrastruktur
In der Infrastrukturschale befinden sich u.a.:
* ASP.NET 6 Web API zur Implementierung der REST-API
* AWS SES (Simple Email Service) zum Versand von E-Mails
* AWS RDS PostgreSQL als Datenbank mit Npgsql als Entity Framework Core Adapter
* [Fluid](https://github.com/sebastienros/fluid) für E-Mail/Web Templating
* Geo PLZ DB für PLZ zu Geo-Koordinaten Auflösung
* Unittests und Integrationstests mit xUnit