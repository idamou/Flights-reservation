# Airline Ticket Reservation System

A demonstration application built with .NET 9, TypeScript/React, and a Clean Architecture using DDD (Domain-Driven Design) and CQRS (Command Query Responsibility Segregation) principles.

## 🏗️ Architecture

This application follows Clean Architecture principles with the following layers:

### Backend (.NET 9)
- **Domain**: Business entities, value objects, domain events
- **Application**: Use cases, CQRS commands/queries, validations
- **Infrastructure**: Data access, repositories, Entity Framework Core
- **API**: REST controllers, configuration, entry point

### Frontend (TypeScript/React)
- Modern and responsive user interface
- Integration with the backend API
- State management and navigation

## 🚀 Features

- ✈️ Flight search by origin, destination, and date
- 📝 Reservation creation with passenger information
- 📊 Seat availability management
- 📋 Data validation with FluentValidation
- 🎯 Domain events
- 🧪 Comprehensive unit tests

## 🛠️ Technologies Used

### Backend
- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- MediatR (CQRS)
- FluentValidation
- Swagger/OpenAPI
- xUnit, Moq, FluentAssertions (Tests)

### Frontend
- React 18
- TypeScript
- Tailwind CSS
- Vite
- Lucide React (Icons)

### Infrastructure
- SQL Server
- Docker & Docker Compose

## 📋 Prerequisites

### Option 1: Local Development
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js 18+](https://nodejs.org/)
- [SQL Server](https://www.microsoft.com/sql-server/) or SQL Server LocalDB

### Option 2: Docker (Recommended)
- [Docker](https://www.docker.com/)
- [Docker Compose](https://docs.docker.com/compose/)

## 🚀 Installation and Startup

### Option 1: With Docker (Recommended)

1.  **Clone the repository**
    ```bash
    git clone <repository-url>
    cd AirlineReservation
    ```

2.  **Start with Docker Compose**
    ```bash
    # Start only the API and database
    docker-compose up -d
    
    # Or start with the frontend (optional)
    docker-compose --profile frontend up -d
    ```

3.  **Access the application**
    - API: http://localhost:5270
    - Swagger UI: http://localhost:5270
    - Frontend (if started): http://localhost:3000

### Option 2: Local Development

1.  **Clone the repository**
    ```bash
    git clone <repository-url>
    cd AirlineReservation
    ```

2.  **Configure the database**
    - Install SQL Server or SQL Server LocalDB
    - Update the connection string in `appsettings.json`

3.  **Start the Backend**
    ```bash
    # Restore packages
    dotnet restore
    
    # Apply migrations (first time)
    dotnet ef database update --project AirlineReservation.Infrastructure --startup-project AirlineReservation.API
    
    # Start the API
    cd AirlineReservation.API
    dotnet run
    ```

4.  **Start the Frontend**
    ```bash
    cd ../airline-reservation-frontend
    npm install
    npm run dev
    ```

5.  **Access the application**
    - API: http://localhost:5270
    - Frontend: http://localhost:5173

## 🧪 Tests

### Run all tests
```bash
dotnet test
```

### Run tests with coverage
```bash
dotnet test --collect:"XPlat Code Coverage"
```

### Included test types
- Domain unit tests (entities, value objects)
- CQRS handler tests
- Validator tests
- Integration tests (repositories)

## 📊 Project Structure

```
AirlineReservation/
├── AirlineReservation.Domain/          # Domain layer
│   ├── Entities/                       # Business entities
│   ├── ValueObjects/                   # Value objects
│   ├── Events/                         # Domain events
│   └── Enums/                          # Enumerations
├── AirlineReservation.Application/     # Application layer
│   ├── Commands/                       # CQRS commands
│   ├── Queries/                        # CQRS queries
│   ├── DTOs/                          # Data Transfer Objects
│   ├── Interfaces/                     # Interfaces
│   └── Validators/                     # Validators
├── AirlineReservation.Infrastructure/  # Infrastructure layer
│   ├── Data/                          # DbContext, configurations
│   └── Repositories/                   # Repository implementations
├── AirlineReservation.API/            # API layer
│   └── Controllers/                    # REST controllers
├── AirlineReservation.Tests/          # Unit tests
└── airline-reservation-frontend/       # React application
```

## 🔧 Configuration

### Configuration Files

- `appsettings.json`: Configuration for local development
- `appsettings.Docker.json`: Configuration for Docker
- `docker-compose.yml`: Docker Compose services configuration

## 📚 API Documentation

Once the application is started, Swagger documentation is available at:
- http://localhost:5270 (Swagger UI interface)
- http://localhost:5270/swagger/v1/swagger.json (OpenAPI specification)

### Main Endpoints

#### Flights
- `GET /api/flights`: Search for flights
- `GET /api/flights/{id}`: Get a flight by ID

#### Reservations
- `POST /api/reservations`: Create a reservation
- `GET /api/reservations/{reservationNumber}`: Get a reservation
- `DELETE /api/reservations/{id}`: Cancel a reservation

## 🏛️ Architectural Principles

### Domain-Driven Design (DDD)
- **Entities**: Flight, Reservation with business logic
- **Value Objects**: PassengerInfo (immutable)
- **Domain Events**: FlightCreated, ReservationConfirmed, etc.
- **Repositories**: Data access abstraction

### CQRS (Command Query Responsibility Segregation)
- **Commands**: CreateReservation, CancelReservation
- **Queries**: GetFlights, GetReservation
- **Handlers**: Clear separation of responsibilities
- **MediatR**: Mediation between controllers and handlers

### Clean Architecture
- **Framework Independence**: The domain does not depend on any framework
- **Testability**: Each layer can be tested independently
- **Dependency Inversion**: Outer layers depend on inner layers

## 👨‍💻 Author

IDAMOU Othmane
---

**Note**: This application is designed for demonstration and learning purposes. For production use, additional features would be necessary (authentication, authorization, advanced logging, monitoring, etc.).


