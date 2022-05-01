# Matching-Prozess
Dieses Dokument beschreibt die technische Umsetzung des Matching-Prozesses ausgehend von der Anfrage über die API bis zur Auswahl der am besten passenden Organisation.

Der Prozess besteht aus mehreren Phasen, die sich wie folgt zusammensetzen und im Weiteren erklärt sind.
```plantuml
@startuml

(*) -> "Vorauswahl der\nOrganisationen"
-> "Berechnung eines Scores\npro Organisation"
-> "Auswahl der Organisation\nmit höchstem Score"
-> (*)

@enduml
```

## Designziele
**Änderbarkeit:** Da in Zukunft Änderungen bei den Kriterien zu erwarten sind, soll der Match-Prozess möglichst generisch gehalten werden.
**Erweiterbarkeit:** Da neue Kriterien dazu kommen können, soll der Prozess leicht um neue Kriterien erweitert werden können.
**Skalierbarkeit:** Da die Software in Zukunft auch über den aktuellen Anwendungsfall hinaus genutzt werden könnte, soll sie auch mit einer großen Anzahl von Organisationen und Kriterien zuverlässig und schnell arbeiten.
**Deterministisch:** Anfragen sollen zu eindeutigen und nachvollziehbaren Ergebnissen führen.

## Klassifizierung der Kriterien
### Mandatory Kriterien
Einige Kriterien sind für ein Match zwingend erforderlich. Dazu gehören z.B.:
* Entfernung zwischen Organisation und Standort des Geflüchteten ist nicht sehr groß
* Organisation hat noch freie Plätze ($Kapazität > 0$)
* Organisation bietet ausgewählten Zweck/Handlungsfeld an

### Gewichtete Kriterien
Gewichtete Kriterien sind für ein Match nicht zwingend erforderlich, bevorzugen eine Organisation aber gegenüber einer anderen -- vorausgesetzt beide erfüllen die Mandatory Kriterien.

Dazu zählen z.B.:
* Je kleiner die Entfernung, desto mehr soll die Organisation bevorzugt werden
* Je größer die Kapazität, desto mehr soll die Organisation bevorzugt werden

Dabei ist zu beachten, dass die Kriterien einen unterschiedlich starken Einfluss haben dürfen, da bspw. die Entfernung wichtiger ist als die Kapazität. Das Kapazitäts-Kriterium soll lediglich zu einer besseren Verteilung beitragen.

## Phase 1: Vorauswahl der Organisationen
Im ersten Schritt wird eine Vorauswahl der Organisationen anhand der Mandatory Kriterien getroffen.  
Dieser Filterschritt ist eindeutig und kann performant mit Standard-Datenbankoperationen umgesetzt werden (was auf das Designziel _Skalierbarkeit_ einzahlt).

Das Ergebnis ist die Teilmenge an Organisationen, die die Mandatory-Kriterien erfüllen.

## Phase 2: Berechnung eines Scores pro Organisation
Im nächsten Schritt wird ein Score pro Organisation berechnet, der aufbauend auf den gewichteten Kriterien die Güte eines Matches angibt.
Je größer der Score, desto besser passt die Anfrage zur Organisation. Passt es schlechstmöglich, ist der Score 0, führt aber trotzdem zu einem Ergebnis, da die Organisation die Mandatory-Kriterien bereits erfüllt.

Dieser Score setzt sich zusammen aus Teilscores für jedes Kriterium. Dabei hat der Score als Absolutwert keine Aussagekraft, sondern gilt lediglich als relative Metrik.

Jeder Teilscore liegt im normierten Intervall $[0.0, 1.0]$. Dies ermöglicht auf einfache Weise eine anschließende Gewichtung. Alles, was auf diese Anforderung abbildbar ist, kann als Teilscore genutzt werden.   
Bisher implementiert sind die im Folgenden beschriebenen Teilscores.

### Teilscore: Kapazität
Je höher die Kapazität, desto höher der Teilscore.

Sei $capacity$ die Kapazität einer Organisation und $max\_capacity$ die maximale Kapazität, die einen positiven Einfluss auf den Teilscore hat, dann ist der Teilscore $S_{Capacity}$ definiert als:

```math
S_{Capacity} = \frac{\min\{capacity, max\_capacity\}}{max\_capacity}
```
$max\_capacity$ ist notwendig, um den Score nach oben zu deckeln, da sonst eine beliebig hohe Kapazität einen beliebig hohen Score zur Folge haben kann. Die Division durch die maximale Kapazität normiert den Teilscore auf das Intervall $[0.0, 1.0]$.  
Die maximale Kapazität ist dabei eine global festgelegte Konstante.

#### Beispiele
Sei $max\_capacity = 50$.

**Fall 1:** Eine Organisation hat eine $capacity=5$ und liegt damit unterhalb der max. Kapazität. Dann ergibt sich:
```math
S_{Capacity} = \frac{min\{5, 50\}}{50} = \frac{5}{50} = 0.1
```

**Fall 2:** Eine Organisation hat eine $capacity=70$ und liegt damit oberhalb der max. Kapazität. Dann ergibt sich:
```math
S_{Capacity} = \frac{min\{70, 50\}}{50} = \frac{50}{50} = 1.0
```

### Teilscore: Entfernung
Je kleiner die Entfernung, desto höher der Teilscore. Im Gegensatz zur Kapazität, ist dies ein anti-proportionaler Zusammenhang.

Sei $d$ die Distanz zwischen Organisation und dem Standort des Geflüchteten, dann gilt analog für den Teilscore der Entfernung:

```math
S_{Distance} = 1 - \frac{min\{d, max\_distance\}}{max\_distance}
```
Die Subtraktion von $1$ sorgt dabei für den anti-proportionalen Zusammenhang.

#### Beispiele
Sei $max\_distance=60$.

**Fall 1:** Eine Organisation hat eine Entfernung von $d=5$ und liegt damit unterhalb der max. Entfernung. Dann ergibt sich:
```math
S_{Distance} = 1 - \frac{min\{5, 60\}}{60} = 1 - \frac{5}{60} \approx 0.917
```

**Fall 2:** Eine Organisation hat eine Entfernung von $d=100$ und liegt damit oberhalb der max. Entfernung. Dann ergibt sich:
```math
S_{Distance} = 1 - \frac{min\{100, 60\}}{60} = 1 - \frac{60}{60} = 0
```

### Gesamtscore
Um den Gesamtscore zu berechnen, wird die gewichtete Summe aus den Teilscores berechnet. Die Gewichte steuern dabei den Einfluss jedes einzelnen Teilscores auf den Gesamtscore.

Seien $S_i$ die verschiedenen Teilscores und $w_i$ das Gewicht zum $i$-ten Teilscore, dann gilt für den Gesamtscore:
```math
S = \sum_{i=1}^{n} w_i * S_i
```

#### Beispiel
Werden die Teilscores für die Kapazität und die Entfernung einbezogen und seien die Gewichte festgelegt auf:
* $w_{Capacity}=1$
* $w_{Distance}=10$

Damit hat die Entfernung einen 10-mal so großen Einfluss wie die Kapazität.
Für den Gesamtscore gilt dann:
```math
S = w_{Capacity} * S_{Capacity} + w_{Distance} * S_{Distance}
```

**Fall 1:** Angenommen die Teilscores für eine Anfrage berechnen sich für Organisation A zu $S_{Capacity}=0.6$ und $S_{Distance}=0.9$, dann folgt:
```math
S = 1*0.6 + 10*0.9
= 9.6
```

**Fall 2:** Angenommen die Teilscores für eine Anfrage berechnen sich für Organisation B zu $S_{Capacity}=0.8$ und $S_{Distance}=0.85$, dann folgt:
```math
S = 1*0.8 + 10*0.85
= 9.3
```

Da Organisation A einen höheren Score hat, sollte A ausgewählt werden. Hier ist zu erkennen, dass Organisation B einen signifikant höheren Kapazitäts-Teilscore hat, aber einen leicht niedrigeren Distanz-Teilscore.
Da die Distanz aber deutlich höher gewichtet wird, ist der Gesamtscore für B trotzdem kleiner.

## Phase 3: Auswahl der Organisation mit höchstem Score
Aus den im vorherigen Schritt berechneten Gesamtscores pro Organisation wird die Organisation ausgewählt, die den höchsten Gesamtscore hat.

## Festzulegende Parameter
Für die in dem Dokument beschriebene Implementierungen, sind folgende Parameter festzulegen:

| Parameter       | Beschreibung                                                                       | Wert |
|-----------------|------------------------------------------------------------------------------------|------|
| $w_{Capacity}$  | Gewicht für die Kapazität                                                          | 1.0  |
| $max\_capacity$ | Höchste Kapazität für positiven Einfluss auf Score                                 | ?    |
| $w_{Distance}$  | Gewicht für die Distanz                                                            | ?    |
| $max\_distance$ | Höchste zulässige Distanz, die zu Ergebnis führt (für Mandatory-Kriterium + Score) | ?    |
