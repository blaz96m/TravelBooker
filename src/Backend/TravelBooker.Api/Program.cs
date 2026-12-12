
using Microsoft.AspNetCore.HttpOverrides;
using Serilog;
using StackExchange.Redis;
using TravelBooker.Api.Utils;
using TravelBooker.Infrastructure.Context;

namespace TravelBooker.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            var redisConnectionString = builder.Configuration["ConnectionStrings:Redis"];
            var appRedisConfig = ConfigurationOptions.Parse(redisConnectionString!);
            appRedisConfig.ChannelPrefix = new RedisChannel("TravelBooker_", RedisChannel.PatternMode.Literal);
            appRedisConfig.DefaultDatabase = 1;

            var appMultiplexer = ConnectionMultiplexer.Connect(appRedisConfig);

            // Add services to the container.
            builder.Services.ConfigureCors(builder.Configuration);
            builder.Services.ConfigureIISIntegration();
            builder.Host.UseSerilog((hostContext, configuration) =>
            {
                configuration.ReadFrom.Configuration(hostContext.Configuration);
            });
            builder.Services.RegisterRedis(builder.Configuration, appMultiplexer!);
            builder.Services.AddProblemDetails();
            builder.Services.AddHttpContextAccessor();
            builder.Services.RegisterDataProtection(appMultiplexer!, builder.Configuration);
            builder.Services.ConfigurePasswordHasher();
            builder.Services.ConfigurePostgresContext(builder.Configuration);
            builder.Services.RegisterEntityMappers();
            builder.Services.RegisterRepositories();
            builder.Services.ConfigureAppSettings(builder.Configuration);
            builder.Services.RegisterServices();
            builder.Services.RegisterAuthorization();
            builder.Services.RegisterValidators();
            builder.Services.ConfigureRateLimiting(builder.Configuration);
            builder.Services.ConfigureJWT(builder.Configuration);

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            WebApplication app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UsePathBase("/api");
            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.All
            });

            app.UseExceptionHandler();
            app.UseStatusCodePages();

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCors("CorsPolicy");
            app.UseRouting();
            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                await db.Database.EnsureCreatedAsync();
            }

            app.Run();
        }
    }
}
