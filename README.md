# Property Management API

A simple ASP.NET Core Web API to manage **Properties**, **Owners**, and **Tenants**.
This project demonstrates clean API structure using DTOs, validation, and a service layer.

---

## Features

* Property CRUD (Create, Read, Update, Delete)
* Assign tenant to property
* Owner and Tenant creation + listing
* DTO-based request/response (no direct EF exposure)
* Input validation using Data Annotations
* Basic error handling with clear responses
* Entity relationships:

  * Property → Owner (required)
  * Property → Tenant (optional)

---

## Tech Stack

* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* Swagger (API testing)

---

## Project Structure

```
Controllers/
    PropertyController.cs
    OwnerController.cs
    TenantController.cs

DTOs/
    Requests/
    Responses/

Models/
    Property.cs
    Owner.cs
    Tenant.cs

Services/
    PropertyService.cs

Data/
    AppDbContext.cs
```

---

## API Endpoints

### Properties

* `POST /api/properties` → Create property
* `GET /api/properties` → Get all properties
* `GET /api/properties/{id}` → Get property by id
* `PUT /api/properties/{id}` → Update property
* `DELETE /api/properties/{id}` → Delete property
* `PUT /api/properties/{id}/assign-tenant` → Assign tenant

---

### Owners

* `POST /api/owners` → Create owner
* `GET /api/owners` → Get all owners

---

### Tenants

* `POST /api/tenants` → Create tenant
* `GET /api/tenants` → Get all tenants

---

## Example Requests

### Create Owner

```json
{
  "name": "John Doe"
}
```

---

### Create Tenant

```json
{
  "name": "Sarah Lee"
}
```

---

### Create Property

```json
{
  "name": "House A",
  "address": "Wellington",
  "ownerId": 1,
  "tenantId": 1
}
```

---

## Validation

Validation is handled using Data Annotations in DTOs.

Examples:

* Required fields (`[Required]`)
* String length (`[MaxLength]`)
* Valid IDs (`[Range]`)

Invalid requests return structured error responses automatically via `[ApiController]`.

---

## Architecture Overview

Request flow:

```
Client → Controller → Service → Database
           ↓
         DTO validation
```

### Key Design Choices

* **DTOs**
  Prevent exposing database models directly.

* **Service Layer**
  Handles business logic (e.g., checking Owner exists).

* **Entity Relationships**
  Enforced using foreign keys in EF Core.

---

## Getting Started

### 1. Clone repo

```bash
git clone <your-repo-url>
cd PropertyManagementAPI
```

---

### 2. Run database migration

```bash
dotnet ef database update
```

---

### 3. Run the API

```bash
dotnet run
```

---

### 4. Open Swagger

```
https://localhost:<port>/swagger
```

---

## Known Limitations

* No authentication/authorization
* Limited validation rules (basic only)
* Owner and Tenant APIs do not yet support update/delete
* No pagination or filtering

---

## Next Improvements

* Add update/delete for Owner and Tenant
* Add pagination and filtering for properties
* Introduce AutoMapper
* Add global error handling middleware
* Add authentication (JWT)

---

## Author

Ahmad Ridza Mohd Rozlan
