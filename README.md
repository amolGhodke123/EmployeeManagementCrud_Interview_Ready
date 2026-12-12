# Employee Management API (single-project interview version)

This is the uploaded CRUD + JWT project reorganized into ONE ASP.NET Core Web API project. The class-library projects and project references have been removed. Related code is kept in folders inside the API project. CRUD, ADO.NET stored-procedure calls, registration/login, password hashing and JWT protection are retained.

## Folder structure

- Controllers: AuthController, EmployeeController
- Business: service interface and implementation
- Data: repository interfaces and ADO.NET implementations
- Models: entities and request/response DTOs
- Utilities: password hashing
- Program.cs: dependency injection and JWT authentication

## Run

1. Open `EmployeeManagement.csproj` in Visual Studio (or open this folder).
2. Update `ConnectionStrings:DefaultConnection` in `appsettings.json`.
3. Replace `Jwt:Key` with a private random secret of at least 32 UTF-8 bytes. For real deployments use User Secrets/environment variables, not source control.
4. Ensure SQL Server database and stored procedures listed below exist.
5. Run the project. Development OpenAPI document is available at `/openapi/v1.json` when enabled.

The launch profile uses `https://localhost:7296` and `http://localhost:5201`.

## API endpoints

| Method | URL | Auth |
|---|---|---|
| POST | `/api/auth/register` | Anonymous |
| POST | `/api/auth/login` | Anonymous |
| GET | `/api/employee` | Bearer token |
| GET | `/api/employee/{id}` | Bearer token |
| POST | `/api/employee` | Bearer token |
| PUT | `/api/employee/{id}` | Bearer token |
| DELETE | `/api/employee/{id}` | Bearer token |

After login, copy `token` from the response. In Postman choose Authorization > Bearer Token and paste it before calling employee endpoints.

## Stored procedure contracts required by the existing repository code

- `sp_GetEmployees`: returns EmployeeId, Name, Email, Department, Salary.
- `sp_GetEmployeeById`: accepts `@EmployeeId`; returns those same columns.
- `sp_InsertEmployee`: accepts `@Name`, `@Email`, `@Department`, `@Salary`; returns new identity as a scalar (`SELECT CAST(SCOPE_IDENTITY() AS INT)`).
- `sp_UpdateEmployee`: accepts `@EmployeeId`, `@Name`, `@Email`, `@Department`, `@Salary`; returns affected row count as scalar.
- `sp_DeleteEmployee`: accepts `@EmployeeId`; returns affected row count as scalar.
- `sp_GetUserByEmail`: accepts `@Email`; returns UserId, Name, Email, PasswordHash, Role.
- `sp_InsertUser`: accepts `@Name`, `@Email`, `@PasswordHash`; returns new UserId as scalar. Set database default Role to `Employee`; public registration does not accept a role.

SQL scripts were not included in the uploaded ZIP, so the stored procedure definitions cannot be supplied as if they were part of your original project. Ensure your database procedures match these contracts.

## Postman quick test

1. `POST https://localhost:7296/api/auth/register` with JSON: `{ "name":"Amol", "email":"amol@example.com", "password":"Pass@12345" }`
2. `POST https://localhost:7296/api/auth/login` with JSON: `{ "email":"amol@example.com", "password":"Pass@12345" }`
3. Copy the returned token.
4. For employee CRUD requests, set Authorization type to Bearer Token and paste the token.
5. Test `GET /api/employee`, `GET /api/employee/1`, `POST /api/employee`, `PUT /api/employee/1`, `DELETE /api/employee/1`.

For POST/PUT employee JSON use: `{ "name":"Rahul", "email":"rahul@example.com", "department":"IT", "salary":50000 }`.

## Note

This ZIP is a structural consolidation of the uploaded code, not a redesign of its business logic. The source ZIP did not include SQL scripts. Build and run it in your local .NET 10 environment after configuring SQL Server.
