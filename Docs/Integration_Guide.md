# Integration Guide
Diese Anleitung beschreibt die Integration der REST-Schnittstelle in eine externe Anwendung.

## Spezifikation und Versionierung
Die öffentliche REST-API der Anwendung ist unter [public-api-spec.yaml](./public-api-spec.yaml) im OpenAPI 3 Format spezifiziert.

Die API ist nach [Semantic Versioning](https://semver.org) versioniert. Daher kann innerhalb einer Major-Version Abwärtskompatibilität angenommen werden.

## Beispiel
Ein Integrationsbeispiel ist im Unterordner `IntegrationExample` zu finden.

* [make-match-query.html](./IntegrationExample/make-match-query.html): Anfrageformular mit Durchführung des REST Requests
* [match-result.html](./IntegrationExample/match-result.html): Anzeige des Match-Ergebnisses nach Rückkehr

## Integrationsschritte
Im Folgenden sind die Bestandteile einer vollständigen Integration näher beschrieben.

### Aufbau des Anfrageformulars
Das Anfrageformular enthält mit der Zielgruppe ein dynamisches Element, das typischerweise als Dropdown-Auswahlmenü angezeigt wird. Hintergrund ist hier, dass es schnell möglich sein muss, weitere Zielgruppen hinzuzufügen -- ohne die Notwendigkeit einer Anpassung der Integration.

Dazu wird der Endpunkt `GET /v1/purpose` genutzt. Beispielhaft führt (für Details sei auf die Spezifikation verwiesen):

```
GET {{API_URL}}/v1/purpose?language=de
```

zu der Antwort

```json
[
  {
    "id": 0,
    "name": "Familien"
  },
  {
    "id": 1,
    "name": "Kinder"
  },
  {
    "id": 2,
    "name": "Senioren"
  },
  {
    "id": 3,
    "name": "Einzelperson"
  }
]
```

`name` bildet die anzuzeigende und lokalisierte Zielgruppe ab. `id` ist eine deutige ID zum Verweis in nachfolgenden Anfragen.

### Durchführung einer Anfrage
Sobald von der Integration eine Anfrage versandt wurde, wird der Match-Prozess gestartet. Dabei wird zunächst eine Bestätigungsemail verschickt. Nach Bestätigung wird das Matching durchgeführt und bei Erfolg die Organisation per E-Mail benachrichtigt.

![Workflow Aktivitätsdiagramm](./Diagrams/workflow.svg)

Dazu wird der Endpunkt `POST /v1/matchquery` verwendet. Beispielhaft (Details, siehe Spezifikation):

```json
POST {{API_URL}}/v1/matchquery?redirect_url=https://my-integration.tld/match-result
Content-Type: application/json

{
  "first_name": "Max",
  "last_name": "Mustermann",
  "email": "test@example.com",
  "postal_address": "10245",
  "purpose": 0,
  "language": "de"
}
```

Beim Feld `purpose` handelt es sich um die `id` des zuvor angefragten Zielgruppen.

Alternativ zu `postal_address` können Geo-Koordinaten angegeben werden, die zuvor per GPS ermittelt wurden.

```json
POST {{API_URL}}/v1/matchquery?redirect_url=https://my-integration.tld/match-result
Content-Type: application/json

{
  "first_name": "Max",
  "last_name": "Mustermann",
  "email": "test@example.com",
  "geo_position": {
    "latitude": 52.51202,
    "longitude": 13.46248
  },
  "purpose": 0,
  "language": "de"
}
```

#### Rückkehr zur Integrationsseite
Nachdem die E-Mail bestätigt und das Matching durchgeführt wurde, leitet die Schnittstelle zur der Query-Parameter `redirect_url` Adresse weiter und hängt an die Zielseite den Query-Parameter `match_found`.
Dieser kann entweder `true` oder `false` sein und gibt an, ob das Matching erfolgreich war. Dadurch kann die Integration in einem konsistenten Aussehen über das Ergebnis benachrichtigen.

Der oben dargestellte Aufruf würde beispielhaft im Falle eines erfolgreichen Matchings, zu folgender URL (HTTP 302) weiterleiten:
```
https://my-integration.tld/match-result?match_found=true
```
