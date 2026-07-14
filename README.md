# 🏗️ builderPRO — Enterprise Construction & Real Estate ERP API

[![.NET 10.0](https://img.shields.io/badge/.NET-10.0-blueviolet.svg?style=for-the-badge&logo=.net)](https://dotnet.microsoft.com/download)
[![Docker](https://img.shields.io/badge/docker-%230db7ed.svg?style=for-the-badge&logo=docker&logoColor=white)](https://www.docker.com/)
[![Render](https://img.shields.io/badge/Render-%2346E3B7.svg?style=for-the-badge&logo=render&logoColor=white)](https://render.com)
[![Clean Architecture](https://img.shields.io/badge/Architecture-Clean/Onion-green.svg?style=for-the-badge)](#-clean-onion-architecture)

**builderPRO** is an enterprise-grade Construction and Real Estate ERP (Enterprise Resource Planning) Backend API built using **ASP.NET Core 10.0**. It serves as a unified system to manage multi-site construction progress, logistics, inventory transactions, labor operations, dynamic payroll, client bookings, and financial analytics.

---

## 🏛️ Clean (Onion) Architecture

The backend is architected following the **Clean Architecture / Onion Architecture** pattern. This ensures strict separation of concerns, testability, and independence from external databases, frameworks, or UI layers.

```mermaid
graph TD
    API[BuilderManagementSystem.API] --> Application[BuilderManagementSystem.Application]
    Infrastructure[BuilderManagementSystem.Infrastructure] --> Application
    Infrastructure --> Domain[BuilderManagementSystem.Domain]
    Application --> Domain
    
    style Domain fill:#ffcc99,stroke:#e97834,stroke-width:2px
    style Application fill:#ffedcc,stroke:#ffb84d,stroke-width:1px
    style Infrastructure fill:#e6f2ff,stroke:#66b2ff,stroke-width:1px
    style API fill:#e2f0d9,stroke:#70ad47,stroke-width:1px
```

### 📂 Directory & Project Structure

- **`BuilderManagementSystem.Domain` (Core Layer):** Contains pure business entities, enumerations, and value objects (e.g., `Project`, `Site`, `Worker`, `Booking`). It has zero dependencies on databases, packages, or other projects.
- **`BuilderManagementSystem.Application` (Use Case Layer):** Defines Data Transfer Objects (DTOs), business rules, service interfaces, and Repository contracts (`Interfaces`). It coordinates app logic independently of database implementations.
- **`BuilderManagementSystem.Infrastructure` (Data/Services Layer):** Holds database context (`ApplicationDbContext`), Migrations, concrete repository implementations (using Entity Framework Core), token signing service (JWT), and local/cloud storage implementations.
- **`BuilderManagementSystem.API` (Presentation Layer):** Exposes JSON endpoints via ASP.NET Web API controllers. Configures CORS, Dependency Injection (DI) registry, JWT Bearer Authentication middleware, and Swagger/OpenAPI documentation.

---

## 🚀 Key Modules & Capabilities

### 👷 1. Labor, Attendance & Dynamic Payroll
- Register laborers/workers and map them to sub-contractors.
- Log site-specific daily attendance (`Present`, `Absent`, `Half-Day`).
- **Dynamic Wage Calculator:** Compute historical wages for specific date ranges using stored attendance records and daily wage contracts.

### 📦 2. Material & Supply Chain Management
- Real-time stock tracking for construction materials.
- Low-stock trigger notifications (`minimumStockLevel`).
- Track purchase orders, supplier logs, and transaction history (inflow/outflow of resources).

### 🏠 3. Real Estate Booking & Installments
- Flat inventories management (by Project, BHK type, Floor, Area, and Status).
- Streamlined client registration and flat booking flow.
- Process installment payments, calculate pending/total paid metrics, and generate transaction receipts.

### 📊 4. Financial & Administrative Dashboard
- Multi-project operational reporting.
- Aggregated financial data: Total active projects, total labor count, expenses summary, total booking revenue, and net profit/loss.

### 🔒 5. Document & File Management
- Centralized file logging associated with multiple business entities (e.g., identity verification documents for clients, contractor agreements, blueprint PDFs).
- Integrated physical/cloud upload pipeline.

---

## 🛠️ Technology Stack

- **Framework:** ASP.NET Core Web API (.NET 10.0)
- **Database Access:** Entity Framework Core 10.0 (Code-First)
- **Database Engine:** Microsoft SQL Server / Azure SQL
- **Authentication:** JWT (JSON Web Tokens) Bearer Authentication with secure claims validation
- **Documentation:** Swagger/OpenAPI
- **Containerization:** Docker (Multi-stage build context)

---

## 📡 API Endpoints Catalog

Below is a catalog of the core RESTful routes exposed by the API:

| Module | Method | Endpoint | Description | Auth Required |
| :--- | :---: | :--- | :--- | :---: |
| **Auth** | `POST` | `/api/auth/login` | Authenticate user and obtain JWT token | No |
| **Projects** | `GET` | `/api/projects` | Get all active construction projects | Yes |
| | `POST` | `/api/projects` | Create a new project | Yes (Admin/Site Manager) |
| **Sites** | `GET` | `/api/sites/project/{id}` | Get all active sites for a project | Yes |
| | `POST` | `/api/sites/progress` | Update construction completion % | Yes |
| **Labour** | `POST` | `/api/labour/attendance` | Log daily worker attendance | Yes |
| | `GET` | `/api/labour/wages/{id}` | Dynamic wage calculator for date range | Yes |
| **Bookings** | `POST` | `/api/bookings/book` | Book a flat for a client | Yes |
| | `GET` | `/api/bookings/receipt/{id}/pdf` | Generate PDF payment receipt | Yes |
| **Materials** | `GET` | `/api/materials/low-stock` | Get low stock materials alert list | Yes |
| **Documents** | `POST` | `/api/documents/upload` | Upload and link documents to entities | Yes |

---

## 🐳 Running Locally & Dockerization

### 1. Run via Docker (Recommended)
This API is fully containerized. To build and run the server using Docker:
```bash
# Build the Docker image
docker build -t builderpro-api .

# Run the container (maps to container port 8080)
docker run -d -p 8080:8080 --name builderpro-api -e PORT=8080 builderpro-api
```

### 2. Run via .NET CLI
```bash
cd BuilderManagementSystem.API
dotnet run
```

---

## ☁️ Deploying to Render (or Azure/AWS)

Because the project binds to a dynamic port via environment variables, it is ready for immediate deployment to **Render** or similar PAAS providers:

1. Create a new **Web Service** on Render.
2. Link this repository.
3. Select **Docker** as the environment runtime.
4. Set the following environment variables:
   - `PORT`: `8080` (Render will bind incoming traffic to this port).
   - `ConnectionStrings__DefaultConnection`: Your live SQL Server Database Connection String.
   - `JwtSettings__Key`: Secure cryptographic key (minimum 64 characters) to encrypt/decrypt session tokens.
   - `JwtSettings__Issuer`: Your web API domain.
   - `JwtSettings__Audience`: Your client dashboard domain.
