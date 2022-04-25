# Matching-Tool von Geflüchteten mit Buddy-Programmen

## Datenmodell
```plantuml
@startuml

entity Organization {
  + Id (PK)
  --
  Name
  EMail
  Location
  Radius
  Capacity
}

entity OrganizationCredentials {
  + Id (PK, FK) 
  --
  Password/Token
}

Organization ||-left-|| OrganizationCredentials

entity Purpose {
  + Id (PK)
  --
  Purpose
}

Organization -right-|{ Purpose

entity MatchQuery {
  Persistierung nur notwendig, wenn Deduplikation wichtig ist
  --
  + Id (PK) 
  --
  FirstName
  Surname
  EMail
  Location
}
  
MatchQuery -left-o{ Purpose
  
@enduml
```
  
## API-Endpunkte
- Durchführung eines Matchings mit Eingaben (Vorname, Nachname, E-Mail, Standort/PLZ, Buddy-Zweck)
  - öffentlicher Zugriff (keine Zugriffsbeschränkungen)
- Änderung der Kapazität einer Organisation
  - Zugriff nur für Organisation
  - d.h. Organisation braucht Möglichkeit sich zu authentifizieren + Authorisierung (--> Login mit bereitgestellten Zugangsdaten)
- Administrative Endpunkte mit Zugriff nur für ProjectTogether
  - Hinzufügen von neuen Organisationen
  - Änderung bestehender Organisationen
  - Löschen von Organisationen

## Match-Kriterien Klassifizierung
- Mandatory (Realisierung als "Vor-Filter")
  - `Distance(OrganizationLocation, UserLocation) < OrganizationRadius`
  - `Capacity > 0`?
- Optional (mit Gewichtung), e.g. Berechnung eines Scores, sodass höherer Score --> besserer Match
  - Größere Kapazität führt zu höherem Score?
  - Kleinere Distanz führt zu höherem Score?
  - Übereinstimmungen bei Zwecken geben pauschal Punkte?

Für optional gewichtete Kriterien muss eine Berechnungsvorschrift mit Gewichten festgelegt werden
  
## Fragen
### Funktional
- "Initiativen und Organisationen" sind aus Datensicht äquivalent?
  **Ja**
- PLZ: Soll diese eindeutig gematcht werden oder auch nahgelegende Entfernungen erlauben?
  --> Im letzten Fall wäre Darstellung mit Position + Radius sinnvoller
  **PLZ per Google Maps, später per GPS**
- Wie werden die Kriterien gewichtet?
  - Sind manche Kriterien zwingend notwendig? (e.g. PLZ)
  - Gibt es optionale Kriterien mit unterschiedlicher Gewichtung? Wie sehen die Gewichte dann aus?
- Wie viele Organisationen sind insgesamt zu erwarten?
  **< 1000**
- Buddy-Zweck bei Suche auch mit Mehrauswahl?
  **Nein, da sehr harte Kritierien**
- Wie Standort eingeben?
  **PLZ oder GPS, Straße optional**
- Ist zu erwarten, dass weitere Kriterien dazukommen? Sind Änderungen häufig? (d.h. müssen Kriterien konfigurierbar sein oder reicht Hartkodierung)
  **Dazukommen eher ja. Konfigurieren nein.**
- Counter für Kapazitäten verringern
  - Wenn es zwar ein Match gab, aber die Organisation die Person(en) nicht annimmt, gibt es u.U. Diskrepanz zwischen realer und angegebener Kapazität.
    Diese kann über die Schnittstelle für Organisationen korrigiert werden. Ist das so gedacht/akzeptiert?
  - Dieser Mechanismus ist anfällig für Manipulationen. Szenario: Jemand macht mehrfach hintereinander Suchanfragen mit Fake-Daten. Dadurch könnte das System außer Kraft gesetzt werden, da Kapazität=0. Das lässt sich nur bedingt verhindern, da
      - Eingaben nicht wirkungsvoll validiert werden können
      - De-Duplizierung ist u.U. aber trotzdem sinnvoll (sodass gleiche Eingaben nicht zu mehreren Mails führen; das hat aber Datenschutzimplikationen, da die Eingaben dann für begrenzte Zeit gespeicehrt werden müssen)
      - Insgesamt würde ich eher zur rein-manuellen Verwaltung der Kapazität raten
  - **Passt, nicht dekrementieren**
- Grafische Oberfläche zum Ändern der Kapazität für MVP notwendig?
  **Nein**
- Ist Mehrbenutzerfähigkeit eine Anforderung für die administrativen Seiten (nur ProjectTogether)?
  **Nein**
- Ausblick auf weitere Use-Cases? (d.h. sind weitere "größere Features" geplant, die nach dem Launch umgesetzt werden sollen und nicht Teil des Anforderungsdokuments sind?)
  - **nicht nur für Geflüchtete, sondern auch andere Programme (z.B. Bildung und Sprache, Jobmarkt)**

### Nicht-funktional
- Gibt es Anforderungen an das Deployment? (Cloud vs vorhandene Infrastruktur?)
  - Gibt es dabei sonstige Einschränkungen?
  - **Keine Einschränkungen, freie Wahl**
- Wie viele Nutzer sollen die API min. gleichzeitig benutzen können ohne nennenswerte Verzögerungen
  - --> Skalierbarkeit?
  - **~ 100**
- Wie lange soll die Software eingesetzt werden? Nur für Ukraine-Krise oder sind weitere Anwendungen für andere Fälle denkbar?
  - Langfristig entwickeln

## Antworten auf "offene Fragen"
> Wie können wir die Stammdaten der Buddy-Programme möglichst unkompliziert in
die Datenbank einpflegen? Was ist die Grundlage? (Excel?)

Über eine (zugriffsgeschützte) grafische Oberfläche mit einmaligen Initialimport aus Excel. Weitere Datenverwaltung dann über besagte Oberfläche.
  
> Wie können die Kapazitäten, also verfügbare Buddy-Personen für Geflüchtete,
automatisiert und unkompliziert aktualisiert werden in der Datenbank. (Manuell
Eingabe der Kapazitäten muss natürlich irgendwo erfolgen, aber Schnittstelle
möglich?)

Die Schnittstelle in Form eines API-Endpunktes (siehe oben) wäre auf jeden Fall vorhanden und könnte auch so konzeptioniert werden, dass sie von der Organisation als öffentliche Schnittstelle verwendet werden kann.

Dennoch ist es vermutlich sinnvoller dies zumindest mittelfristig mit einer grafischen Oberfläche auszustatten.
Das kann auch als weitere Sicht in das gleiche Frontend wie für die Verwaltung der Stammdaten integriert werden.

> Wie geht es nach dem Erstellen der Datenbank und den Schnittstellen weiter?
Braucht es weitere Pflege der Daten und wenn ja, wer kann das machen?

Ich nehme an, dass das eher eine organisatorische Frage ist. Die technische Seite der Lösung dürfte oben beantwortet sein. Fehlt dann noch etwas?

## Weitere Vorgehensweise
- Klärung der o.g. Fragen
- Grobschätzung und Bewertung der Machbarkeit
- In Kooperation Erstellung von User-Stories
- Schätzung und Priorisierung der User-Stories --> Definition eines MVP
- Implementierung kann parallel zur Erstellung der User-Stories beginnen
- Implementierung eines Prototypen