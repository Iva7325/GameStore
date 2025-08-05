using System.Text;
using Azure.Messaging.ServiceBus;
using GameStore.Data;
using GameStore.Data.AzureBlob;
using GameStore.Data.AzureBlob.NotificationService;
using GameStore.Data.AzureBlob.NotificationService.AzureServiceBus;
using GameStore.Data.AzureBlob.NotificationService.Email;
using GameStore.Data.AzureBlob.Options;
using GameStore.Data.MongoDb.Services;
using GameStore.Data.Repository;
using GameStore.Data.Repository.Interfaces;
using GameStore.Identity;
using GameStore.Identity.Services;
using GameStore.WebApi.DTOs;
using GameStore.WebApi.DTOs.FilterPipeline;
using GameStore.WebApi.DTOs.Interfaces;
using GameStore.WebApi.Payments;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using Serilog;

namespace GameStore.WebApi.Startup;

public static class DependenciesConfig
{
    public static void AddDependencies(this WebApplicationBuilder builder)
    {
        builder.Services.AddControllers();

        builder.Services.AddOpenApi();

        builder.Services.AddHttpClient();

        builder.Services.AddScoped<IGameService, GameService>();
        builder.Services.AddScoped<IGenreService, GenreService>();
        builder.Services.AddScoped<IPlatformService, PlatformService>();
        builder.Services.AddScoped<IPublisherService, PublisherService>();
        builder.Services.AddScoped<IOrderService, OrderService>();
        builder.Services.AddScoped<IPaymentsService, PaymentsService>();
        builder.Services.AddScoped<ICommentService, CommentService>();
        builder.Services.AddScoped<MongoShipperRepository>();
        builder.Services.AddScoped<IOrderService, MongoOrdersRepository>();
        builder.Services.AddScoped<MongoProductRepository>();
        builder.Services.AddScoped<ChangeLogRepository>();
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<INotificationMethodService, NotificationMethodService>();

        builder.Services.AddSingleton<IGenreMapper, GenreMapper>();
        builder.Services.AddSingleton<IGameMapper, GameMapper>();
        builder.Services.AddSingleton<IPlatformMapper, PlatformMapper>();
        builder.Services.AddSingleton<IPublisherMapper, PublisherMapper>();
        builder.Services.AddSingleton<IOrderMapper, OrderMapper>();
        builder.Services.AddSingleton<ICommentMapper, CommentMapper>();
        builder.Services.AddSingleton<IBanService, InMemoryBanService>();
        builder.Services.AddSingleton<MappingService>();
        builder.Services.AddSingleton<IBlobStorageService, BlobStorageService>();
        builder.Services.AddSingleton<IEmailNotificationService, SmtpEmailNotificationService>();
        builder.Services.AddSingleton<IEmailQueuePublisher, AzureServiceBusEmailQueuePublisher>();
        builder.Services.AddSingleton(sp =>
            new ServiceBusClient(sp.GetRequiredService<IConfiguration>()["AzureServiceBus:ConnectionString"]));

        builder.Services.AddTransient<IGameFilter, GenreFilter>();
        builder.Services.AddTransient<IGameFilter, PlatformFilter>();
        builder.Services.AddTransient<IGameFilter, PublisherFilter>();
        builder.Services.AddTransient<IGameFilter, MinPriceFilter>();
        builder.Services.AddTransient<IGameFilter, MaxPriceFilter>();
        builder.Services.AddTransient<IGameFilter, NameFilter>();
        builder.Services.AddTransient<IGameFilter, SortFilter>();
        builder.Services.AddTransient<IGameFilter, PaginationFilter>();
        builder.Services.AddTransient<GameFilterPipeline>();

        builder.Services.AddHostedService<EmailQueueConsumer>();

        builder.Services.Configure<InvoiceSettings>(
            builder.Configuration.GetSection("Invoice"));
    }

    public static void AddDataBase(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<GameStoreDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("GameStore")));
    }

    public static void AddIdentityDb(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<GameStoreIdentityDb>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("GameStoreIdentity")));

        builder.Services.AddIdentityCore<IdentityUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<GameStoreIdentityDb>()
            .AddApiEndpoints();
    }

    public static void ConfigureAndUseAuthentication(this WebApplicationBuilder builder)
    {
        // Seed User Roles if needed
#pragma warning disable S125 // Sections of code should not be commented out
        // RoleSeeder.SeedRolesAsync(builder.Services.BuildServiceProvider()).GetAwaiter().GetResult();
#pragma warning restore S125 // Sections of code should not be commented out

        builder.Services.AddAuthorization();
        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
                };
            });
    }

    public static void AddMongoDb(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<IMongoClient>(sp =>
        {
            var connectionString = builder.Configuration.GetConnectionString("MongoDb");
            return new MongoClient(connectionString);
        });
        builder.Services.AddSingleton(sp =>
        {
            var mongoClient = sp.GetRequiredService<IMongoClient>();
            return mongoClient.GetDatabase("Northwind");
        });
    }

    public static void AddCorsService(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAllOrigins", builder =>
            {
                builder.AllowAnyOrigin() // ✅ Replace with your actual frontend origin
                       .AllowAnyMethod()
                       .AllowAnyHeader();
            });
        });
    }

    public static void AddLogging()
    {
        var logDir = Path.Combine(Directory.GetCurrentDirectory(), "Logs");

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File(
                Path.Combine(logDir, "general-.txt"),
                rollingInterval: RollingInterval.Day,
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}",
                restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information)
            .WriteTo.File(
                Path.Combine(logDir, "exceptions-.txt"),
                rollingInterval: RollingInterval.Day,
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}",
                restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Error)
            .CreateLogger();

        // Register Serilog with the built-in logging system
        Log.Information("Logging initialized");
    }

    public static void UseFileLogging(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog();
    }

    public static void ConfigureBlobStorage(this WebApplicationBuilder builder)
    {
        builder.Services.AddOptions<BlobStorageOptions>()
            .BindConfiguration("AzureBlobStorage");
    }

    public static void ConfigureEmailNotificationService(this WebApplicationBuilder builder)
    {
        builder.Services.AddOptions<SmtpSettings>()
            .BindConfiguration("SmtpSettings");
    }
}
