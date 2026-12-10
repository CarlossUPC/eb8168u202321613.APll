# UrbanFood Platform API

## Overview

UrbanFood Platform API is a RESTful backend application
designed to manage riders and delivery assignments.

The application supports rider registration, rider
retrieval, and delivery registration for available riders,
while enforcing the corresponding business rules.

## Features

- Rider registration and retrieval.
- Unique vehicle plate validation.
- Delivery zone validation.
- Delivery assignment to available riders.
- Customer validation.
- Active delivery uniqueness per customer.
- Automatic delivery scheduling.
- Automatic creation and update auditing.
- Database initialization and customer seeding.
- REST API documentation with OpenAPI and Scalar.

## Technologies

- C#
- .NET 10
- ASP.NET Core
- Entity Framework Core
- MySQL
- Scalar
- OpenAPI
- Humanizer
- EntityFrameworkCore.CreatedUpdatedDate

## Architecture

The application follows Domain-Driven Design,
CQRS and Layered Architecture principles.

### Bounded Contexts

- Logistics: manages riders.
- Operations: manages customers and deliveries.
- Shared: provides common infrastructure components.

Communication between Logistics and Operations
is implemented through an Anti-Corruption Layer.

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | /api/v1/riders | Register a rider |
| GET | /api/v1/riders/{id} | Retrieve a rider |
| POST | /api/v1/riders/{riderId}/deliveries | Register a delivery |

## Database

The application uses the MySQL schema `urbanfood`.

The database and its tables are initialized automatically
when the application starts with an empty database.

Initial customer records are inserted through
Entity Framework Core database seeding.

## Getting Started

### Prerequisites

- .NET 10 SDK
- MySQL Server
- JetBrains Rider or another compatible IDE

### Database Configuration

Open a terminal in the project directory containing
the `.csproj` file.

If a UserSecretsId is not configured, initialize it:

```powershell
dotnet user-secrets init
```

Configure the local database connection:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=3306;Database=urbanfood;User=root;Password=YOUR_PASSWORD"
```

Replace YOUR_PASSWORD with your local MySQL password.

Do not commit database credentials.

### Build and Run

```powershell
dotnet restore
dotnet build
dotnet run --launch-profile http
```

Run the application using the Development environment.

### API Documentation

Open Scalar using the application URL:

http://localhost:5047/scalar/v1

OpenAPI document:

http://localhost:5047/openapi/v1.json

Adjust the port if a different launch configuration
is used.

## Academic Context

This project is a practice solution based on the
UrbanFood final examination case for the Web
Applications course.

The original exercise has been adapted to .NET 10.

## Author

- Name: Carlos Augusto Paredes Chavez
- Student Code: u202321613
- NRC: 8168
- Course: Aplicaciones Web