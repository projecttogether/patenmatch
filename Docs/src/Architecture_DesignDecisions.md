# Entwurfsentscheidungen
## PostgreSQL als Datenbank
**Datum:** 2022-07-21

Als Datenbanksystem soll PostgreSQL genutzt werden. Diese Entscheidung ist begründet durch:
* Grafana als Statistiktool bietet in der Open-Source Version integrierte Unterstützung für PostgreSQL. Andere Datenbanksysteme (wie z.B. MongoDB) sind nur mit Enterprise-Lizenz unterstützt.
* *AWS RDS* ist auch für kleinere Datenbanken in Bezug auf die Kosten akzeptabel
* Datenbanken wie *AWS DynamoDB* sind nur bedingt für Datenaggregation geeignet

## Geo Resolve DB
**Datum:** ?

Um die Distanz zwischen Organisation und Nutzer:in auf Basis der PLZ zu ermitteln, wird eine Mapping von PLZ zu Geo-Koordinaten (Latitide, Longitude) verwendet.   
Dieses wird aus einer CSV-Datei befüttert.

Es gibt von zahlreichen Anbietern (z.B. Google Maps) Geo Resolve APIs, die Postadressen in Geo-Koordinaten auflösen. Da diese jedoch verhältnismäßig teuer sind und die feine Granularität nicht notwendig ist, ist eine eigene einfachere Implementierung vorzuziehen.

## Umstieg auf interne Template-Engine für E-Mails
**Datum: 2022-08-20**

Zuvor wurde die integrierte Template-Engine von AWS SES verwendet. Dies bringt jedoch einige Nachteile mit sich:
- Die Templates sind außerhalb des automatisierten (Integrations-)Test Scopes. Es gab schon mehrfach das Problem, dass die Templates einen Fehler hatten und es erst nach dem Deployment bemerkt wurde.
- Erhöhung des Vendor Lock-ins
- Unterscheidung zwischen Staging und Prod Ressourcen erhöht Komplexität
- Fehlende Features (z.B. HTML Escaping)

Daher ist nun die Entscheidung gefallen, stattdessen das Templating in die Anwendung zu integrieren und per AWS SES nur noch die vollständig zusammengestellte E-Mail zu verschicken.
