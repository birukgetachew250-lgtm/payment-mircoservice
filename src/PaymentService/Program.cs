using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using FluentValidation.AspNetCore;
using OpenTelemetry.Trace;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using OpenTelemetry.Resources;
using PaymentService.Data;
using PaymentService.Repositories;
using PaymentService.Services;
using PaymentService.Grpc;
using PaymentService.Middleware;
using PaymentService.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// Enhanced Serilog bootstrap with structured logging
builder.Host.UseSerilog((ctx, lc) => lc
    .WriteTo.Console()
    .WriteTo.File("logs/payment-service-.log", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .ReadFrom.Configuration(ctx.Configuration));

// Configuration
var configuration = builder.Configuration;

// Database - Oracle (connection string from env or config)
var conn = configuration.GetConnectionString("OracleConnection");
if (string.IsNullOrEmpty(conn))
    throw new InvalidOperationException("Oracle connection string must be set in configuration or environment.");

builder.Services.AddDbContext<PaymentDbContext>(opt =>
    opt.UseOracle(conn));

// Authentication - JWT
var jwtSection = configuration.GetSection("Jwt");
var jwtKey = jwtSection.GetValue<string>("Key") ?? Environment.GetEnvironmentVariable("JWT_KEY");
if (string.IsNullOrEmpty(jwtKey))
    throw new InvalidOperationException("JWT Key must be provided via config or JWT_KEY env var.");

var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = true;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtSection.GetValue<string>("Issuer"),
        ValidateAudience = true,
        ValidAudience = jwtSection.GetValue<string>("Audience"),
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = key,
        ValidateLifetime = true
    };
});

// gRPC and controllers
builder.Services.AddGrpc();
builder.Services.AddControllers().AddFluentValidation();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// App services and DI
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IPaymentService, PaymentDomainService>();

// (OpenTelemetry) - removed complex registration to avoid dependency/extension method issues in this minimal build.
// You can re-add detailed OpenTelemetry setup (AddOpenTelemetryTracing) once the matching package versions are confirmed.

// Enhanced Health checks with custom DB check
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database_health")
    .AddCheck("self", () => HealthCheckResult.Healthy());

// Rate limiting
builder.Services.AddRateLimiting();

var app = builder.Build();

// Middleware
app.UseSerilogRequestLogging(options =>
{
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
        diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
        diagnosticContext.Set("UserAgent", httpContext.Request.Headers["User-Agent"].ToString());
    };
});

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

// Enhanced health check endpoint with detailed status
app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description,
                duration = e.Value.Duration.TotalMilliseconds
            })
        };
        await context.Response.WriteAsJsonAsync(result);
    }
});

app.UseEndpoints(endpoints =>
{
    endpoints.MapGrpcService<GrpcPaymentService>();
    endpoints.MapControllers();
});

// Swagger for REST
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();
