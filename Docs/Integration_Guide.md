# Integration Guide
Diese Anleitung beschreibt die Integration der REST-Schnittstelle in eine externe Anwendung.

## Termininologie
* Integration: Mit _Integration_ ist die Anwendung gemeint, die die API nutzt.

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
Das Anfrageformular enthält mit der Zielgruppe ein dynamisches Element, das typischerweise als Dropdown-Auswahlmenü angezeigt wird. Hintergrund ist hier, dass es schnell möglich sein muss, weitere Zielgruppen hinzuzufügen -- ohne die Notwendigkeit der Anpassung der Integration.

Dazu wird der Endpunkt `GET /v1/target_group` genutzt. Beispielhaft führt (für Details sei auf die Spezifikation verwiesen):

```
GET {{API_URL}}/v1/target_group?language=de
```

zu der Antwort

```json
[
  {
    "id": 0,
    "name": "Familien",
    "description": "TODO"
  },
  {
    "id": 1,
    "name": "Kinder",
    "description": "TODO"
  },
  {
    "id": 2,
    "name": "Senioren",
    "description": "TODO"
  },
  {
    "id": 3,
    "name": "Einzelperson",
    "description": "TODO"
  }
]
```

`name` bildet die anzuzeigende und lokalisierte Zielgruppe ab (abhängig vom Query-Parameter `language`). `id` ist eine eindeutige ID zum Verweis in nachfolgenden Anfragen.

### Durchführung einer Anfrage
Sobald von der Integration eine Anfrage versandt wurde, wird der Match-Prozess gestartet. Dabei wird zunächst eine Bestätigungsemail verschickt. Nach Bestätigung wird das Matching durchgeführt und bei Erfolg die Organisation per E-Mail benachrichtigt.

![Workflow Aktivitätsdiagramm](./Diagrams/workflow.svg)

Dazu wird der Endpunkt `POST /v1/match_query` verwendet. Beispielhaft (Details, siehe Spezifikation):

```json
POST {{API_URL}}/v1/match_query?redirect_url=https://my-integration.tld/match-result
Content-Type: application/json

{
  "first_name": "Max",
  "last_name": "Mustermann",
  "email": "test@example.com",
  "postal_address": "10245",
  "target_group": 0,
  "language": "de",
  "integration_name": "name-of-my-website",
  "integration_url": "https://my-website.tld/patenmatch-form",
  "accept_privacy_policy": true
}
```

Beim Feld `target_group` handelt es sich um die `id` des zuvor angefragten Zielgruppen. `integration_name` bezeichnet den Namen der Integration, also typischerweise den Namen Ihrer Organisation/Initiative und wird in der Bestätigungsemail verwendet. `integration_url` bezeichnet die URL des Formulars, von dem die Anfrage aus abgeschickt wurde (`window.location.href`).

Das Feld `accept_privacy_policy` muss `true` sein. Andernfalls wird die Anfrage mit einem Fehler (HTTP Bad Request) abgelehnt. Die Überprüfung des Flags ist auf Integrationsseite zu tätigen und soll durch eine Checkbox abgebildet werden (siehe dazu auch das angehängte Beispiel).

Alternativ zu `postal_address` können Geo-Koordinaten angegeben werden, die zuvor per GPS ermittelt wurden.

```json
POST {{API_URL}}/v1/match_query?redirect_url=https://my-integration.tld/match-result
Content-Type: application/json

{
  "first_name": "Max",
  "last_name": "Mustermann",
  "email": "test@example.com",
  "geo_position": {
    "latitude": 52.51202,
    "longitude": 13.46248
  },
  "target_group": 0,
  "language": "de",
  "integration_name": "name-of-my-website",
  "integration_url": "https://my-website.tld/patenmatch-form",
  "accept_privacy_policy": true
}
```

#### Rückkehr zur Integrationsseite
Nachdem die E-Mail bestätigt und das Matching durchgeführt wurde, leitet die Schnittstelle zur der Query-Parameter `redirect_url` Adresse weiter und hängt an die Zielseite den Query-Parameter `match_found`.
Dieser kann entweder `true` oder `false` sein und gibt an, ob das Matching erfolgreich war. Dadurch kann die Integration in einem konsistenten Aussehen über das Ergebnis benachrichtigen.

Der oben dargestellte Aufruf würde beispielhaft im Falle eines erfolgreichen Matchings, zu folgender URL (HTTP 302) weiterleiten:
```
https://my-website.tld/match-result?match_found=true
```
