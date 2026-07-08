# Secure Authentication System - JWT & Role-Based Authorization

This project implements a secure, token-based authentication system using **ASP.NET Core Web API** for the backend and **ASP.NET Core MVC** for the frontend.

## 🏗 Architecture Overview

The application follows a layered architecture:
- **AuthService.API**: A secure Web API that handles user registration, login, password hashing, and JWT generation. It also hosts protected data resources restricted by roles.
- **AuthClient.MVC**: A consumer application that provides a user interface. It manages local sessions using Cookie Authentication while securely passing JWT tokens to the backend API.
- **SQL Server (VIJAY)**: The data layer managed via Entity Framework Core (Code-First).

## 🔄 Authentication Flow

```mermaid
sequenceDiagram
    participant User
    participant MVC as AuthClient.MVC
    participant API as AuthService.API
    participant DB as SQL Server (VIJAY)

    User->>MVC: Access Login Page
    User->>MVC: Submit Credentials
    MVC->>API: POST /api/auth/login
    API->>DB: Validate User & Role
    DB-->>API: User Data
    API-->>MVC: Return JWT Token & Role
    MVC->>MVC: Store JWT in HttpOnly Cookie
    MVC-->>User: Redirect to Dashboard
    
    User->>MVC: Access Admin Panel
    MVC->>API: GET /api/data/admin (with Bearer Token)
    API->>API: Validate JWT & Role (Admin)
    API-->>MVC: Admin Data
    MVC-->>User: Display Admin View
```

## 🛠 Key Components

### 1. JWT Generation (API)
The API uses `SymmetricSecurityKey` with SHA-512 to sign tokens. Each token contains claims for `Name` and `Role`.

### 2. Password Hashing
Passwords are never stored in plain text. We utilize `Microsoft.AspNetCore.Identity.PasswordHasher` to hash and verify passwords during registration and login.

### 3. Secure Token Storage
In the MVC client, once the JWT is received from the API, it is stored as a **Claim** within the local **Cookie Authentication** scheme. This ensures:
- The session is managed securely on the client.
- The token is available whenever the client needs to make a backend API request.

### 4. Role-Based Access Control (RBAC)
- **MVC Level**: Uses `[Authorize(Roles = "Admin")]` to restrict access to the Admin Controller.
- **API Level**: Uses `[Authorize(Roles = "Admin")]` on protected endpoints to ensure that even direct API calls are audited and restricted.

## 🚀 How to Run

1. Ensure SQL Server is running on your machine (Server: **VIJAY**).
2. The database `SecureAuthDb` will be created automatically via EF Migrations.
3. Start the **AuthService.API** project.
4. Start the **AuthClient.MVC** project.
5. Register a new user and select the appropriate role (User or Admin) to test the restrictions.

---
> [!TIP]
> Use the **Admin Panel** link in the navigation bar to see role-based restriction in action. If you log in as a standard "User", this section will be hidden or inaccessible.
