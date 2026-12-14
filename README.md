# Investment Broker API | ASP.NET Core

RESTful API developed with **C# and ASP.NET Core**, simulating the core operations of an investment broker platform.

The project focuses on backend development, entity modeling, data persistence, authentication, authorization, and separation of responsibilities through a layered architecture.

## Technologies

- **C#**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **ASP.NET Core Identity**
- **JWT Bearer Authentication**
- **SQL Server** 

## Features

- User registration and authentication.
- Secure authentication using JWT Bearer tokens.
- Stock management and data retrieval.
- Comments associated with individual stocks.
- Portfolio management.
- User-stock relationships through an intermediate entity.
- Data persistence using Entity Framework Core.

## Architecture

The application follows a layered architecture, separating responsibilities across different components.

```text
Controllers
     |
     v
  Services
     |
     v
Repositories
     |
     v
    DAL
     |
     v
  Database
```

**Mappers** are used to transform objects between layers, facilitating communication and maintaining separation between application models and data transfer objects.

## Object Management

The application uses **DTOs (Data Transfer Objects)** to control the data exchanged between the API and its clients.

This approach avoids exposing persistence entities directly and allows each layer to work with the appropriate object representation.

## Design Patterns & Principles

- **Repository Pattern:** abstracts data access operations and separates persistence logic from business logic.
- **Dependency Injection:** promotes loose coupling and facilitates dependency management across application components.

## Authentication & Authorization

- **ASP.NET Core Identity:** handles user management and authentication-related operations.
- **JWT Bearer:** provides token-based authentication, allowing protected endpoints to validate incoming requests.

## Project Purpose

This project was developed as a practical exercise to strengthen backend development skills using the ASP.NET Core ecosystem, applying concepts of object-oriented programming, layered architecture, relational data modeling, and API security.
