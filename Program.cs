using DAapi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using DAapi.Data;
using DAapi.Interface;
using DAapi.Extensions;   // 👈 spelling
using System.Text;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddControllers();
            builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddIdentityServices(builder.Configuration);

        
    
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        app.UseCors(policy => policy.AllowAnyHeader().AllowAnyMethod().WithOrigins("https://localhost:4200", "http://localhost:4200"));
app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        // Log unhandled exceptions during Run so we can capture details (useful for IO exceptions)
        var logger = app.Services.GetRequiredService<ILogger<Program>>();

        // Log lifetime events
        var lifetime = app.Lifetime; 
        lifetime.ApplicationStopping.Register(() => logger.LogInformation("ApplicationStopping invoked"));
        lifetime.ApplicationStopped.Register(() => logger.LogInformation("ApplicationStopped invoked"));
        try
        {
            app.Run();
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "Host terminated unexpectedly");
            throw;
        }
    }
}