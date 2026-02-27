using FluentValidation;
using backend_user.Api.Endpoints;
using backend_user.Api.Middleware;
using backend_user.Api.Validators;
using backend_user.Application.Services;
using backend_user.Domain.Repositories;
using backend_user.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ──────────────────────────────────────────────
// CORS: permite solicitudes del frontend Angular
// ──────────────────────────────────────────────
const string CorsPolicyName = "AllowAngularFrontend";

builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicyName, policy =>
    {
        // Orígenes permitidos: ajusta o agrega los que necesites
        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>()
            ?? ["http://localhost:4200", "https://localhost:4200"];

        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // quita esta línea si no usas cookies/auth de sesión
    });
});

// Capas: Domain (sin DI), Application, Infrastructure, Api
// Singleton para el repositorio en memoria para que persista entre requests
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserRequestValidator>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Users API",
        Version = "v1",
        Description = "API CRUD de usuarios con arquitectura hexagonal. Persistencia en memoria."
    });
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

// ⚠️  CORS debe ir ANTES de UseRouting / MapEndpoints
app.UseCors(CorsPolicyName);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Users API v1");
    });
}

app.UseHttpsRedirection();

app.MapUserEndpoints();

app.Run();
