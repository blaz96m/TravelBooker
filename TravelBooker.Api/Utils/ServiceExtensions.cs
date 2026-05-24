using FluentValidation;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Threading.RateLimiting;
using TravelBooker.Application.Common.Config;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Application.Common.Contracts.Services;
using TravelBooker.Application.Logging.Services;
using TravelBooker.Application.User.Contracts.Repositories;
using TravelBooker.Application.User.Contracts.Services;
using TravelBooker.Application.User.Facades;
using TravelBooker.Application.User.Services;
using TravelBooker.Application.User.Validation;
using TravelBooker.Domain;
using TravelBooker.Infrastructure.Common.Factories;
using TravelBooker.Infrastructure.Common.Services;
using TravelBooker.Infrastructure.Context;
using TravelBooker.Infrastructure.Entities;
using TravelBooker.Infrastructure.User.Mapping;
using TravelBooker.Infrastructure.User.Repositories;

namespace TravelBooker.Api.Utils
{
    public static class ServiceExtensions
    {
        public static void ConfigureCors(this IServiceCollection services) =>
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                 builder.AllowAnyOrigin()
                 .AllowAnyMethod()
                 .AllowAnyHeader());
            });

        public static void ConfigureIISIntegration(this IServiceCollection services) =>
            services.Configure<IISOptions>(options =>
            {

            });

        public static void ConfigureLogger(this IServiceCollection services) =>
            services.AddSingleton<ILoggerService, LoggerService>();

        public static void ConfigurePostgresContext(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql(configuration["ConnectionStrings:Postgres"]));
        }

        public static void RegisterEntityMappers(this IServiceCollection services)
        {
            services.AddSingleton<IBaseEntityMapper<UserAccountLogin, UserAccountLoginEntity>, UserAccountLoginEntityMapper>();
        }

        public static void RegisterRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUserAccountLoginRepository, UserAccountLoginRepository>();
        }

        public static void ConfigurePasswordHasher(this IServiceCollection services)
        {
            services.AddScoped<IPasswordHasher<UserAccountLogin>, PasswordHasher<UserAccountLogin>>();
        }

        public static void ConfigureAppSettings(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<SmtpConfig>(configuration.GetSection("SmtpSettings"));
            services.AddOptions<SmtpConfig>()
                .Configure(opt =>
                {
                    opt.Port = int.Parse(configuration["SMTP:Port"]!);
                    opt.Host = configuration["SMTP:Host"]!;
                    opt.FromName = "TravelBooker";
                    opt.Username = configuration["SMTP:UserName"]!;
                    opt.FromEmail = configuration["SMTP:FromEmail"]!;
                    opt.Password = configuration["SMTP:Password"]!;
                })
                .ValidateDataAnnotations()
                .ValidateOnStart();
        }

        public static void RegisterEmailService(this IServiceCollection services)
        {
            services.AddScoped<IEmailService, EmailService>();
        }
        public static void RegisterRedis(this IServiceCollection services, IConfiguration configuration, IConnectionMultiplexer multiplexer)
        {
            var redisConfig = ConfigurationOptions.Parse(configuration["ConnectionStrings:Redis"]!);
            redisConfig.ChannelPrefix = new RedisChannel("TravelBooker_", RedisChannel.PatternMode.Literal);
            redisConfig.DefaultDatabase = 1;

            services.AddSingleton<IConnectionMultiplexer>(multiplexer);
            services.AddStackExchangeRedisCache(opt =>
            {
                opt.InstanceName = "_travelBooker";
                opt.ConnectionMultiplexerFactory = () => Task.FromResult<IConnectionMultiplexer>(multiplexer);
            });

        }
        public static void RegisterDataProtection(this IServiceCollection services, IConnectionMultiplexer multiplexer, IConfiguration configuration)
        {
            var dpBuilder = services.AddDataProtection()
                .SetApplicationName("TravelBooker")
                .PersistKeysToStackExchangeRedis(multiplexer, "DataProtection-Keys");

            var certPath = configuration["DataProtection:CertificatePath"];
            var certPassword = configuration["DataProtection:CertificatePassword"];
            if (!string.IsNullOrEmpty(certPath) && File.Exists(certPath))
            {
                var cert = X509CertificateLoader.LoadPkcs12FromFile(certPath, certPassword);
                dpBuilder.ProtectKeysWithCertificate(cert);
            }

            services.AddSingleton<IDataEncryptionService, DataEncryptionService>();
        }

        public static void RegisterUserServices(this IServiceCollection services)
        {
            services.AddScoped<UserAuthenticationServiceFacade>();
            services.AddScoped<IUserAuthenticationService, UserAuthenticationService>();
        }
        public static void RegisterServices(this IServiceCollection services)
        {
            services.RegisterUserServices();
        }

        public static void RegisterValidators(this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<UserAccountLoginValidator>();
        }

        public static void ConfigureRateLimiting(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddRateLimiter(options =>
            {
                options.OnRejected = async (context, cancellationToken) =>
                {
                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                    {
                        context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString(NumberFormatInfo.InvariantInfo);
                    }

                    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    await context.HttpContext.Response.WriteAsync("Too many requests. Please try again later.", cancellationToken);

                };

                var globalLimit = configuration.GetSection("RateLimiting:Global");
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(_ =>
                    RateLimitPartition.GetFixedWindowLimiter("global", _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = globalLimit.GetValue<int>("PermitLimit"),
                        Window = TimeSpan.FromSeconds(globalLimit.GetValue<int>("WindowSeconds"))
                    }));

                var sensitiveLimit = configuration.GetSection("RateLimiting:SensitiveEndpoint");
                options.AddPolicy("SensitiveEndpoint", context =>
                {
                    var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    var path = context.Request.Path.ToString();
                    return RateLimitPartition.GetSlidingWindowLimiter($"{ip}:{path}", _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = sensitiveLimit.GetValue<int>("PermitLimit"),
                        Window = TimeSpan.FromSeconds(sensitiveLimit.GetValue<int>("WindowSeconds")),
                        SegmentsPerWindow = sensitiveLimit.GetValue<int>("SegmentsPerWindow")
                    });
                });
            });
        }
    }
}
