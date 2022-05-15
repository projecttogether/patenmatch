# Beschreibung des Workflows
Dieses Dokument beschreibt den Ablauf des Matching-Workflows.

## Ablauf des Workflows
```plantuml
@startuml
start

:Geflüchteter gibt Daten\nin Anfrageformular ein;
:E-Mail mit Bestätigungslink\nwird verschickt;
#LightSkyBlue:Durchführung des Match-Prozesses\nbei Bestätigung des Links;
if (Match gefunden?) then (Ja)
    :Organisation wird per\nE-Mail benachrichtigt;
    :Weiterleitung auf\nErfolgsseite;
else (Nein)
    :Weiterleitung auf\nFehlerseite;
endif

stop
@enduml
```

## Bestätigung der Anfrage via E-Mail
Um Missbrauch vorzubeugen und insbesondere keine Anfragen mit ungültigen E-Mails an die Organisationen zu versenden,
soll jede Anfrage per E-Mail bestätigt werden.

Dazu wird nach Eingabe der Daten im Formular (bzw. Aufruf der API) eine E-Mail mit Bestätigungslink an den Geflüchteten geschickt. Dieser Bestätigungslink beinhaltet ein [JWT](https://de.wikipedia.org/wiki/JSON_Web_Token), das eine Serialisierung der Matchanfrage und somit alle relevanten Informationen enthält.
Dadurch müssen datenschutzfreundlich keine Daten über die Anfrage gespeichert werden. Gleichzeitig ist der Mechanismus fälschungssicher, da das JWT eine kryptografische Signatur enthält, die bei der Bestätigung validiert wird.

Das JWT hat eine begrenzte Lebenszeit, sodass der Link nur für eine festgelegte Anzahl von Stunden gültig ist. Abgelaufene JWTs führen dann zu einem Fehler beim Bestätigen des Links.

## Durchführung des Match-Prozesses
Wurde die E-Mail bestätigt und ist das Token gültig, wird der Match-Prozess (siehe [Match Prozess](Matching_Process.md)) gestartet.

Bei Erfolg ist das Ergebnis die Organisation, die am besten zum Geflüchteten passt.

## Benachrichtigung der Organisation via E-Mail
Wurde im vorherigen Schritt eine passende Organisation gefunden, wird diese nun per E-Mail mit Informationen aus der Anfrage (v.a. Name, E-Mail-Addresse, Zweck) benachrichtigt.

## Weiterleitung auf Erfolgs-/Fehlerseite
Da der Bestätigungslink außerhalb der eigentlichen Integration (i.d.R. der E-Mail Client) heraus geöffnet wurde, muss im letzten Schritt zurück auf die integrierende Webseite weitergeleitet werden. Dazu wird beim Starten des Matching eine Weiterleitungs-URL angegeben, der über die Query-Parameter das Ergebnis/der Fehler mitgeteilt wird (für Details siehe [Integration Guide](Integration_Guide.md)).
