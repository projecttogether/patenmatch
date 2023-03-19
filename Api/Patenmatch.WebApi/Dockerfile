FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["Patenmatch.WebApi/Patenmatch.WebApi.csproj", "Patenmatch.WebApi/"]
RUN dotnet restore "Patenmatch.WebApi/Patenmatch.WebApi.csproj"
COPY . .
WORKDIR "/src/Patenmatch.WebApi"
RUN dotnet build "Patenmatch.WebApi.csproj" -c Release -o /app/build
RUN cd .. && dotnet test

FROM build AS publish
RUN dotnet publish "Patenmatch.WebApi.csproj" -c Release -o /app/publish

FROM base AS final
ARG app_version
ENV Api__AppVersion=$app_version
WORKDIR /app
COPY --from=publish /app/publish .
COPY Patenmatch.WebApi/global-bundle.p7b .
ENTRYPOINT ["dotnet", "Patenmatch.WebApi.dll"]
