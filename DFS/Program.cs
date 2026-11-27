using DFS.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// City data file path is configurable (CityDataFile setting / env var); relative paths resolve from the content root
builder.Services.AddSingleton<ICityRepository>(_ =>
    new CityRepository(Path.Combine(builder.Environment.ContentRootPath, builder.Configuration["CityDataFile"] ?? "countries.json")));


var app = builder.Build();

// app.UseAuthorization(); - not needed for a simple demo 

app.MapControllers();

app.Run();
