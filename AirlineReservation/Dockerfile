# Utiliser l'image de base .NET 9 SDK pour la construction
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copier les fichiers de projet et restaurer les dépendances
COPY ["AirlineReservation.API/AirlineReservation.API.csproj", "AirlineReservation.API/"]
COPY ["AirlineReservation.Application/AirlineReservation.Application.csproj", "AirlineReservation.Application/"]
COPY ["AirlineReservation.Domain/AirlineReservation.Domain.csproj", "AirlineReservation.Domain/"]
COPY ["AirlineReservation.Infrastructure/AirlineReservation.Infrastructure.csproj", "AirlineReservation.Infrastructure/"]

# Restaurer les packages NuGet
RUN dotnet restore "AirlineReservation.API/AirlineReservation.API.csproj"

# Copier tout le code source
COPY . .

# Construire l'application
WORKDIR "/src/AirlineReservation.API"
RUN dotnet build "AirlineReservation.API.csproj" -c Release -o /app/build

# Publier l'application
FROM build AS publish
RUN dotnet publish "AirlineReservation.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Utiliser l'image de runtime .NET 9 pour l'exécution
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Copier les fichiers publiés
COPY --from=publish /app/publish .

# Exposer le port 8080 (port par défaut pour ASP.NET Core dans les conteneurs)
EXPOSE 8080

# Définir le point d'entrée
ENTRYPOINT ["dotnet", "AirlineReservation.API.dll"]

