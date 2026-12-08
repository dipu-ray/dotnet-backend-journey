# Sales Management System: Project Documentation

**Date:** 8 December 2026  
**Project:** Sales Management System (General Trading Business)  
**Framework:** ASP.NET Core Web API (.NET 10.0)  
**Architecture:** Layered Architecture  
**Database:** Microsoft SQL Server  

> **About this document:** the project facts (technology, structure, endpoints, status, and configuration) come from the project README. Sections marked **Illustrative** or **Typical** explain the concepts with example code and example data. The actual code and column names in the project may differ, so confirm them against the source.

## Table of Contents
- [1. Project Overview](#1-project-overview)
- [2. Work Completed](#2-work-completed)
- [3. Technology Stack](#3-technology-stack)
- [4. Architecture](#4-architecture)
- [5. Design Patterns](#5-design-patterns)
- [6. Project Structure](#6-project-structure)
- [7. Database Design](#7-database-design)
- [8. API Endpoints](#8-api-endpoints)
- [9. Configuration and Execution](#9-configuration-and-execution)
- [10. Testing the API with Swagger](#10-testing-the-api-with-swagger)
- [11. Development Status](#11-development-status)
- [Summary](#summary)

---

## 1. Project Overview

A **web-based Sales Management System** for a **General Trading Business**, built with **ASP.NET Core Web API** and **Microsoft SQL Server**.

The application manages **four core business entities**:

| # | Entity | Purpose |
|---|--------|---------|
| 1 | **Product Management** | Create and manage the products that are sold |
| 2 | **Customer Management** | Store and manage customer information |
| 3 | **Sales Management** | Record the sales transactions |
| 4 | **Sale Details Management** | Record the individual items of each sale |

The project follows a **Layered Architecture** to keep it **maintainable**, **scalable**, and organized by **separation of concerns**.

---

## 2. Work Completed

Today's work covered the **whole backend** of the system, from the solution setup to a tested CRUD API.

| # | Work item | Status |
|---|-----------|--------|
| 1 | Solution and **Layered Architecture** setup | Done |
| 2 | **SQL Server** and **EF Core** configuration | Done |
| 3 | **Database migration** | Done |
| 4 | **Four entity models** | Done |
| 5 | **Repository** and **Unit of Work** implementation | Done |
| 6 | **Business Logic Services** | Done |
| 7 | **API Controllers** | Done |
| 8 | **Dependency Injection** | Done |
| 9 | **Swagger** integration | Done |
| 10 | **CRUD implementation and testing** for all four entities | Done |

---

## 3. Technology Stack

| Technology | Purpose |
|------------|---------|
| **C#** | Programming language |
| **.NET 10.0** | Framework |
| **ASP.NET Core Web API** | Backend development |
| **Entity Framework Core 10** | ORM (object-relational mapper) |
| **SQL Server 2025 Express** | Database |
| **Swagger / OpenAPI** | API documentation and testing |
| **Visual Studio** | IDE |

**Planned frontend:** HTML, CSS, Bootstrap, and JavaScript.

---

## 4. Architecture

### The projects (layers)

| Project | Responsibility |
|---------|----------------|
| **SalesManagement.API** | API **controllers** and HTTP requests |
| **SalesManagement.BLL** | **Business logic** and services |
| **SalesManagement.DAL** | **Database access** and repositories |
| **SalesManagement.Model** | **Entity models** |
| **SalesManagement.UI** | Frontend (**planned**) |

### How the layers are connected

```
Client (browser, Swagger, or the future UI)
        │  HTTP request
        ▼
SalesManagement.API   (controllers)
        │  calls
        ▼
SalesManagement.BLL   (services: business logic)
        │  uses
        ▼
SalesManagement.DAL   (repositories, Unit of Work, DbContext, migrations)
        │  queries
        ▼
SQL Server database   (SalesManagementDB)

SalesManagement.Model (entities) is shared by the layers above.
```

### The path of one request (for example, `GET /api/Products`)

| Step | Layer | What happens |
|------|-------|--------------|
| 1 | **API** | `ProductsController` receives the HTTP request |
| 2 | **BLL** | The controller calls the `ProductService` |
| 3 | **DAL** | The service asks the repository (through the Unit of Work) for the data |
| 4 | **DAL** | The `DbContext` (EF Core) runs the SQL query |
| 5 | **Database** | SQL Server returns the rows |
| 6 | **API** | The data goes back up the layers and is returned as a **JSON** response |

### Why layers?

| Benefit | Explanation |
|---------|-------------|
| **Separation of concerns** | Each layer has one job (HTTP, business rules, or data access) |
| **Maintainability** | A change in one layer does not break the others |
| **Scalability** | A layer can grow or be replaced (for example, a different database) |
| **Testability** | The business logic can be tested without the web or the database |

---

## 5. Design Patterns

The project uses four patterns.

| Pattern | Idea | Benefit |
|---------|------|---------|
| **Layered Architecture** | Split the code into API, BLL, DAL, and Model projects | Clear structure |
| **Generic Repository** | **One** reusable repository class for all entities (`GenericRepository<T>`) | **Less repeated code** |
| **Unit of Work** | Groups several repositories and **saves all changes together** | One **transaction**, consistent data |
| **Dependency Injection** | Classes **receive** their dependencies instead of creating them | **Loose coupling** and easy testing |

### Generic Repository (Illustrative)

```csharp
public interface IGenericRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();
    public async Task<T?> GetByIdAsync(int id)       => await _dbSet.FindAsync(id);
    public async Task AddAsync(T entity)             => await _dbSet.AddAsync(entity);
    public void Update(T entity)                     => _dbSet.Update(entity);
    public void Delete(T entity)                     => _dbSet.Remove(entity);
}
```

### Unit of Work (Illustrative)

```csharp
public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Product>    Products    { get; }
    IGenericRepository<Customer>   Customers   { get; }
    IGenericRepository<Sale>       Sales       { get; }
    IGenericRepository<SaleDetail> SaleDetails { get; }

    Task<int> SaveChangesAsync();         // saves every pending change in one go
}
```

### Service and Controller (Illustrative)

```csharp
// BLL: business logic
public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)       // injected
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
        => await _unitOfWork.Products.GetAllAsync();

    public async Task<Product> CreateAsync(Product product)
    {
        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();
        return product;
    }
}

// API: controller
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)  // injected
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
}
```

### Dependency Injection setup (Illustrative, in `Program.cs`)

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IProductService, ProductService>();
// ...the services of the other entities are registered in the same way
```

---

## 6. Project Structure

```text
SalesManagement/
│
├── SalesManagement.API/
│   └── Controllers/
│
├── SalesManagement.BLL/
│   └── Services/
│
├── SalesManagement.DAL/
│   ├── Data/
│   ├── Repositories/
│   └── Migrations/
│
├── SalesManagement.Model/
│   └── Entities/
│
├── SalesManagement.UI/
│
├── SalesManagement.sln
└── README.md
```

| Folder | Content |
|--------|---------|
| `SalesManagement.API/Controllers` | The API controllers |
| `SalesManagement.BLL/Services` | The business logic services |
| `SalesManagement.DAL/Data` | The database context |
| `SalesManagement.DAL/Repositories` | The repositories (and the Unit of Work) |
| `SalesManagement.DAL/Migrations` | The EF Core migrations |
| `SalesManagement.Model/Entities` | The entity classes |
| `SalesManagement.UI` | The frontend (planned) |

---

## 7. Database Design

| Item | Details |
|------|---------|
| **Database name** | `SalesManagementDB` |
| **Database server** | SQL Server **LocalDB** (a lightweight SQL Server Express mode for development) |

### Tables

| Table | Description |
|-------|-------------|
| **Products** | Product information |
| **Customers** | Customer information |
| **Sales** | Sales transaction information |
| **SaleDetails** | The individual items of a sale |

### Relationships

| Relationship | Type | Meaning |
|--------------|------|---------|
| **Customer → Sales** | One-to-Many | One customer has many sales |
| **Sale → SaleDetails** | One-to-Many | One sale has many sale items |
| **Product → SaleDetails** | One-to-Many | One product appears in many sale items |

```
Customers (1) ────< Sales (1) ────< SaleDetails >──── (1) Products
```

### Typical columns (Illustrative, confirm with the entity classes)

| Table | Typical columns |
|-------|-----------------|
| **Products** | `Id`, `ProductName`, `SalePrice`, `PurchasePrice`, `IsActive` |
| **Customers** | `Id`, `Name`, `Phone`, `Address` |
| **Sales** | `Id`, `CustomerId` (FK), `SaleDate`, `TotalAmount` |
| **SaleDetails** | `Id`, `SaleId` (FK), `ProductId` (FK), `Quantity`, `UnitPrice`, `SubTotal` |

**Status:** the **database creation and the initial migration** were completed successfully with **Entity Framework Core**.

---

## 8. API Endpoints

**Base URL:** `https://localhost:7212`

| Entity | GET | GET by ID | POST | PUT | DELETE |
|--------|-----|-----------|------|-----|--------|
| **Products** | `/api/Products` | `/api/Products/{id}` | `/api/Products` | `/api/Products/{id}` | `/api/Products/{id}` |
| **Customers** | `/api/Customers` | `/api/Customers/{id}` | `/api/Customers` | `/api/Customers/{id}` | `/api/Customers/{id}` |
| **Sales** | `/api/Sales` | `/api/Sales/{id}` | `/api/Sales` | `/api/Sales/{id}` | `/api/Sales/{id}` |
| **SaleDetails** | `/api/SaleDetails` | `/api/SaleDetails/{id}` | `/api/SaleDetails` | `/api/SaleDetails/{id}` | `/api/SaleDetails/{id}` |

| HTTP method | Operation | Typical success response |
|-------------|-----------|--------------------------|
| **GET** | Read (list) | `200 OK` |
| **GET by ID** | Read one | `200 OK`, or `404 Not Found` |
| **POST** | **Create** | `201 Created` (or `200 OK`) |
| **PUT** | **Update** | `204 No Content` (or `200 OK`) |
| **DELETE** | **Delete** | `204 No Content` (or `200 OK`) |

---

## 9. Configuration and Execution

**Step 1.** Open **`SalesManagement.sln`** in Visual Studio.

**Step 2.** Configure the database connection in **`SalesManagement.API/appsettings.json`**:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=SalesManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Step 3.** Set **`SalesManagement.API`** as the **Startup Project**.

**Step 4.** Apply the database migrations in the **Package Manager Console**:

```powershell
Update-Database -Project SalesManagement.DAL -StartupProject SalesManagement.API
```

**Step 5.** Run the application and open Swagger:

```
https://localhost:7212/swagger
```

| Part of the command | Meaning |
|---------------------|---------|
| `-Project SalesManagement.DAL` | The project that **contains the migrations** |
| `-StartupProject SalesManagement.API` | The project that **supplies the configuration** (the connection string) |

---

## 10. Testing the API with Swagger

**Swagger** (OpenAPI) shows every endpoint in the browser, and lets you **try each one**.

### How to test an endpoint

1. Open **`https://localhost:7212/swagger`**.
2. Expand an endpoint (for example `POST /api/Products`).
3. Click **Try it out**.
4. Enter the **request body** (for create and update) or the **ID** (for get by ID and delete).
5. Click **Execute**.
6. Check the **response code** and the **response body**.

### Suggested order for a complete test

The tables are linked, so create the records **in this order**:

| Step | Request | Purpose |
|------|---------|---------|
| 1 | `POST /api/Products` | Create a product |
| 2 | `POST /api/Customers` | Create a customer |
| 3 | `POST /api/Sales` (with the customer's ID) | Create a sale |
| 4 | `POST /api/SaleDetails` (with the sale's ID and the product's ID) | Add an item to the sale |
| 5 | `GET` for each entity | Verify the saved data |
| 6 | `PUT` for each entity | Verify updating |
| 7 | `DELETE` in **reverse order**: SaleDetails, Sales, then Customers and Products | Verify deleting without breaking the relationships |

### Example request bodies (Illustrative, adjust to the real properties)

```json
// POST /api/Products
{ "productName": "T-Shirt", "salePrice": 500, "purchasePrice": 300, "isActive": true }

// POST /api/Customers
{ "name": "Rahim", "phone": "01700000000", "address": "Dhaka" }

// POST /api/Sales
{ "customerId": 1, "saleDate": "2026-12-08T10:00:00", "totalAmount": 1000 }

// POST /api/SaleDetails
{ "saleId": 1, "productId": 1, "quantity": 2, "unitPrice": 500, "subTotal": 1000 }
```

### Test checklist

| Entity | GET | GET by ID | POST | PUT | DELETE |
|--------|-----|-----------|------|-----|--------|
| **Products** | Done | Done | Done | Done | Done |
| **Customers** | Done | Done | Done | Done | Done |
| **Sales** | Done | Done | Done | Done | Done |
| **SaleDetails** | Done | Done | Done | Done | Done |

> **Delete order matters.** A product or a customer that is **used by a sale** cannot be deleted before its **sales and sale details**, because of the **foreign key relationships**.

---

## 11. Development Status

### Completed

- Solution and **Layered Architecture** setup
- **SQL Server** and **EF Core** configuration
- **Database migration**
- **Four entity models**
- **Repository** and **Unit of Work** implementation
- **Business Logic Services**
- **API Controllers**
- **Dependency Injection**
- **Swagger** integration
- **CRUD** implementation and testing for all four entities

### Pending

- **Frontend development**
- **Frontend and backend API integration**
- **Final end-to-end testing**

```
Backend:   ████████████████████  Done
Frontend:  ░░░░░░░░░░░░░░░░░░░░  Pending
Integration and final testing:  Pending
```

---

## Summary

- The **Sales Management System** is an **ASP.NET Core Web API** (.NET 10.0) with **EF Core 10** and **SQL Server**, built with a **Layered Architecture**: **API**, **BLL**, **DAL**, **Model**, and a planned **UI**.
- It uses the **Generic Repository**, **Unit of Work**, and **Dependency Injection** patterns.
- The database `SalesManagementDB` has four tables, **Products**, **Customers**, **Sales**, and **SaleDetails**, with the relationships **Customer → Sales**, **Sale → SaleDetails**, and **Product → SaleDetails**. The migration was applied successfully.
- The API offers **full CRUD** (`GET`, `GET by ID`, `POST`, `PUT`, `DELETE`) for all four entities, and everything was **tested through Swagger**.
- **Backend: complete.** **Pending:** the **frontend**, the **frontend and backend integration**, and the **final end-to-end testing**.