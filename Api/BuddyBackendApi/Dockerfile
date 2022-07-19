FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["BuddyBackendApi/BuddyBackendApi.csproj", "BuddyBackendApi/"]
RUN dotnet restore "BuddyBackendApi/BuddyBackendApi.csproj"
COPY . .
WORKDIR "/src/BuddyBackendApi"
RUN dotnet build "BuddyBackendApi.csproj" -c Release -o /app/build
RUN cd .. && dotnet test

FROM build AS publish
RUN dotnet publish "BuddyBackendApi.csproj" -c Release -o /app/publish

FROM base AS final
ARG app_version
ENV Api__AppVersion=$app_version
WORKDIR /app
COPY --from=publish /app/publish .
COPY BuddyBackendApi/rds-combined-ca-bundle.pem .
ENTRYPOINT ["dotnet", "BuddyBackendApi.dll"]
