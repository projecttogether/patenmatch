# Hinzufügen neuer E-Mail/Web Templates
E-Mail und Web-Templates werden in [Liquid-Syntax](https://shopify.github.io/liquid/) erstellt.

Alle in dieser Anleitung benutzten Pfade beziehen sich auf einen Pfad unterhalb von `Api/BuddyBackendApi.Infrastructure.LiquidTemplating`.

## Anlegen der Template-Dateien
### E-Mail
Templates für E-Mails werden im Unterordner `Templates/Email` platziert.   
Dabei muss sowohl ein Template mit der Endung `.html.liquid` als auch `.txt.liquid` erstellt werden. Hintergrund hierfür ist
die notwendige Abwärtskompatibilität für E-Mail Clients, die kein HTML unterstützen oder anzeigen.

### Web
Für Web-Templates reicht ein Template mit der Endung `.html.liquid`.

## Kopieren der Templates in das Ausgabeverzeichnis
Im Eigenschaftsmenü der Template-Datei muss die Option _Copy to output directory_ auf _Copy if newer_ geändert werden
(dies ist die Benennung in JetBrains Rider, Visual Studio könnte leicht abweichen).

## Benutzen des Templates
Das `ITemplateService`-Interface besitzt eine Methode namens `RenderTemplate`, die ein Template in der entsprechenden Sprache rendert.
Als Name wird der Dateiname des Templates mit relativem Pfad zum Projekt (e.g. `Email/QaResult.html.liquid`) übergeben.

Für E-Mails gibt es zudem gesondert den `IEmailTemplateService`. Für Details sei hier auf den Code verwiesen.

## Testen der Templates
Um ein Template leicht unabhängig von der Implementierung des Use-Cases testen zu können, gibt es im Development Build den Endpunkt
`/v1/testing/template`.

Ein Aufruf sieht dann z.B. so aus:
```
https://localhost:7266/v1/testing/template?template_name=Email%2FQaReminder.html.liquid&language=de
```
