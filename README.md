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

- [.NET SDK](https://dotnet.microsoft.com/download)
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
