using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Data;

var builder = WebApplication.CreateBuilder(args);
var connString = "Data Source=Purintify.db";
builder.Services.AddSqlite<PurintifyContext>(connString);

var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MigrateDb();
app.Run();
