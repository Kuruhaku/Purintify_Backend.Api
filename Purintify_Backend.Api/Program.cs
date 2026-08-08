using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Data;

var builder = WebApplication.CreateBuilder(args);
var connString = "Data Source=Purintify.db";
builder.Services.AddSqlite<PurintifyContext>(connString);

builder.Services.AddControllers().AddJsonOptions(options =>
options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter())); ;

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // your Vite dev URL
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.MigrateDb();
app.MapControllers();
app.UseCors("AllowFrontend");
app.Run();
