-- Script d'initialisation de la base de données pour l'application de réservation de billets d'avion

-- Créer la base de données si elle n'existe pas
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'AirlineReservationDb')
BEGIN
    CREATE DATABASE AirlineReservationDb;
END
GO

USE AirlineReservationDb;
GO

-- Les tables seront créées automatiquement par Entity Framework lors du premier démarrage
-- Ce script peut être étendu pour ajouter des données de test

PRINT 'Base de données AirlineReservationDb initialisée avec succès';
GO

