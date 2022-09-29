# Kontextabgrenzung
## Fachlicher Kontext
![Fachlicher Kontext](./Diagrams/domain_scope.svg)

Zum fachlichen Kontext der Anwendung gehört zum einen eine *Backend API* (im Diagramm beschriftet als "Patenmatch API"). Zum anderen gehört dazu ein *Admin Frontend*, über das die Stammdaten (insbesondere die Organisationen) verwaltet werden können.
Darüber hinaus wird ein *Test Frontend* entwickelt, über das die Anwendung in Form von User Tests evaluiert werden kann.

Explizit nicht im fachlichen Kontext der Anwendung liegt die Integration. Diese ist Aufgabe anderer Stakeholder (z.B. für die Integration in die App des BMI).

## Technischer Kontext
![Technischer Kontext](./Diagrams/technical_scope.svg)

Im Zentrum steht die *Patenmatch API*, die über ein REST/HTTP Protokoll von verschiedenen Clients angesteuert wird (siehe dazu auch *Fachlicher Kontext*).
