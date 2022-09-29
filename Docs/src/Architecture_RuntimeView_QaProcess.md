# Qualitätssicherungs-Prozess (QA Prozess)
Der Qualitätssicherungs-Prozess dient zum einen dazu, einen Eindruck über die Nutzung und Zufriedenheit von Patenmatch zu gewinnen. Zum anderen soll er sicherstellen, dass die Leistungen der Organisationen stimmen. Insbesondere sollen Organisationen identifiziert werden, die nicht auf Anfragen reagieren oder temporär überlastet sind.

Aus Sicht der Nutzer:innen lässt sich der QA-Prozess mit folgendem Aktivitätsdiagramm beschreiben:
![QA Prozess](./Diagrams/qa_process.svg)

Der Zustand des QA-Prozesses (gehalten als Teil des `MatchStat`-Modells) kann als Zustandsautomat modelliert werden:
![QA State Machine](./Diagrams/qa_state_machine.svg)

Alle durchgeführten Matches starten zunächst im Zustand `Pending`. Nach Versand der E-Mails nach einer definierten Zeit erfolgt die Transition zu `EmailSent`. Auf diesem Wege wird sichergestellt, dass E-Mails nicht mehrfach versandt werden und das Aufrufen des Prozesses beliebig oft wiederholt werden kann.

Die versendeten E-Mails enthalten zwei Bestätigungslinks (für "wurde kontaktiert" und "wurde nicht kontaktiert"). Die Überprüfung der Echtheit (Authentifizierung) erfolgt dabei ähnlich wie bei den Match-Anfragen. Bei Klick auf einen der Links erfolgt die Transition zu `Contacted` oder `NonContacted`.