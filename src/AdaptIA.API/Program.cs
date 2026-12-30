using AdaptIA.API.Extensions;
using AdaptIA.API.Middlewares;
using AdaptIA.Application;
using AdaptIA.Infrastructure;
using AdaptIA.Infrastructure.Persistence;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// ── Camadas ───────────────────────────────────────────────────────────────
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// ── Auth ──────────────────────────────────────────────────────────────────
builder.Services.AddJwtAuthentication(builder.Configuration);

// ── Controllers ───────────────────────────────────────────────────────────
builder.Services.AddControllers();

// ── Swagger ───────────────────────────────────────────────────────────────
builder.Services.AddSwaggerWithAuth();

// ── Proxy reverso (Railway terminate TLS na borda) ────────────────────────
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// ── CORS ──────────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AdaptIA", policy =>
    {
        var origins = (builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [])
            .Select(origin => origin.Trim().TrimEnd('/'))
            .Where(origin => !string.IsNullOrWhiteSpace(origin))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        policy
            .WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ─────────────────────────────────────────────────────────────────────────
var app = builder.Build();

var initializeDatabaseOnStartup = app.Environment.IsDevelopment()
    || builder.Configuration.GetValue<bool>("Database:InitializeOnStartup");

if (initializeDatabaseOnStartup)
    await DatabaseInitializer.InitializeAsync(app.Services, builder.Configuration);

var swaggerEnabled = app.Environment.IsDevelopment()
    || builder.Configuration.GetValue<bool>("Swagger:Enabled");

// ── Middleware pipeline ────────────────────────────────────────────────────
app.UseForwardedHeaders();
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (swaggerEnabled)
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AdaptIA API v1");
        c.RoutePrefix = "swagger";
        c.DisplayRequestDuration();
    });
}

if (app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseCors("AdaptIA");
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/", () => swaggerEnabled
    ? Results.Redirect("/swagger")
    : Results.Ok(new { service = "AdaptIA API", status = "ok" }));

app.MapControllers();

app.Run();
