# User Management API

A comprehensive ASP.NET Core Web API for managing users with full CRUD operations.

## Features

- **Create Users** - Add new users to the system
- **Read Users** - Retrieve user information by ID or get all users
- **Update Users** - Modify existing user details
- **Delete Users** - Remove users from the system (soft delete)
- **Validation** - Email uniqueness and model validation
- **Logging** - Comprehensive logging for all operations
- **Swagger UI** - Interactive API documentation

## Project Structure

```
UserManagementApi/
├── Endpoints
│   ├── AuthEndpoints.cs            # Auth related endpoint
│   └── UserEndpoints.cs            # User related endpoints
├── Models/
│   └── User.cs                     # User data model
├── Services/
│   ├── IUserService.cs             # Service interface
│   └── UserService.cs              # Service implementation
├── Program.cs                      # Application configuration
├── UserManagementApi.csproj        # Project file
└── UserManagementApi.http          # HTTP test file
```

## API Endpoints

### Get All Users
```
GET /api/users
```
Returns a list of all active users.

**Response:**
```json
[
  {
    "id": 1,
    "firstName": "John",
    "lastName": "Doe",
    "email": "john@example.com",
    "phoneNumber": "+1-555-0101",
    "department": "Engineering",
    "isActive": true,
    "createdAt": "2026-06-02T10:00:00Z",
    "updatedAt": "2026-06-02T10:00:00Z"
  }
]
```

### Get User by ID
```
GET /api/users/{id}
```
Returns a specific user by their ID.

**Parameters:**
- `id` (integer, required) - User ID

**Response:** User object (200 OK) or error message (404 Not Found)

### Create User
```
POST /api/users
Content-Type: application/json

{
  "firstName": "string",
  "lastName": "string",
  "email": "string",
  "phoneNumber": "string",
  "department": "string"
}
```

**Response:** Created user with assigned ID (201 Created) or validation error (400 Bad Request)

### Update User
```
PUT /api/users/{id}
Content-Type: application/json

{
  "firstName": "string",
  "lastName": "string",
  "email": "string",
  "phoneNumber": "string",
  "department": "string",
  "isActive": true
}
```

**Response:** Updated user object (200 OK) or error message (404 Not Found)

### Delete User
```
DELETE /api/users/{id}
```
Performs a soft delete on the user (sets IsActive to false).

**Response:** No content (204 No Content) or error message (404 Not Found)

### Check User Exists
```
HEAD /api/users/{id}
```
Check if a user exists without retrieving the full object.

**Response:** OK (200) if exists, or Not Found (404) if doesn't exist.

### Demo Login
```
POST /api/auth/login
Content-Type: application/json

{
  "email": "admin",
  "password": "password123"
}
```
This is a demo login credential only to generate a JWT token.
**Response:** OK (200) if the credential is correct, or Unauthorized (401) if not.

### Demo Exception
```
GET /api/exception
```
**Response:** Internal Server Error (500)

## Running the Application

### Prerequisites
- .NET 10.0 SDK or later
- Visual Studio Code or Visual Studio

### Sample appsetting.json file
Add the following appsetting file to your project before running.
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
   "JwtSettings": {
    "Issuer": "YourApiIssuer",
    "Audience": "YourApiAudience",
    "Key": "YOUR_SUPER_SECRET_LONG_KEY_THAT_HAS_AT_LEAST_256_BITS_!!!"
  },
  "AllowedHosts": "*"
}
```

### Steps
1. Navigate to the project directory:
   ```bash
   cd UserManagementApi
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Run the application:
   ```bash
   dotnet run
   ```

4. Access the API:
   - **Swagger UI**: https://localhost:5001
   - **API Base URL**: https://localhost:5001/api/users

## Testing the API

You can test the API endpoints using:

1. **Swagger UI** - Interactive API documentation available at the root URL
2. **REST Client** - Use the provided `UserManagementApi.http` file in VS Code with the REST Client extension
3. **cURL** - Command-line tool
4. **Postman** - API testing tool

### Sample HTTP Requests

See `UserManagementApi.http` file for ready-to-use HTTP requests.

## Data Model

### User
| Property | Type | Required | Description |
|----------|------|----------|-------------|
| id | integer | Auto | Unique identifier |
| firstName | string | Yes | User's first name |
| lastName | string | Yes | User's last name |
| email | string | Yes | User's email (unique) |
| phoneNumber | string | No | User's phone number |
| department | string | No | User's department |
| isActive | boolean | No | Is user active (default: true) |
| createdAt | datetime | Auto | Creation timestamp |
| updatedAt | datetime | Auto | Last update timestamp |

## Storage

Currently, the API uses **in-memory storage** for demonstration purposes. Users are stored in a static list and will be reset when the application restarts.

### Future Enhancements
- Integrate with a database (SQL Server, PostgreSQL, etc.)
- Add Entity Framework Core
- Implement persistence layer
- Add authentication and authorization
- Add data validation attributes
- Add pagination and filtering

## Error Handling

The API provides meaningful error responses:

- **400 Bad Request** - Invalid data or email already in use
- **404 Not Found** - User not found
- **500 Internal Server Error** - Unexpected server error

## Logging

All CRUD operations are logged with appropriate log levels:
- `LogInformation` - Normal operations (GET, POST, PUT, DELETE)
- `LogWarning` - Not found errors

## Built With

- ASP.NET Core 10.0
- C# 12
- Swagger/OpenAPI with Swashbuckle
- Built-in dependency injection

## License

This project is created for educational purposes as part of the Coursera .NET course.
