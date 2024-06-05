using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using TicketingSystem.API.Data;
using TicketingSystem.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Ticketing System API", Version = "v1" });
});

// Add DbContext - choose provider based on DatabaseProvider configuration
var databaseProvider = builder.Configuration["DatabaseProvider"];
builder.Services.AddDbContext<TicketingDbContext>(options =>
{
    if (string.Equals(databaseProvider, "Sqlite", StringComparison.OrdinalIgnoreCase))
    {
        var sqliteConn = builder.Configuration.GetConnectionString("SqliteConnection");
        if (string.IsNullOrWhiteSpace(sqliteConn))
        {
            throw new InvalidOperationException("Connection string 'SqliteConnection' is not configured.");
        }
        options.UseSqlite(sqliteConn);
    }
    else
    {
        var sqlServerConn = builder.Configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(sqlServerConn))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
        }
        options.UseSqlServer(sqlServerConn);
    }
});

// Add MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// Add FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// Add Email Service
builder.Services.AddScoped<IEmailService, SendGridEmailService>();
//builder.Services.AddScoped<ITicketCategorizationService, GeminiTicketCategorizationService>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.WithOrigins("https://localhost:7001", "http://localhost:5001")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowBlazor");
app.UseAuthorization();
app.MapControllers();



app.Run();

// Make Program class accessible for testing
public partial class Program { }
