using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using UserManagementApi.Middleware;
using UserManagementApi.Models;
using UserManagementApi.Services;
using UserManagementApi.Endpoints; 

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "User Management API",
        Version = "v1",
        Description = "API for managing users with CRUD operations",
        Contact = new()
        {
            Name = "API Support",
            Email = "support@example.com"
        }
    });
});

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(secretKey),
        ClockSkew = TimeSpan.Zero // Removes the default 5-minute grace period for expiration
    };
});

builder.Services.AddAuthorization();
builder.Services.AddLogging();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<HttpLoggingMiddleware>();


// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API v1");
        options.RoutePrefix = string.Empty; // Serve Swagger UI at the root
    });
}

app.UseHttpsRedirection();

// Map minimal API endpoints
var usersGroup = app.MapGroup("/api/users")
    .RequireAuthorization()
    .WithName("Users");

// GET all users
usersGroup.MapGet("/", GetAllUsers)
    .WithName("GetAllUsers")
    .WithDescription("Get all active users")
    .Produces<IEnumerable<User>>(StatusCodes.Status200OK);

// GET user by ID
usersGroup.MapGet("/{id}", GetUserById)
    .WithName("GetUserById")
    .WithDescription("Get a user by ID")
    .Produces<User>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound);

// POST create user
usersGroup.MapPost("/", CreateUser)
    .WithName("CreateUser")
    .WithDescription("Create a new user")
    .Produces<User>(StatusCodes.Status201Created)
    .Produces(StatusCodes.Status400BadRequest);

// PUT update user
usersGroup.MapPut("/{id}", UpdateUser)
    .WithName("UpdateUser")
    .WithDescription("Update an existing user")
    .Produces<User>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound)
    .Produces(StatusCodes.Status400BadRequest);

// DELETE user
usersGroup.MapDelete("/{id}", DeleteUser)
    .WithName("DeleteUser")
    .WithDescription("Delete a user")
    .Produces(StatusCodes.Status204NoContent)
    .Produces(StatusCodes.Status404NotFound);


app.MapGet("/api/Exception", () =>
{
    throw new Exception("Test Exception");
})
.WithName("TestException")
.WithDescription("Test Exception");

app.MapAuthEndpoints();


app.Run();

// Minimal API Handlers
async Task<IResult> GetAllUsers(IUserService userService, ILogger<Program> logger)
{
    logger.LogInformation("Getting all users");
    var users = await userService.GetAllUsersAsync();
    return Results.Ok(users);
}

async Task<IResult> GetUserById(int id, IUserService userService, ILogger<Program> logger)
{
    logger.LogInformation("Getting user with ID: {UserId}", id);
    var user = await userService.GetUserByIdAsync(id);
    if (user == null)
    {
        logger.LogWarning("User with ID {UserId} not found", id);
        return Results.NotFound(new { message = $"User with ID {id} not found" });
    }
    return Results.Ok(user);
}

async Task<IResult> CreateUser(User user, IUserService userService, ILogger<Program> logger)
{
    if (string.IsNullOrWhiteSpace(user.FirstName) || string.IsNullOrWhiteSpace(user.LastName) || string.IsNullOrWhiteSpace(user.Email))
    {
        return Results.BadRequest(new { message = "FirstName, LastName, and Email are required" });
    }

    logger.LogInformation("Creating new user: {Email}", user.Email);

    var existingUser = await userService.GetUserByEmailAsync(user.Email);
    if (existingUser != null)
    {
        logger.LogWarning("User with email {Email} already exists", user.Email);
        return Results.Conflict(new { message = "Email already in use" });
    }

    var createdUser = await userService.CreateUserAsync(user);
    logger.LogInformation("User created successfully with ID: {UserId}", createdUser.Id);

    return Results.CreatedAtRoute("GetUserById", new { id = createdUser.Id }, createdUser);
}

async Task<IResult> UpdateUser(int id, User user, IUserService userService, ILogger<Program> logger)
{
    if (string.IsNullOrWhiteSpace(user.FirstName) || string.IsNullOrWhiteSpace(user.LastName) || string.IsNullOrWhiteSpace(user.Email))
    {
        return Results.BadRequest(new { message = "FirstName, LastName, and Email are required" });
    }

    logger.LogInformation("Updating user with ID: {UserId}", id);

    var updatedUser = await userService.UpdateUserAsync(id, user);
    if (updatedUser == null)
    {
        logger.LogWarning("User with ID {UserId} not found for update", id);
        return Results.NotFound(new { message = $"User with ID {id} not found" });
    }

    logger.LogInformation("User with ID {UserId} updated successfully", id);
    return Results.Ok(updatedUser);
}

async Task<IResult> DeleteUser(int id, IUserService userService, ILogger<Program> logger)
{
    logger.LogInformation("Deleting user with ID: {UserId}", id);

    var result = await userService.DeleteUserAsync(id);
    if (!result)
    {
        logger.LogWarning("User with ID {UserId} not found for deletion", id);
        return Results.NotFound(new { message = $"User with ID {id} not found" });
    }

    logger.LogInformation("User with ID {UserId} deleted successfully", id);
    return Results.NoContent();
}
