using Infrastructure.Seeders;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Presentation.IServiceCollectionExtensions;
using Presentation.Middlewares;
using Serilog;
using System.Threading.RateLimiting;

namespace Presentation;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        // Add services to the container.
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddRateLimiter(
            options =>
            {
                options.AddFixedWindowLimiter("FixedWindowPolicy", opt =>
                {
                    opt.Window = TimeSpan.FromSeconds(10);
                    opt.PermitLimit = 3;
                    opt.QueueLimit = 1;
                    opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                }).RejectionStatusCode = 429;
            }
        );
        builder.Services.AddAppDependencyInjection(builder.Configuration, builder.Environment);
        builder.Host.AddSerilogConfiguration();

        var app = builder.Build();
        app.UseSerilogRequestLogging();
        using (var scope = app.Services.CreateScope())
        {
            await IdentityRolesSeeder.SeedIdentityRolesAsync(scope.ServiceProvider, builder.Environment);
        }
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        #region Localization Middleware
        var options = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
        app.UseRequestLocalization(options!.Value);
        #endregion
        app.UseMiddleware<GlobalExceptionHandling>();
        app.UseCors(MyAppConstants.CorsAllowAllPolicy);
        app.UseRateLimiter();
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}

