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

            // Use ApiKey scheme so Swagger sends exactly what user types in the Authorization header.
            option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "Enter 'Bearer {token}' (include the word 'Bearer' followed by a space and the token).\nExample: 'Bearer eyJhbGciOi...'",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
                BearerFormat = "JWT"
            });

            // Apply Security Requirement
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