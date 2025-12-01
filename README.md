# Secure Order Management API (ASP.NET Core + Identity + JWT + SQL Server + EF Core)

This project is a **Secure Order Management Web API** built using:

- **ASP.NET Core 8 Web API**
- **Entity Framework Core**
- **SQL Server**
- **ASP.NET Identity**
- **JWT Authentication**
- **Postman** for API testing

Users must **register and log in** to get a JWT token, and only authenticated users can perform **CRUD operations** on orders (Product Name, Quantity, Unit Price, Total Amount).

---

## 📌 Features

### 🔐 Authentication
- User Registration
- User Login
- JWT Token Generation
- Password hashing & validation using ASP.NET Identity

### 📦 Order Management (SECURED)
Authenticated users can:
- Create Order  
- Get All Orders  
- Get Order by Id  
- Update Order  
- Delete Order  

Each user can access **only their own orders**.

### 🗃 Database
- SQL Server  
- Identity tables (`AspNetUsers`, `AspNetRoles`, etc.)
- Orders table created with EF Core Migrations  

---

# 🚀 Getting Started

## 1️⃣ Clone the Repository

```bash
git clone https://github.com/<your-username>/SecureOrderAPI.git
cd SecureOrderAPI
```

## Setup Database (SQL Server)

Make sure SQL Server is installed.
Update your connection string in *appsettings.json*:

```
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=SecureOrderDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

## Apply EF Core Migrations

Install EF tools locally (recommended):

```bash
dotnet new tool-manifest
dotnet tool install dotnet-ef --version 8.0.0
```

Run migrations:

```bash
dotnet tool run dotnet-ef migrations add InitialCreate
dotnet tool run dotnet-ef database update
```

This creates:
- Identity tables
- Orders table

## Run the Application

```bash
dotnet run
```

Default URL (may vary):

```
http://localhost:5145
```

Swagger UI:

```
http://localhost:5145/swagger
```

## Testing Using Postman
1. Fetch Token (Register)
```bash
POST http://localhost:5145/api/auth/register
```
Body:
```json
{
  "userName": "student1",
  "email": "student1@example.com",
  "password": "Test@1234"
}
```

Response includes:
```json
{
  "token": "<jwt-token>"
}
```

2. Login (Get JWT)
```bash
POST http://localhost:5145/api/auth/login
```

Body:
```json

{
  "userNameOrEmail": "student1",
  "password": "Test@1234"
}
```

Response:
```json

{
  "token": "<jwt-token>"
}
```

3. Unauthorized Access Test
```
GET http://localhost:5145/api/orders
```

Without Authorization header → You should get:

401 Unauthorized

4. Authorized CRUD with JWT
✔ Add Token in Postman:

Authorization → Bearer Token:
```php-template
Bearer <your-token>
```

Create Order
```
POST http://localhost:5145/api/orders
```

Body:
```json
{
  "productName": "Laptop",
  "quantity": 2,
  "unitPrice": 55000
}
```

Get All Orders
```
GET http://localhost:5145/api/orders
```

Get Order by Id
```
GET http://localhost:5145/api/orders/1
```

Update Order
```
PUT http://localhost:5145/api/orders/1
```


Body:
```json

{
  "productName": "Laptop Pro",
  "quantity": 1,
  "unitPrice": 70000
}
```

Delete Order
```
DELETE http://localhost:5145/api/orders/1
```

## Technology Stack

- ASP.NET Core 8

- Entity Framework Core

- SQL Server

- Identity Framework

- JWT Authentication

- Postman

- Swagger
