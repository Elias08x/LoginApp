using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Legg til støtte for controllers
builder.Services.AddControllers();

var app = builder.Build();

// Aktiver statiske filer fra wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

// Aktiver controllers
app.MapControllers();

app.Run();
