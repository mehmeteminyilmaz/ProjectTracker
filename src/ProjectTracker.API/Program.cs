using Microsoft.EntityFrameworkCore;
using ProjectTracker.API.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS - Yapılandırılabilir izinli kaynaklar
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:5000", "https://localhost:5001" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("ConfiguredOrigins", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Database - Sadece Invitations için basit DbContext
builder.Services.AddDbContext<InvitationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Veritabanı tablosunu otomatik oluştur (hata olursa devam et)
try
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<InvitationDbContext>();
        db.Database.EnsureCreated();
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Database initialization failed: {ex.Message}");
    // Uygulama yine de başlasın, DB endpoint'leri hata verir ama ping çalışır
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("ConfiguredOrigins");

// API Key doğrulama katmanı (POST davet işlemleri için)
app.Use(async (context, next) =>
{
    if (HttpMethods.IsPost(context.Request.Method) &&
        context.Request.Path.StartsWithSegments("/api/invitations"))
    {
        var configuredKey = builder.Configuration["ApiSecurity:ApiKey"];
        if (!string.IsNullOrWhiteSpace(configuredKey))
        {
            if (!context.Request.Headers.TryGetValue("X-Api-Key", out var providedKey) ||
                !string.Equals(providedKey.ToString(), configuredKey, StringComparison.Ordinal))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { error = "Geçersiz veya eksik API anahtarı (X-Api-Key)." });
                return;
            }
        }
    }
    await next();
});

app.MapControllers();

// Root endpoint
app.MapGet("/", () => Results.Ok(new { 
    message = "ProjectTracker Invitation API", 
    version = "1.0",
    endpoints = new[] {
        "GET /api/invitations/validate?token=xxx",
        "POST /api/invitations/create",
        "POST /api/invitations/accept",
        "POST /api/invitations/decline",
        "GET /api/invitations/health"
    }
}));

// Simple ping endpoint (no DB required)
app.MapGet("/ping", () => Results.Ok(new { status = "OK", timestamp = DateTime.Now }));

app.Run();
