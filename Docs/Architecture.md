# Softwarearchitektur Dokumentation
Dieses Dokument beschreibt die Softwarearchitektur der Anwendung *Patenmatch* und erläutert die damit verbundenen Designentscheidungen. Die Dokumentation orientiert sich am [arc42](https://www.arc42.de/overview/) Architekturtemplate und folgt i.A. DDD-Entwurfsmustern.

## 1 Einführung und Ziele
### 1.1 Aufgabenstellung
Ziel des Projektes ist es, eine öffentliche Webschnittstelle zur Verfügung zu stellen, die von Drittanbietern genutzt werden kann, um ein Matching zwischen ukrainischen Geflüchteten und Organisationen, die Patenschaften vermitteln durchzuführen.

Ziel dieses Matchings ist es, eine bestmögliche Übereinstimmung auf Basis festgelegter Kriterien zu finden und damit Aufwände bei Patenschaftsorganisationen zu reduzieren.

Zur Verwaltung der Stammdaten soll außerdem ein Administrations-Frontend entwickelt werden, das über einen Zugriffsschutz nur intern zugänglich ist.

Das folgende Anwendungsfalldiagramm gibt einen Überblick über die von der Anwendung realisierten Anwendungsfälle:

![Use Cases Diagram](./Diagrams/use_cases.svg)

### 1.2 Qualitätsziele
#### Wartbarkeit
Da davon auszugehen ist, dass die Software in der Zukunft erweitert und angepasst wird (z.B. durch sich ändernde Anforderungen), ist Wartbarkeit ein wichtiges Qualitätsziel.

Neue Anforderungen können dabei auch von externen Stakeholdern gestellt werden, sodass Änderungen nur eingeschränkt vorhergesehen werden können.

Außerdem ist damit zu rechnen, dass die Software von verschiedenen Personen weiterentwickelt wird.

#### Zuverlässigkeit
Da die Software von anderen Anwendungen integriert wird, führt eine geringe Zuverlässigkeit der Software automatisch zu einem schlechten Image der integrierenden Software, was unbedingt vermieden werden sollte.

Dies schließt auch eine gute Skalierbarkeit bei Kosteneffizienz ein, sodass die Anwendung auch hohes Lastaufkommen noch zuverlässig arbeitet.

#### Funktionale Eignung
Die Software soll genau den Anforderungen entsprechen, die erwartet werden. Durch eine hohe Änderbarkeit ist Generalisierung nur sinnvoll, wenn notwendig.

### 1.3 Stakeholder
* ProjectTogether
    * Produktmanager pflegen Stammdaten
    * Administratoren sorgen für den Betrieb der Software
* ukrainische Geflüchtete: Nutzer:innen des Gesamtsystems und Zielgruppe
* Integratoren der Schnittstelle
    * ProjectTogether: min. Testintegration, ggf. Betrieb eines eigenen Frontends
    * Bundesinnenministerium (BMI)/Capgemini: mögliche Integration in offizielle App
    * Handbook Germany
    * ...

## 2 Randbedingungen
### 2.1 Technische Randbedingungen
#### Nutzung von AWS
Da keine eigene Infrastruktur vorhanden ist und AWS (Amazon Web Services) für gemeinnützige Organisationen Unterstützungsprogramme in Form von freien Guthabenkontingenten bietet, soll AWS als Cloud-Plattform zum Betrieb der Anwendung genutzt werden.

Die Nutzung soll sich dennoch in einem kosteneffizienten Rahmen bewegen.

### 2.2 Organisatorische Randbedingungen
#### Keine Normen
Es gibt *keine* Normenanforderungen, die die Software erfüllen muss.

#### Managed Hosting
Das Hosting der Anwendung soll weitgehend durch die Cloud-Plattform gemanaged werden, sodass die Anwendung ohne manuelle Eingriffe sehr zuverlässig läuft und nicht manuell gewartet werden muss (z.B. das Installieren von Betriebssystemupdates).   
Dies hängt auch damit zusammen, dass die Organisation zurzeit noch nicht das dafür notwendige Personal zur Verfügung hat.

Dies führt z.T. zu höheren Kosten, ist aber nach Abwägung im Einzelfall zu bevorzugen.

#### Datenschutz
Die Software muss DSGVO-konform benutzt werden können. Da es sich nur um eine API handelt, sind Teile (insbesondere die Datenschutzerklärung) ausgelagert. Grundsätzlich gilt aber das Prinzip der Datenminimierung.

## 3 Kontextabgrenzung
### 3.1 Fachlicher Kontext
![Fachlicher Kontext](./Diagrams/domain_scope.svg)

Zum fachlichen Kontext der Anwendung gehört zum einen eine *Backend API* (im Diagramm beschriftet als "Patenmatch API"). Zum anderen gehört dazu ein *Admin Frontend*, über das die Stammdaten (insbesondere die Organisationen) verwaltet werden können.
Darüber hinaus wird ein *Test Frontend* entwickelt, über das die Anwendung in Form von User Tests evaluiert werden kann.

Explizit nicht im fachlichen Kontext der Anwendung liegt die Integration. Diese ist Aufgabe anderer Stakeholder (z.B. für die Integration in die App des BMI).

### 3.2 Technischer Kontext
![Technischer Kontext](./Diagrams/technical_scope.svg)

Im Zentrum steht die *Patenmatch API*, die über ein REST/HTTP Protokoll von verschiedenen Clients angesteuert wird (siehe dazu auch *Fachlicher Kontext*).

## 4 Lösungsstrategie
| Ziel/Anforderung | Architekturansatz | Details |
|-------------------------|--------------------|-----------------|
| Wartbarkeit und Erweiterbarkeit | Umsetzung von Prinzipien des Domain Driven Designs (DDD) mit dem Onion Architekturmuster | siehe z.B. https://www.innoq.com/de/blog/ddd-mit-onion-architecture-umsetzen/ |
| Zuverlässigkeit | Design und Entwicklung als native Cloud-Anwendung | Design und Entwicklung für gute Skalierbarkeit |
| Zuverlässigkeit | Einsatz von Test Driven Development (TDD) | Design für Testbarkeit |
| Kosteneffizienz | Abwägung zwischen Cloud Provider Vendor Lock-In und Kosten im Einzelfall | |

Details zu den gewählten Lösungsstrategien mit Verweisen auf die Qualitätsziele finden sich in den folgenden Kapiteln.

## 5 Bausteinsicht
### Level 1
Das unten liegende Diagramm stellt die interne Struktur des API Backends dar. Es folgt dabei dem Architekturmuster [Onion Architektur](https://www.innoq.com/de/blog/ddd-mit-onion-architecture-umsetzen/). Das bedeutet, es gibt ein technologiefreies Domänenmodell im inneren Ring und die Infrastruktur befindet sich im äußeren Ring. Abhängigkeiten sind nur nach Innen zulässig.

Dies sorgt dafür, dass die Infrastruktur (e.g. Cloud-Plattform, Auswahl der Datenbankdienste) leicht austauschbar ist und sorgt gleichzeitig für eine gute Erweiterbarkeit und Testbarkeit (Qualitätsziel *Wartbarkeit*).

![Level 1](./Diagrams/level1.svg)

### Level 2
#### Domain Model
Das Domänenmodell ist hinreichend einfach, daher sei hier auf den Code verwiesen. Im Wesentlichen enthält es:

* reine Datenmodelle der Entitäten
* Geschäftslogik für Berechnung der Match-Scores

#### Domain Services
![Level 2 Domain Services](./Diagrams/level2_domain_services.svg)

Die Domänenservices ergänzen das Domänenmodell und bilden die Services und Invarianten der Domäne ab. Dies sind im Wesentlichen Services, die auf den Datensätzen der Domäne arbeiten.
* **Match Stats Service:** Speichert Statistiken über durchgeführte Matchces
* **Match Service:** Führt Matching durch (berechnet mithilfe des Domänenmodells die Scores und wählt dann die passende Organisation aus)
* **Organization Service:** Bildet die Operationen rund um Organisationen ab (CRUD-Operationen + Anreicherung mit weiteren Daten aus Auflösen der eingegebenen Adressen in Geo-Koordinaten)

#### Application Services
![Level 2 Application Services](./Diagrams/level2_application_services.svg)

Gemäß des Onion Architekturmusters bilden die Application Services die Use-Cases und Services, die nicht in der Kerndomäne liegen, ab.

Dazu gehören:
* **Match Process Service:** Führt "Match-Workflow" durch (siehe dazu _Laufzeitsicht_). Dies schließt unter anderem auch das Verschicken der E-Mails und Auflösen von Postadressen mit ein.
* **Token Service:** Generiert und verarbeitet Tokens für Bestätigungslinks, die generischen Payload tragen können (als JWT)
* **QA Process Service:** Realisiert den QA Prozess Use-Case

#### Infrastruktur
In der Infrastrukturschale befinden sich u.a.:
* ASP.NET 6 Web API zur Implementierung der REST-API
* AWS SES (Simple Email Service) zum Versand von E-Mails
* AWS RDS PostgreSQL als Datenbank mit Npgsql als Entity Framework Core Adapter
* [Fluid](https://github.com/sebastienros/fluid) für E-Mail/Web Templating
* Geo PLZ DB für PLZ zu Geo-Koordinaten Auflösung
* Unittests und Integrationstests mit xUnit

Im Laufe der Entwicklung ist die Unterstützung für weitere Datenbanken (MongoDB, AWS DynamoDB) implementiert worden. Diese werden aber zurzeit nicht mehr genutzt und können entfernt werden, sobald sich die Wartung nicht mehr lohnt.

## 6 Laufzeitsicht
### 6.1 Matching-Prozess
Der Workflow schließt den ganzen Ablauf in der Anwendung aus Sicht eines Nutzers/einer Nutzerin ein.
![Workflow](./Diagrams/workflow.svg)

Weitere Information unter [Workflow.md](./Workflow.md).

#### 6.1.1 Auswahl der passenden Organisationen
Der Matching Prozess beschreibt die Auswahl der passenden Organisation und ist weiterführend in [Matching_Process.md](./Matching_Process.md) dokumentiert.

![Match Prozess](./Diagrams/matching_process.svg)

### 6.2 Qualitätssicherungs-Prozess (QA Prozess)
Der Qualitätssicherungs-Prozess dient zum einen dazu, einen Eindruck über die Nutzung und Zufriedenheit von Patenmatch zu gewinnen. Zum anderen soll er sicherstellen, dass die Leistungen der Organisationen stimmen. Insbesondere sollen Organisationen identifiziert werden, die nicht auf Anfragen reagieren oder temporär überlastet sind.

Aus Sicht der Nutzer:innen lässt sich der QA-Prozess mit folgendem Aktivitätsdiagramm beschreiben:
![QA Prozess](./Diagrams/qa_process.svg)

Der Zustand des QA-Prozesses (gehalten als Teil des `MatchStat`-Modells) kann als Zustandsautomat modelliert werden:
![QA State Machine](./Diagrams/qa_state_machine.svg)

Alle durchgeführten Matches starten zunächst im Zustand `Pending`. Nach Versand der E-Mails nach einer definierten Zeit erfolgt die Transition zu `EmailSent`. Auf diesem Wege wird sichergestellt, dass E-Mails nicht mehrfach versandt werden und das Aufrufen des Prozesses beliebig oft wiederholt werden kann.

Die versendeten E-Mails enthalten zwei Bestätigungslinks (für "wurde kontaktiert" und "wurde nicht kontaktiert"). Die Überprüfung der Echtheit (Authentifizierung) erfolgt dabei ähnlich wie bei den Match-Anfragen. Bei Klick auf einen der Links erfolgt die Transition zu `Contacted` oder `NonContacted`.

## 7 Verteilungssicht
Die Anwendung läuft in der AWS Cloud und wird, soweit möglich, als *Infrastructure as Code* mittles [Terraform](https://www.terraform.io/) beschrieben.

### 7.1 Terraform
Der Großteil der Cloud-Infrastruktur ist mit Terraform abgebildet, dessen Konfiguration im Unterordner `Docs/AWS` zu finden ist.

### 7.2 Externe Dienste
Die im folgenden aufgelisteten Dienste werden nicht über Terraform provisioniert, da sie mit anderen Diensten geteilt werden und die Kosten so besser verwaltet werden können.

* **AWS RDS:** Bessere Kostenkontrolle und ggf. geteilt zwischen mehreren Projekten
* **VPC und Subnets:** Geteilt mit anderen Diensten (z.B. Grafana)
* **TLS Cert:** Muss über _Cert Manager_ beantragt werden
* **Grafana:** Betrieben über eine EC2-Instanz. Zurzeit hauptächlich zu Test-/Evaluierungszwecken.

### 7.3 Environments
Für die Anwendung (Komponenten: API und Admin-Frontend) existieren mehrere Deployment Umgebungen.

**Production**   
Dies ist die Produktions-Umgebung (erreichbar unter [api.patenmatch.de](https://api.patenmatch.de) und [manage.patenmatch.de](https://manage.patenmatch.de)).
Da die Umgebung von allen Integrations-Frontends verwendet wird, ist hier auf Stabilität zu achten und soweit wie möglich nicht für Tests benutzt werden.   
In der Produktions-Umgebung läuft die jeweils aktuelle stabile Version (i.d.R. höchste SemVer ohne Suffix).

**Staging**   
Die Staging-Umgebung (erreichbar unter [api.staging.patenmatch.de](https://api.staging.patenmatch.de) und [manage.staging.patenmatch.de](https://manage.staging.patenmatch.de)). Diese Umgebung steht explizit für Tests zur Verfügung und läuft über eine separate Datenbank.   
In der Staging-Umgebung laufen auch neurere Zwischenreleases, die noch nicht als stabil betrachtet werden können (gekennzeichnet durch ein Suffix, das die Maturität abbildet).

## 8 Querschnittliche Konzepte
### 8.1 Versionierung nach SemVer
Für eine konsistente Versionierung wird insbesondere die Backend API nach [Semantic Versioning](https://semver.org) versioniert. Für andere im Zusammenhang stehende Systeme mag es ebenso sinnvoll sein, ist aber nicht explizit gefordert.

### 8.2 RESTful API
Alle Clients der Patenmatch API (Admin Frontend, Test Frontend, verschiedene Integrationen) greifen auf dieselbe REST-API via HTTP(S) zu. 
Die API besteht aus einem öffentlichen und einem nicht-öffentlichen Teil.

Für den öffentlichen Teil wird eine OpenAPI Schema gepflegt (unter `Docs/public-api-spec.yaml`).
Der nicht-öffentliche Teil ist durch einen API-Key geschützt, der auch bei der Anmeldung über das Admin-Frontend eingegeben werden muss.

### 8.3 Teststrategie/-plan (V&V)
Die im folgenden beschriebene Teststrategie bezieht sich nur auf die _Patenmatch API_. Das Admin-Frontend ist nur für interne Zwecke gedacht und nur ein weiterer Konsument der bereitgestellten REST-API.
Daher liegt der (automatisierte) Testfokus zunächst nur auf dem Backend.

Das Testkonzept der API folgt der aus der Literatur bekannten Testpyramide. Damit gibt es folgende Testebenen:
- Große Anzahl an Unit-Tests, die das Domänenmodell, die Domänen-Services und Infrastruktur testen.
- Einige Integrationstests zum Testen von
    - REST API Endpunkten
    - Ganze Use-cases (z.B. Durchführung eines vollständigen Match Workflows)
- Manuelle Tests
- Exploratives Testing

**Abhängigkeiten der Integrationstests**
Für den E-Mail Dienst (AWS SES) existiert kein lokal betreibbarer Emulator. Daher wird der E-Mail Dienst auch bei den Integrationstests durch eine Stub-Implementierung ersetzt. Diese Implementierung gibt Zugriff auf die zuletzt gesendete E-Mail und stellt diese über einen API-Endpunkt bereit. Dieser ist nur ``Development``-Environment verfügbar.

**Manuelles Testing statt vollständige Systemtests**
Auf vollständige automatisierte Systemtests wird zurzeit weitgehend verzichtet, da diese in Bezug auf ihr Kosten-Nutzen Verhältnis aktuell nicht rentabel sind.
Insbesondere durch E-Mail lastige Prozesse wäre dazu ein externer "E-Mail Test Dienst" notwendig, der mit Kosten verbunden wäre.

Da der Umfang noch überschaubar ist, werden daher manuelle Tests in der Staging Umgebung durchgeführt. Diese Entscheidung sollte jedoch überdacht werden, falls der Umfang der Anwendung signifikant steigt. An vielen Stellen grenzt der Umfang der _API Integrationstests_ jedoch an Systemtests.

**Test-Komponenten-Matrix**   
| Komponente                                     | Unit Tests | API Integrationstests | Manuelle Tests |
|------------------------------------------------|------------|-----------------------|----------------|
| BuddyBackendApi (Web API Infrastructure)       |            | X                     |                |
| BuddyBackendApi.ApplicationServices            | X          | X                     |                |
| BuddyBackendApi.DomainModel                    | X          | X                     |                |
| BuddyBackendApi.DomainServices                 | X          | X                     |                |
| BuddyBackendApi.Infrastructure.AWS             |            |                       | X              |
| BuddyBackendApi.Infrastructure.EmailTemplating |            | X                     | X              |
| BuddyBackendApi.Infrastructure.GeoPlzDB        | X          | X                     |                |
| BuddyBackendApi.Infrastructure.PostgresEFCore  |            | X                     |                |

### 8.4 Authentifizierung
Einige API-Endpunkte benötigen einen Zugriffsschutz (z.B. Ändern vorhandener Organisationen). Da Mehrbenutzerfähigkeit zurzeit kein Anwendungsfall ist, wird daher nur ein konfigurierbarer _API Key_ verwendet, der sowohl zur Authentifizierung von API-Anfragen verwendet wird als auch zum Login in das Admin-Frontend.

Dieser wird über den HTTP Header `API_KEY` allen zugriffsgeschützten API-Endpunkten übergeben. Implementierungsseitig ist dieser Schutz mit dem Klassen- und Methodenattribut `[ApiKey]` abgebildet.

## 9 Entwurfsentscheidungen
### 9.1 PostgreSQL als Datenbank
**Datum:** 2022-07-21

Als Datenbanksystem soll PostgreSQL genutzt werden. Diese Entscheidung ist begründet durch:
* Grafana als Statistiktool bietet in der Open-Source Version integrierte Unterstützung für PostgreSQL. Andere Datenbanksysteme (wie z.B. MongoDB) sind nur mit Enterprise-Lizenz unterstützt.
* *AWS RDS* ist auch für kleinere Datenbanken in Bezug auf die Kosten akzeptabel
* Datenbanken wie *AWS DynamoDB* sind nur bedingt für Datenaggregation geeignet

### 9.2 Geo Resolve DB
**Datum:** ?

Um die Distanz zwischen Organisation und Nutzer:in auf Basis der PLZ zu ermitteln, wird eine Mapping von PLZ zu Geo-Koordinaten (Latitide, Longitude) verwendet.   
Dieses wird aus einer CSV-Datei befüttert.

Es gibt von zahlreichen Anbietern (z.B. Google Maps) Geo Resolve APIs, die Postadressen in Geo-Koordinaten auflösen. Da diese jedoch verhältnismäßig teuer sind und die feine Granularität nicht notwendig ist, ist eine eigene einfachere Implementierung vorzuziehen.

### 9.3 Umstieg auf interne Template-Engine für E-Mails
**Datum: 2022-08-20**

Zuvor wurde die integrierte Template-Engine von AWS SES verwendet. Dies bringt jedoch einige Nachteile mit sich:
- Die Templates sind außerhalb des automatisierten (Integrations-)Test Scopes. Es gab schon mehrfach das Problem, dass die Templates einen Fehler hatten und es erst nach dem Deployment bemerkt wurde.
- Erhöhung des Vendor Lock-ins
- Unterscheidung zwischen Staging und Prod Ressourcen erhöht Komplexität
- Fehlende Features (z.B. HTML Escaping)

Daher ist nun die Entscheidung gefallen, stattdessen das Templating in die Anwendung zu integrieren und per AWS SES nur noch die vollständig zusammengestellte E-Mail zu verschicken.

## 10 Qualitätsanforderungen
TODO

## 11 Risiken und technische Schulden
### 11.1 Technische Risiken
| Risiko                                          | Beschreibung                                         |
|-------------------------------------------------|------------------------------------------------------|
| Hohe Aufwände durch Wechsel der Cloud-Plattform | Das Deployment läuft zwar über eine Terraform-Konfiguration. Diese gilt aber zunächst nur für AWS, sodass ein Wechsel zu einer anderen Plattform mit Aufwand verbunden ist.<br/>Dies hängt insbesondere damit zusammen, dass Vendor-spezifische Komponenten (zurzeit nur AWS SES) verwendet werden. |

### 11.2 Organisatorische oder fachliche Risiken
| Risiko                                           | Beschreibung                                         |
|--------------------------------------------------|------------------------------------------------------|
| Weitgehend fehlende IT-Strukturen im Unternehmen | Da Projekte dieser Art für ProjectTogether neu sind, sind die organisatorischen Strukturen zum dauerhaften Betrieb einer IT-Anwendung noch nicht ausgeprägt. Im Laufe des Projektes muss ein Mindestmaß aufgebaut werden. |

## 12 Glossar
| Begriff       | Beschreibung                             |
|---------------|------------------------------------------|
| AWS           | Amazon Web Services |
| AWS RDS       | Relationaler Datenbank Service von AWS |
| AWS SES       | Dienst zum Versenden und Empfangen von E-Mails von AWS |
| DDD           | [Domain Driven Design](https://de.wikipedia.org/wiki/Domain-driven_Design)     |
| Grafana       | Software zur Visualisierung von Daten zu Statistikzwecken |
|||
| Match         | Übereinstummung zwischen Daten aus Suchanfrage und Organisation |
| Match Score   | Punktzahl, die die Qualität der Übereinstummung ausdrückt. Je höher die Zahl, desto größer die Übereinstimmung. |
