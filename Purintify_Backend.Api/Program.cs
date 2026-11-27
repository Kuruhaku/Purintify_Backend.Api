using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;

using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Data;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Board;
using Purintify_Backend.Api.Services.Projects;
using Purintify_Backend.Api.Services.Tokens;
using Scalar.AspNetCore;
using System.Text;


var builder = WebApplication.CreateBuilder(args);
var connString = "Data Source=Purintify.db;Default Timeout=10";
builder.Services.AddDbContextPool<PurintifyContext>(o => o.UseSqlite(connString));
builder.Services.AddHybridCache();
builder.Services.AddResponseCompression();
builder.Services.AddScoped<IProjectQueries, ProjectQueries>();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IBoardService, BoardService>();
builder.Services.AddScoped<IBacklogService, BacklogService>();

builder.Services.AddControllers().AddJsonOptions(options =>
options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter())); ;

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
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!))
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

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PurintifyContext>();
    await db.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;");
    await CsvSeeder.SeedAsync(db, app.Environment.ContentRootPath);
}

app.MigrateDb();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PurintifyContext>();
    await CsvSeeder.SeedAsync(db, app.Environment.ContentRootPath);
}

if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
}

app.UseForwardedHeaders();
app.UseResponseCompression();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
app.Run();
