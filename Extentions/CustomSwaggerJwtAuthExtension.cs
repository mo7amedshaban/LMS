using Microsoft.OpenApi.Models;

namespace my_api.Extentions;

public static class CustomSwaggerJwtAuthExtension
{
    public static void AddSwaggerJwtAuth(this IServiceCollection services)
    {
        services.AddSwaggerGen(option =>
        {
            option.SwaggerDoc("v1",
                new OpenApiInfo {
                    Title = "My API",
                    Version = "v1", 
                    Contact = new OpenApiContact()
                    {
                        Name = "Mohamed Shaban",
                        Email = "mohamedshabankhater@gmail.com",
                        //Url = new Uri("https://mydomain.com")
                    } 
                });

            // 1. Define the Security Scheme
            option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,
                Description = "Please enter JWT Token here. Example: token without Bearer",
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                BearerFormat = "JWT",
                Scheme = "Bearer"
            });

            // 2. Apply Security Requirement
            option.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] {}
                }
            });
        });
    }
}