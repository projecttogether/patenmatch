# Matching-Prozess
Dieses Dokument beschreibt die technische Umsetzung des Matching-Prozesses ausgehend von der verifizerten Anfrage bis zur Auswahl der am besten passenden Organisation.

Der Prozess besteht aus mehreren Phasen, die sich wie folgt zusammensetzen und im Weiteren erklärt sind.

![Matching Prozess Aktivitätsdiagramm](./Diagrams/matching_process.svg)

## Designziele
**Änderbarkeit:** Da in Zukunft Änderungen bei den Kriterien zu erwarten sind, soll der Match-Prozess möglichst generisch gehalten werden.
**Erweiterbarkeit:** Da neue Kriterien dazu kommen können, soll der Prozess leicht um neue Kriterien erweitert werden können.
**Skalierbarkeit:** Da die Software in Zukunft auch über den aktuellen Anwendungsfall hinaus genutzt werden könnte, soll sie auch mit einer großen Anzahl von Organisationen und Kriterien zuverlässig und schnell arbeiten.
**Deterministisch:** Anfragen sollen zu eindeutigen und nachvollziehbaren Ergebnissen führen.

## Klassifizierung der Kriterien
### Mandatory Kriterien
Einige Kriterien sind für ein Match zwingend erforderlich. Dazu gehören z.B.:
* Entfernung zwischen Organisation und Standort des Geflüchteten ist kleiner als eingestellte max. Distanz (pro Organisation)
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
Je höher die Kapazität, desto höher der Teilscore. Die Kapazität ist auf einen Bereich zwischen 1 und 5 begrenzt und ist ein Schätzwert, der einmalig beim Anlegen der Organisation auf Basis von Werten aus Vorjahren eingetragen wird.

Sei $capacity$ die Kapazität einer Organisation, dann ist der Teilscore $S_{Capacity}$ definiert als:

```math
S_{Capacity} = \frac{capacity - 1}{5 - 1}
```
Die Subtraktion verschiebt das Intervall von $[1,5]$ auf $[0,4]$. Die Division durch die Intervalllänge normiert auf das Intervall $[0.0,1.0]$.

#### Beispiele
**Fall 1:** Eine Organisation hat eine $capacity=5$ und liegt damit unterhalb der max. Kapazität. Dann ergibt sich:
```math
S_{Capacity} = \frac{5 - 1}{5 - 1} = 1.0
```

**Fall 2:** Eine Organisation hat eine $capacity=3$ und liegt damit oberhalb der max. Kapazität. Dann ergibt sich:
```math
S_{Capacity} = \frac{3 - 1}{5 - 1} = \frac{2}{4} = 0.5
```

### Teilscore: Entfernung
Je kleiner die Entfernung, desto höher der Teilscore. Im Gegensatz zur Kapazität, ist dies ein anti-proportionaler Zusammenhang.

Sei $d$ die Distanz zwischen Organisation und dem Standort des Geflüchteten, dann gilt analog für den Teilscore der Entfernung:

```math
S_{Distance} = 1 - \frac{min\{d, max\_distance\}}{max\_distance}
```
Die Subtraktion von $1$ sorgt dabei für den anti-proportionalen Zusammenhang. $max\_distance$ ist die maximale Entfernung, die noch zu einem Score größer als 0 führt und ist fest und global definiert.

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

### Teilscore: Zufälligkeit (abhängig von Kapazität)
Wenn alle Parameter für zwei Organisationen gleich sind (gleiche PLZ/bundesweit und gleiche Kapazität), wird aufgrund der Programmlogik immer dieselbe Organisation ausgewählt.

Um dies zu kompensensieren und überdies eine "Lastverteilung" zu integrieren, soll der Score auch eine zufällige Komponente haben.

Dieser Teilscore liefert ebenso immer einen Wert zwischen 0 und 1 und wird über die Konfiguration gewichtet. Daher kann er sogar dazu verwendet werden, mit einer geringen Wahrscheinlichkeit Organisationen mit einem kleineren Kapazitätsscore zu bevorzugen.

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

| Parameter       | Beschreibung                                                                       |
|-----------------|------------------------------------------------------------------------------------|
| $w_{Capacity}$  | Gewicht für die Kapazität                                                          |
| $w_{Distance}$  | Gewicht für die Distanz                                                            |
| $max\_distance$ | Höchste zulässige Distanz, die zu Ergebnis führt (für Mandatory-Kriterium + Score) |
