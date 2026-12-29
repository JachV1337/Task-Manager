# Task Manager

A task management application built with .NET, designed to organize and manage tasks through a structured application architecture.

## 📌 Project Overview

Task Manager is a software project focused on task management. The solution is organized into separate layers to maintain clean code, separation of concerns, and easier maintainability.

## 🏗️ Project Structure

The solution consists of the following projects:

- **Task_Manager.API** – API layer responsible for exposing application functionality.
- **Task-Manager.Core** – Core application logic and domain layer.
- **Task-Manager.Infrastructure** – Infrastructure layer responsible for external dependencies and implementation details.
- **Task-Manager.Tests** – Project containing automated tests.
- **Task-Manager** – Main application project.

## 🛠️ Technologies

- C#
- .NET
- ASP.NET Core
- Docker
- Git

## 🚀 Getting Started

### Prerequisites

Make sure you have installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/)
- [Git](https://git-scm.com/)
- [Docker](https://www.docker.com/) (optional)

### Installation

1. Clone the repository:

```bash
git clone https://github.com/JachV1337/Task-Manager.git
```

2. Navigate to the project directory:

```bash
cd Task-Manager
```

3. Restore dependencies:

```bash
dotnet restore
```

4. Build the solution:

```bash
dotnet build
```

## Configuration

Before running the application, configure the required User Secrets.

### 1. Initialize User Secrets

In the project directory, run:

```bash
dotnet user-secrets init
```

### 2. Configure required secrets

Set the following secrets:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_CONNECTION_STRING"
dotnet user-secrets set "Jwt:Secret" "YOUR_JWT_SECRET"
```

Replace the placeholder values with your own credentials.

### 3. Verify configuration

To check configured secrets, run:

```bash
dotnet user-secrets list
```

### 4. Install Entity Framework Core tools

Install the EF Core CLI tools:

```bash
dotnet tool install --global dotnet-ef
```

If already installed, update them:

```bash
dotnet tool update --global dotnet-ef
```

### 5. Apply database migrations

Create or update the database using existing migrations:

```bash
dotnet ef database update
```

If migrations are located in a separate project, specify the appropriate project paths:

```bash
dotnet ef database update --project PATH_TO_DATA_PROJECT --startup-project PATH_TO_API_PROJECT
```

### 6. Run the application

```bash
dotnet restore
dotnet build
dotnet run
```

The application should now be running.

### Important

- Never commit real secrets or credentials to the repository.
- User Secrets are stored locally and are not shared through GitHub.
- Each developer must configure their own secrets.
- For production, configure secrets using environment variables or a dedicated secrets manager.

### Running Tests

To execute the automated tests, run:

```bash
dotnet test
```

## 🐳 Docker

The repository includes a `Dockerfile`, allowing the application to be containerized using Docker.

Build the Docker image:

```bash
docker build -t task-manager .
```

## 📁 Repository

[GitHub – Task Manager](https://github.com/JachV1337/Task-Manager)

## 👨‍💻 Author

**JachV1337**

GitHub: [@JachV1337](https://github.com/JachV1337)

---

*This project is developed as a software development project and may evolve with new features and improvements.*
