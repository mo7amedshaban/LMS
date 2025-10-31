using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using my_api.Extentions;
using my_api.Models;
using my_api.Data;
using AutoMapper;


var builder = WebApplication.CreateBuilder(args);

// --- 1. ADD SERVICES ---

// Identity Configuration (Must be registered before AutoMapper in some cases)
builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// EF Core DbContext (must be registered)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// AutoMapper Registration
builder.Services.AddAutoMapper(cfg => {  }, typeof(Program).Assembly);

// JWT Custom Authentication (Calling your Extension Method) // for read Bearer Token
builder.Services.AddCustomJwtAuth(builder.Configuration);

// API/Controller Services
builder.Services.AddControllers(); //.AddNewtonsoftJson(); // Add this line
builder.Services.AddOpenApi(); // AddOpenApi and Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerJwtAuth(); //AddSwaggerGen();  this is default package , Customized it


var app = builder.Build();

// --- 2. MIDDLEWARE CONFIGURATION ---

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors(e => e.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());

// 💡 CORRECT ORDER IS CRITICAL FOR SECURITY MIDDLEWARE!

// 1. Authentication: Reads the JWT token and creates the HttpContext.User
app.UseAuthentication(); 

// 2. Authorization: Checks if the user (Identity) has permission to access the resource
app.UseAuthorization(); 

// 3. Routing/Endpoints: Maps the request to the correct Controller Action
app.MapControllers(); // This enables routing for all [ApiController] classes

// Example Minimal API endpoint (must be added after UseAuthorization to be protected)
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
