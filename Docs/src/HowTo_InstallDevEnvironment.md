# Installation einer Entwicklungsumgebung
Dieser Abschnitt beschreibt die Installation aller für die Entwicklung benötigen Tools.

## Datenbank
### Benötigte Tools
* [Docker](https://docs.docker.com/get-docker/)
* [Docker Compose](https://docs.docker.com/compose/install/)

### Einmalige Schritte
```shell
# Erstellen des Datenbank-Containers
docker-compose up -d
```
### Bei jedem Start
```shell
# Starten des Containers
docker-compose start
```

## Backend
### IDEs
Geeignete IDEs sind:
* [Jetbrains Rider](https://www.jetbrains.com/de-de/rider/)
* [Microsoft Visual Studio](https://visualstudio.microsoft.com/de/)
* [Microsoft Visual Studio Code](https://visualstudio.microsoft.com/de/)
    * mit [C# Extension](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csharp)

Sofern nicht Visual Studio genutzt wird, muss möglicherweise separat das .NET SDK installiert werden. Siehe dazu [Download .NET](https://dotnet.microsoft.com/en-us/download)

### Variante 1: Öffnen der Projektmappe
Die Projektmappe `BuddyBackendApi.sln` unter `Api` mit einer der oben genannten IDEs öffnen.

### Variante 2: Über die Cli
Alternativ (insbesondere bei Nutzung von VS Code) bietet sich die Nutzung über die Cli an:

```shell
cd Api/BuddyBackendApi
dotnet run
```

## Admin-Frontend
### Benötige Tools
* [Node.js](https://nodejs.org/en/) (Yarn als Paketmanager bevorzugt)

Als IDE für das auf Angular basierende Frontend wird Visual Studio Code mit der [Angular Language Service Extension](https://marketplace.visualstudio.com/items?itemName=Angular.ng-template) empfohlen.

### Installation der Abhängigkeiten
```shell
cd Frontend
yarn install
```

### Starten der Anwendung
```shell
cd Frontend
yarn start
```
