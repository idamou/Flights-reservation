#!/bin/bash

# Script de démarrage pour l'API de réservation de billets d'avion

echo "🚀 Démarrage de l'API de réservation de billets d'avion..."

# Vérifier que .NET 9 est installé
if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET 9 SDK n'est pas installé. Veuillez l'installer depuis https://dotnet.microsoft.com/download/dotnet/9.0"
    exit 1
fi

# Aller au répertoire de l'API
cd "$(dirname "$0")/../AirlineReservation.API"

# Restaurer les packages si nécessaire
echo "📦 Restauration des packages NuGet..."
dotnet restore

# Construire l'application
echo "🔨 Construction de l'application..."
dotnet build --configuration Release

# Démarrer l'API
echo "🌐 Démarrage de l'API sur http://localhost:5000..."
echo "📚 Documentation Swagger disponible sur http://localhost:5000"
echo "🛑 Appuyez sur Ctrl+C pour arrêter l'API"
echo ""

# Définir les variables d'environnement pour le développement
export ASPNETCORE_ENVIRONMENT=Development
export ASPNETCORE_URLS=http://localhost:5000

# Démarrer l'application
dotnet run --configuration Release

