# Einführung
_Patenmatch_ (ehemals _Buddyapp_) ist ein Webdienst, der Geflüchtete zu Patenschaftsprogrammen im deutschen Raum vermittelt. Dabei soll die
bestmögliche Übereinstimmung in Bezug auf Ort, Zweck, Kapazität u.ä. gefunden werden.

## Aufgabenstellung
Ziel des Projektes ist es, eine öffentliche Webschnittstelle zur Verfügung zu stellen, die von Drittanbietern genutzt werden kann, um ein Matching zwischen ukrainischen Geflüchteten und Organisationen, die Patenschaften vermitteln durchzuführen.

Ziel dieses Matchings ist es, eine bestmögliche Übereinstimmung auf Basis festgelegter Kriterien zu finden und damit Aufwände bei Patenschaftsorganisationen zu reduzieren.

Zur Verwaltung der Stammdaten soll außerdem ein Administrations-Frontend entwickelt werden, das über einen Zugriffsschutz nur intern zugänglich ist.

Das folgende Anwendungsfalldiagramm gibt einen Überblick über die von der Anwendung realisierten Anwendungsfälle:

![Use Cases Diagram](./Diagrams/use_cases.svg)

## Stakeholder
* ProjectTogether
    * Produktmanager pflegen Stammdaten
    * Administratoren sorgen für den Betrieb der Software
* ukrainische Geflüchtete: Nutzer:innen des Gesamtsystems und Zielgruppe
* Integratoren der Schnittstelle
    * ProjectTogether: min. Testintegration, ggf. Betrieb eines eigenen Frontends
    * Bundesinnenministerium (BMI)/Capgemini: mögliche Integration in offizielle App
    * Handbook Germany
    * ...
