#!/bin/bash

# Script de démarrage Docker pour l'application de réservation de billets d'avion

echo "🐳 Démarrage de l'application avec Docker Compose..."

# Vérifier que Docker est installé
if ! command -v docker &> /dev/null; then
    echo "❌ Docker n'est pas installé. Veuillez l'installer depuis https://www.docker.com/"
    exit 1
fi

# Vérifier que Docker Compose est installé
if ! command -v docker-compose &> /dev/null; then
    echo "❌ Docker Compose n'est pas installé. Veuillez l'installer depuis https://docs.docker.com/compose/"
    exit 1
fi

# Aller au répertoire racine
cd "$(dirname "$0")/.."

# Arrêter les conteneurs existants
echo "🛑 Arrêt des conteneurs existants..."
docker-compose down

# Construire et démarrer les services
echo "🔨 Construction et démarrage des services..."
docker-compose up --build -d

# Attendre que les services soient prêts
echo "⏳ Attente du démarrage des services..."
sleep 10

# Vérifier le statut des services
echo "📊 Statut des services :"
docker-compose ps

echo ""
echo "✅ Application démarrée avec succès !"
echo "🌐 API disponible sur : http://localhost:5000"
echo "📚 Documentation Swagger : http://localhost:5000"
echo "🗄️  Base de données SQL Server : localhost:1433"
echo ""
echo "📋 Commandes utiles :"
echo "  - Voir les logs : docker-compose logs -f"
echo "  - Arrêter l'application : docker-compose down"
echo "  - Redémarrer : docker-compose restart"
echo ""

