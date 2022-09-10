# Api Backend
This is the backend application that is built upon .NET 6 and primlarily targets the Linux platform (although it should work on Windows too).

## Setup
1. Open the solution file (.sln) in the IDE of your choice (e.g. MS Visual Studio, Jetbrains Rider).
2. Make sure the database containers are running (see `docker-compose.yaml` in the top-level directory).
3. Launch the application.

Alternatively, you can also run the application via the command line (assuming you've installed the dotnet SDK):
```
dotnet run
```

## Adding database migrations for EF Core
In case you added a property to the domain model, you have to generate the appropriate database migrations for EF Core.

```
cd BuddyBackendApi.Infrastructure.PostgresEFCore
dotnet-ef migrations add <migration-name>
```

On the next start, the app will migrate the database automatically then.
