using AspNetCoreRateLimit;
using Microsoft.EntityFrameworkCore;
using Serilog;
using SupportTicketSystem.API.Extensions;
using SupportTicketSystem.API.Filters;
using SupportTicketSystem.API.Middleware;
using SupportTicketSystem.BL.Extensions;
using SupportTicketSystem.BL.Interfaces;
using SupportTicketSystem.DAL.Data;
using SupportTicketSystem.DAL.Extensions;

var builder = WebApplication.CreateBuilder(args);

// ---------- Serilog (structured logging to console + rolling file) ----------
builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 14);
});

// ---------- Layers ----------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Missing 'ConnectionStrings:DefaultConnection'.");

builder.Services.AddDataAccessLayer(connectionString);
builder.Services.AddBusinessLayer(builder.Configuration);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// ---------- Auth ----------
builder.Services.AddJwtAuthentication();
builder.Services.AddAppAuthorization();

// ---------- API plumbing ----------
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});
builder.Services.AddSwaggerDocumentation();

// ---------- CORS (Angular dev server) ----------
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularClient", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

// ---------- Bonus: rate limiting ----------
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

var app = builder.Build();

// ---------- Migrate + seed on startup ----------
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        // The InMemory provider (used by the integration tests project) doesn't
        // support relational migrations, so it builds its schema straight from
        // the model instead. Real usage (SQL Server) always takes the Migrate() path.
        if (context.Database.IsRelational())
        {
            context.Database.Migrate();
        }
        else
        {
            await context.Database.EnsureCreatedAsync();
        }

        await DbSeeder.SeedAsync(context);
        logger.LogInformation("Database migration and seeding completed.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Database migration/seeding failed on startup.");
        throw;
    }
}

// ---------- Middleware pipeline ----------
app.UseSerilogRequestLogging();
app.UseMiddleware<ExceptionHandlingMiddleware>(); // must be first so it can catch everything below it

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Support Ticket System API v1");
    });
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseIpRateLimiting();
app.UseCors("AngularClient");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Exposed for WebApplicationFactory<Program> in the integration tests project.
public partial class Program { }
