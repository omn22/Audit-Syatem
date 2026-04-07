# Audit System

## Description

The Audit System is a robust application designed to meticulously record and track significant events and user actions within an application. Its primary function is to maintain a comprehensive log of "who did what, and when they did it," providing an invaluable resource for security, compliance, and operational analysis. This system is built using .NET 8.0 and leverages a clean, layered architecture to ensure maintainability and scalability.

## Features

*   **User Management**: Provides functionalities for managing user accounts.
*   **Course Management**: Allows for the creation, modification, and retrieval of course information.
*   **Enrollment Management**: Handles the process of users enrolling in courses.
*   **Comprehensive Audit Logging**: Automatically records key actions, such as course enrollments, including the user, action performed, entity involved, and a timestamp.
*   **API-driven**: Exposes a set of RESTful APIs for interaction, documented with Swagger/OpenAPI.
*   **Event-Driven Architecture**: Utilizes MediatR for command and event dispatching, promoting a decoupled and extensible design.

## Architecture

The project follows a layered architecture, typical for .NET applications, separating concerns into distinct projects:

*   **AuditSystem.Api**: The entry point of the application, hosting the Web API controllers and configuring the application services.
*   **AuditSystem.Application**: Contains application-specific logic, including commands, command handlers, events, and interfaces for services. It orchestrates the business operations.
*   **AuditSystem.Domain**: Defines the core business entities (e.g., `User`, `Course`, `Enrollment`, `AuditLog`), value objects, and domain events.
*   **AuditSystem.Infrastructure**: Implements the interfaces defined in the Application layer, providing concrete implementations for data access (using Entity Framework Core) and external services (like the `EventDispatcher`).

## Technologies Used

*   **.NET 8.0**: The framework for building the application.
*   **ASP.NET Core**: For building the Web API.
*   **Entity Framework Core**: An object-relational mapper (ORM) for database interaction.
*   **SQL Server**: The relational database management system used for data storage.
*   **MediatR**: A library for implementing the Mediator pattern, facilitating command and event handling.
*   **Swagger/OpenAPI**: For API documentation and testing.

## Setup and Installation

To set up and run the Audit System locally, follow these steps:

### Prerequisites

*   .NET 8.0 SDK
*   SQL Server (LocalDB, Express, or a full instance)

### Database Configuration

1.  Open `appsettings.json` in the `AuditSystem.Api` project.
2.  Update the `DefaultConnection` connection string to point to your SQL Server instance. The current connection string is:
    ```json
    "DefaultConnection": "Server=.;Database=AuditSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
    ```
    Ensure `AuditSystemDb` is created or will be created by migrations.

### Running Migrations

Navigate to the `AuditSystem.Infrastructure` directory in your terminal and run the following commands to apply database migrations:

```bash
dotnet ef database update
```

### Running the Application

Navigate to the `AuditSystem.Api` directory in your terminal and run the application:

```bash
dotnet run
```

The application will typically run on `https://localhost:7000` (or a similar port). Swagger UI will be available at `https://localhost:7000/swagger`.

## API Endpoints

The system exposes several API endpoints for managing users, courses, and enrollments. You can explore these endpoints and their functionalities via the Swagger UI at `/swagger` once the application is running.

### Key Controllers:

*   **UsersController**: Manages user-related operations.
*   **CourseController**: Handles course creation and retrieval.
*   **EnrollmentController**: Facilitates user enrollment in courses.

## Audit Logging Mechanism

The core audit logging functionality is implemented through an event-driven approach:

1.  **Event Dispatching**: When a significant action occurs (e.g., a user enrolls in a course), an event is dispatched (e.g., `EnrollmentCreatedEvent`).
2.  **Event Handling**: The `EventDispatcher` service intercepts these events.
3.  **Audit Log Creation**: For specific events, the `EventDispatcher` creates an `AuditLog` entry, capturing details such as:
    *   `UserId`: The ID of the user who performed the action.
    *   `Action`: A description of the action (e.g., "Enroll Course").
    *   `EntityName`: The name of the entity affected (e.g., "Course").
    *   `EntityId`: The ID of the affected entity.
    *   `CreatedAt`: The timestamp of the action.
    *   `Metadata`: Serialized event data for additional context.

These audit logs are stored in the `AuditLogs` table in the database, providing a historical record of activities.

## Contributing

Contributions are welcome! Please feel free to fork the repository, make your changes, and submit a pull request.

## License

This project is licensed under the MIT License. See the `LICENSE` file for details. (Note: A `LICENSE` file was not provided in the archive, this is a placeholder.)"))
