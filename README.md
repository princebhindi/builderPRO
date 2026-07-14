# builderPRO - Backend API

This repository contains the backend API services for the **BuilderPro Construction Management System**. Built using ASP.NET Core 10.0 and Entity Framework Core.

## 🚀 Getting Started

### Prerequisites
- .NET 10.0 SDK
- Docker (Optional)

### Run via Docker Local Build
To build and run the API container locally:
```bash
docker build -t builderpro-api .
docker run -d -p 8080:8080 --name builderpro-api -e PORT=8080 builderpro-api
```

### Deployment to Render
1. Create a new **Web Service** on Render.
2. Link this GitHub repository.
3. Choose **Docker** as the runtime.
4. Set the environment variable `PORT` to specify the port (ASP.NET Core will bind to it automatically).
5. Specify your database connection string using the environment variable:
   `ConnectionStrings__DefaultConnection` (value of your live SQL Server connection string).
