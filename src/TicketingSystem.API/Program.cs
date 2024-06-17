using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using TicketingSystem.API.Actors;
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

// Configure AI Categorization Options
builder.Services.Configure<AiCategorizationOptions>(
    builder.Configuration.GetSection("AI:Categorization"));

// Register all AI categorization services
builder.Services.AddScoped<FallbackCategorizationService>();
builder.Services.AddScoped<OllamaTicketCategorizationService>();
builder.Services.AddScoped<GeminiTicketCategorizationService>();
builder.Services.AddScoped<OpenAITicketCategorizationService>();
builder.Services.AddScoped<AzureOpenAITicketCategorizationService>();

// Register factory
builder.Services.AddScoped<TicketCategorizationServiceFactory>();

// Register the active service based on configuration
builder.Services.AddScoped<ITicketCategorizationService>(sp =>
{
    var factory = sp.GetRequiredService<TicketCategorizationServiceFactory>();
    return factory.Create();
});

// Add Akka.NET Actor System as Singleton
builder.Services.AddSingleton<IActorSystemService, ActorSystemService>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.WithOrigins("https://localhost:7001", "http://localhost:5001", "https://localhost:7181", "http://localhost:5220")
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
