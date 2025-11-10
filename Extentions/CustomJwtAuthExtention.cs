using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace my_api.Extentions;

public static class CustomJwtAuthExtention
{
    // ملاحظة: تأكد من أنك تمرر Microsoft.Extensions.Configuration.IConfiguration
    public static void AddCustomJwtAuth(this IServiceCollection services, IConfiguration configuration) 
    {
        services.AddAuthentication(o =>
        {
            o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            o.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(o =>
        {
            o.RequireHttpsMetadata = false; // يجب تعيينها لـ true في الإنتاج
            o.SaveToken = true;
            o.TokenValidationParameters = new TokenValidationParameters()
            {
                // 1. التحقق من المُصدر (Issuer)
                ValidateIssuer = true,
                ValidIssuer = configuration["Jwt:Issuer"],
                
                // 2. التحقق من الجمهور (Audience) - يجب تفعيلها وأن تكون مطابقة!
                ValidateAudience = true, 
                ValidAudience = configuration["Jwt:Audience"], 

                // 3. التحقق من المفتاح والتوقيع
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)), // 💡 إضافة ! لضمان عدم تمرير Null
                
                // 4. لا حاجة للتحقق من تاريخ الانتهاء (Lifetime) بشكل صريح، حيث أن ValidateLifetime = true هي القيمة الافتراضية
                ClockSkew = TimeSpan.Zero // تقليل فترة السماح لتجنب التأخيرات الزمنية    
              
            };
        });
    }
}