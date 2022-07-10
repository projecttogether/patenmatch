# Architekturdokument
Dieses Dokument beschreibt die Softwarearchitektur der Anwendung und verbundenen Designentscheidungen. Die Dokumentation orientiert sich am [arc42](https://www.arc42.de/overview/) Architekturtemplate und folgt i.A. DDD-Entwurfsmustern.

## 1 Einführung und Ziele
### 1.1 Aufgabenstellung
Ziel des Projektes ist es, eine öffentliche Webschnittstelle zur Verfügung zu stellen, die von Drittanbietern genutzt werden kann, um ein Matching zwischen ukrainischen Geflüchteten und Organisationen, die Patenschaften vermitteln durchzuführen.

Ziel dieses Matchings ist es, eine bestmögliche Übereinstimmung auf Basis festgelegter Kriterien zu finden und damit Aufwände bei Patenschaftsorganisationen zu reduzieren.

Zur Verwaltung der Stammdaten soll außerdem ein Frontend entwickelt werden, das über einen Zugriffsschutz nur intern zugänglich ist.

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
    * Bundesinnenministerium (BMI)/Capgemini: Integration in offizielle App
    * ...

## 2 Randbedingungen
### 2.1 Technische Randbedingungen
#### Nutzung von AWS
Da keine eigene Infrastruktur vorhanden ist und AWS (Amazon Web Services) für gemeinnützige Organisationen Unterstützungsprogramme in Form von freien Guthabenkontingenten bietet, soll AWS als Cloud-Plattform zum Betrieb der Anwendung genutzt werden.

Die Nutzung soll sich dennoch in einem kosteneffizienten Rahmen bewegen.

### 2.2 Organisatorische Randbedingungen
#### Managed Hosting
Das Hosting der Anwendung soll weitgehend durch die Cloud-Plattform gemanaged werden, sodass die Anwendung ohne manuelle Eingriffe sehr zuverlässig läuft und nicht manuell gewartet werden muss (z.B. das Installieren von Betriebssystemupdates).   
Dies hängt auch damit zusammen, dass die Organisation zurzeit noch nicht das dafür notwendige Personal zur Verfügung hat.

Dies führt z.T. zu höheren Kosten, ist aber nach Abwägung im Einzelfall zu bevorzugen.

#### Datenschutz
Die Software muss DSGVO-konform benutzt werden können. Da es sich nur um eine API handelt, sind Teile (insbesondere die Datenschutzerklärung) ausgelagert. Grundsätzlich gilt aber das Prinzip der Datenminimierung.

### 2.3 Konventionen
| Konvention | Beschreibung |
|-----------------------------------|-------------------------------------------------------------|
| Benennung von Dateien und Ordnern | Namenskonventionen von Dateien und Ordner werden in der für die<br>jeweiligen Technologie üblichen Konvention verwendet. |
| Versionierung | [Semantic Versioning](https://semver.org/lang/de/)


## 3 Kontextabgrenzung
### 3.1 Fachlicher Kontext
Teil der Anwendung ist die Backend API selbst. Außerdem wird ein Admin Frontend entwickelt, mit dem Stammdaten verwaltet werden können.

Nicht Teil der Anwendung ist die Integration. Diese ist Aufgabe anderer Stakeholder (z.B. für die Integration in die App des BMI).

![Fachlicher Kontext](./Diagrams/domain_scope.svg)

### 3.2 Technischer Kontext
_TODO_

## 4 Lösungsstrategie
| Ziel/Anforderung | Architekturansatz | Details |
|-------------------------|--------------------|-----------------|
| Wartbarkeit und Erweiterbarkeit | Umsetzung von Prinzipien des Domain Driven Designs (DDD) mit dem Onion Architekturmuster | siehe z.B. https://www.innoq.com/de/blog/ddd-mit-onion-architecture-umsetzen/ |
| Zuverlässigkeit | Design und Entwicklung als native Cloud-Anwendung | Design und Entwicklung für gute Skalierbarkeit |
| Zuverlässigkeit | Einsatz von Test Driven Development (TDD) | Design für Testbarkeit |
| Kosteneffizienz | Abwägung zwischen Cloud Provider Vendor Lock-In und Kosten im Einzelfall | |

_TODO:_ Verweise auf Details ergänzen

## 5 Bausteinsicht
### Level 1
Das unten liegende Diagramm stellt die interne Struktur des API Backends dar. Es folgt dabei dem Architekturmuster [Onion Architektur](https://www.innoq.com/de/blog/ddd-mit-onion-architecture-umsetzen/). Das bedeutet, es gibt ein technologiefreies Domänenmodell und die Infrastruktur befindet sich im äußeren Rin. Abhängigkeiten sind nur nach Innen zulässig.

Dies sorgt dafür, dass die Infrastruktur (e.g. Cloud-Plattform, Auswahl der Datenbankdienste) leicht austauschbar ist und sorgt gleichzeitig für eine gute Erweiterbarkeit und Testbarkeit.

![Level 1](./Diagrams/level1.svg)

### Level 2
#### Domain Model
Das Domänenmodell ist hinreichend einfach, daher sei hier auf den Code verwiesen. Im Wesentlichen enthält es:

* reine Datenmodelle der Entitäten
* Geschäftslogik für Berechnung der Match-Scores

#### Domain Services
![Level 2 Domain Services](./Diagrams/level2_domain_services.svg)

Die Domänenservices können in zwei Ebenen klassifiziert werden. Auf der unteren Ebene liegen Services, die am Matchprozess beteiligt sind:
* **Match Stats Service:** Speichert Statistiken über durchgeführte Matchces
* **Match Query Token Service:** Generiert und verarbeitet Tokens aus E-Mail Bestätigungslinks
* **Match Service:** Führt Matching durch (berechnet mithilfe des Domänenmodells die Scores und wählt dann die passende Organisation aus)

Auf der oberen Ebene befinden sich Services, die die Daten aus der unteren Ebene aggregieren:
* **Match Process Service:** Führt "Match-Workflow" durch (siehe dazu _Laufzeitsicht_). Dies schließt unter anderem auch das Verschicken der E-Mails und Auflösen von Postadressen mit ein.
* **Organization Service:** Bildet die Prozesse rund um Organisationen ab (CRUD-Operationen + Anreicherung mit weiteren Daten aus Auflösen der eingegebenen Adressen in Geo-Koordinaten)

#### Application Services
Gemäß des Onion Architekturmusters bilden die Application Services das Bindeglied zwischen den Domain Services und der Infrastruktur. Sie implementieren daher u.a. die Repositories.

Eine Besonderheit stellt hier der _GeoPlzDB_ Service dar. Hier wird zurzeit keine 3rd Party Infrastruktur angebunden, sondern die Schnittstelle ist direkt mit einem PLZ zu Geo-Koordinaten aus einer CSV-Datei implementiert. In Zukunft wäre es aber denkbar, dass hier ein externer Dienst (e.g. Google Maps) Anwendung findet, sodass ganze Postadressen aufgelöst werden können.

#### Infrastruktur
In der Infrastrukturschale befinden sich u.a.:
* ASP.NET 6 Web API zur Implementierung der REST-API
* AWS SES (Simple Email Service) zum Versand von E-Mails
* AWS DynamoDB als Datenbank
* MongoDB als alternative Datenbank (zurzeit nicht genutzt, aber funktionsfähig)
* Integrationstests

## 6 Laufzeitsicht
### Matching Prozess
Der Matching Prozess beschreibt die Auswahl der passenden Organisation und ist weiterführend in [Matching_Process.md](./Matching_Process.md) dokumentiert.

![Match Prozess](./Diagrams/matching_process.svg)

### Workflow
Der Workflow schließt den ganzen Ablauf in der Anwendung aus Sicht eines Nutzers/einer Nutzerin ein.
![Workflow](./Diagrams/workflow.svg)
Weitere Information unter [Workflow.md](./Workflow.md).

## 7 Verteilungssicht
TODO

## 8 Querschnittliche Konzepte
TODO

## 9 Entwurfsentscheidungen
TODO

## 10 Qualitätsanforderungen
TODO

## 11 Risiken und technische Schulden
TODO

## 12 Glossar
TODO
