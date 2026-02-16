using System.Text.Json;
using AuthService.DataAccess;
using AuthService.Dto;
using AuthService.Exceptions;
using AuthService.Services;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Authentication Service API",
        Version = "v1"
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Authentication Service API V1");
    });
}

var userDataAccessStrategy = new InMemoryUserDataAccessStrategy();
var passwordHashService = new PasswordHashService(12);
var authenticationService = new AuthenticationService(userDataAccessStrategy, passwordHashService);

app.MapGet("/isRegistered", (string username) =>
    {
        var isRegistered = authenticationService.IsRegistered(username);
        
        return Results.Json(new BooleanResponse(isRegistered));
    })
    .WithName("IsRegistered");

app.MapPost("/register", (UserRequest request, HttpContext context) =>
{
    try
    {
        authenticationService.Register(request.Username, request.Password);
    }
    catch (UserAlreadyExists)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
    }
}).WithName("Register");

app.MapPost("/verify", async (UserRequest request, HttpContext context) =>
{
    try
    {
        var verified = authenticationService.Verify(request.Username, request.Password);

        await context.Response.WriteAsJsonAsync(new BooleanResponse(verified));
    }
    catch (UserNotFoundException)
    {
        context.Response.StatusCode =  StatusCodes.Status404NotFound;
        
        await Task.CompletedTask;
    }
}).WithName("Verify");

app.MapPost("/changePassword", (PasswordChangeRequest request, HttpContext context) =>
{
    try
    {
        authenticationService.ChangePassword(request.Username, request.CurrentPassword, request.NewPassword);
    }
    catch (UserNotFoundException)
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
    }
    catch (AuthenticationFailedException)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
    }
}).WithName("ChangePassword");

app.Run();