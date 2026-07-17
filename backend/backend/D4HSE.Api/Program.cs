using D4HSE.Infrastructure.Data;
using D4HSE.Infrastructure.Seed;
using D4HSE.Services.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── EF Core (SQLite) ─────────────────────────────────────────────────────────
builder.Services.AddDbContext<HseDbContext>(opts =>
    opts.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=d4hse.db"));

// ── Services ─────────────────────────────────────────────────────────────────
builder.Services.AddScoped<BarrierService>();
builder.Services.AddScoped<IncidentService>();
builder.Services.AddScoped<ExecutiveService>();

// ── CORS (React dev server) ──────────────────────────────────────────────────
builder.Services.AddCors(opts =>
    opts.AddPolicy("ReactDevServer", p =>
        p.WithOrigins(
            "http://localhost:5173",
            "http://localhost:5174",
            "http://localhost:3000")
         .AllowAnyHeader()
         .AllowAnyMethod()));

// ── Controllers + Swagger ────────────────────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "D4HSE API", Version = "v1" });
});

var app = builder.Build();

// ── Migrate & Seed ───────────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HseDbContext>();
    await db.Database.MigrateAsync();
    await HseDataSeeder.SeedAsync(db);
}

// ── Middleware ───────────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "D4HSE API v1"));
}

app.UseCors("ReactDevServer");
app.UseAuthorization();
app.MapControllers();

app.Run();
