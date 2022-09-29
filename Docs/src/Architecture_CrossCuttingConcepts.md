# Querschnittliche Konzepte
## Versionierung nach SemVer
Für eine konsistente Versionierung wird insbesondere die Backend API nach [Semantic Versioning](https://semver.org) versioniert. Für andere im Zusammenhang stehende Systeme mag es ebenso sinnvoll sein, ist aber nicht explizit gefordert.

## RESTful API
Alle Clients der Patenmatch API (Admin Frontend, Test Frontend, verschiedene Integrationen) greifen auf dieselbe REST-API via HTTP(S) zu. 
Die API besteht aus einem öffentlichen und einem nicht-öffentlichen Teil.

Für den öffentlichen Teil wird eine OpenAPI Schema gepflegt (unter `Docs/public-api-spec.yaml`).
Der nicht-öffentliche Teil ist durch einen API-Key geschützt, der auch bei der Anmeldung über das Admin-Frontend eingegeben werden muss.

## Teststrategie/-plan (V&V)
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

## Authentifizierung
Einige API-Endpunkte benötigen einen Zugriffsschutz (z.B. Ändern vorhandener Organisationen). Da Mehrbenutzerfähigkeit zurzeit kein Anwendungsfall ist, wird daher nur ein konfigurierbarer _API Key_ verwendet, der sowohl zur Authentifizierung von API-Anfragen verwendet wird als auch zum Login in das Admin-Frontend.

Dieser wird über den HTTP Header `API_KEY` allen zugriffsgeschützten API-Endpunkten übergeben. Implementierungsseitig ist dieser Schutz mit dem Klassen- und Methodenattribut `[ApiKey]` abgebildet.