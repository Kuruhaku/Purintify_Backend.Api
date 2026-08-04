using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Data;

var builder = WebApplication.CreateBuilder(args);
var connString = "Data Source=Purintify.db";
builder.Services.AddSqlite<PurintifyContext>(connString);

builder.Services.AddControllers().AddJsonOptions(options =>
options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter())); ;

var app = builder.Build();

app.MigrateDb();
app.MapControllers();
app.Run();
