using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using System.Text;
using System.Threading.RateLimiting;

using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Data;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Board;
using Purintify_Backend.Api.Services.Projects;
using Purintify_Backend.Api.Services.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ---- CONFIG (fail fast) ----
// Set either ConnectionStrings:Default or DATABASE_URL (the Neon connection string works as-is).
// Local dev: dotnet user-secrets set "ConnectionStrings:Default" "<neon connection string>"
// Hosting:   environment variable ConnectionStrings__Default or DATABASE_URL
var rawConnString = builder.Configuration.GetConnectionString("Default")
    ?? builder.Configuration["DATABASE_URL"]
    ?? throw new InvalidOperationException(
        "Missing database connection string. Set ConnectionStrings:Default or DATABASE_URL.");

var jwtSecret = builder.Configuration["Jwt:Secret"];
if (string.IsNullOrWhiteSpace(jwtSecret))
    throw new InvalidOperationException("Missing Jwt:Secret. Set it via user-secrets or an environment variable (Jwt__Secret).");

// NOTE: do not enable EnableRetryOnFailure here. Controllers use BeginTransactionAsync,
// which is not supported together with a retrying execution strategy.
builder.Services.AddDbContextPool<PurintifyContext>(o =>
    o.UseNpgsql(NpgsqlConnectionString.From(rawConnString)));

builder.Services.AddHybridCache();
builder.Services.AddResponseCompression();
builder.Services.AddScoped<IProjectQueries, ProjectQueries>();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IBoardService, BoardService>();
builder.Services.AddScoped<IBacklogService, BacklogService>();

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// AUTH
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IProjectAccessService, ProjectAccessService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
    };
});

// RATE LIMITER
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("auth", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});

// LOAD BALANCER
builder.Services.Configure<ForwardedHeadersOptions>(o =>
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto);

var app = builder.Build();


app.MigrateDb();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PurintifyContext>();
    await CsvSeeder.SeedAsync(db, app.Environment.ContentRootPath);

    app.MapScalarApiReference();
}

app.UseForwardedHeaders();
app.UseResponseCompression();
app.UseCors("AllowFrontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

static class NpgsqlConnectionString
{
    public static string From(string raw)
    {
        if (!raw.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
            !raw.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
            return raw;

        var uri = new Uri(raw);
        var userInfo = uri.UserInfo.Split(':', 2);

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null,
            SslMode = SslMode.Require,
            Timeout = 30 // allow for Neon waking a suspended compute
        };

        return builder.ConnectionString;
    }
}