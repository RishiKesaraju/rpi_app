using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using RpiTracker.Api.Data;
using RpiTracker.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Database (SQLite via EF Core) -------------------------------------------------------
// A single local file, same idea as the MAUI app's local database - just now it's the ONE
// shared source of truth that every client (web, mobile, desktop) will eventually talk to
// over HTTP instead of touching SQLite directly.
var dbPath = Path.Combine(AppContext.BaseDirectory, "rpitracker-api.db3");
builder.Services.AddDbContext<RpiDbContext>(options =>
    options.UseSqlite($"Filename={dbPath}"));

// --- Services (the same business logic shape as the MAUI app) ----------------------------
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IGoalService, GoalService>();
builder.Services.AddScoped<IMeetingService, MeetingService>();

// --- Controllers ---------------------------------------------------------------------------
// IgnoreCycles stops things like Goal -> Employee -> Goals -> Employee ... looping forever
// when converting to JSON, since AppUser/Goal reference each other in both directions.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

// --- Swagger (this is what gives you the interactive test page) --------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "RPI Tracker API",
        Version = "v1",
        Description = "Backend API for the RPI (Results, Progress, Issues) goal-tracking app."
    });
});

// --- CORS ------------------------------------------------------------------------------------
// Wide open so a website or a mobile app running somewhere else on your network can call this
// API while you're building/testing. Lock this down to specific origins before this is real.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();


// Make sure the database exists and has demo data to test against.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RpiDbContext>();
    db.Database.EnsureCreated();
    DatabaseSeeder.SeedIfEmpty(db);
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "RPI Tracker API v1");
});

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
