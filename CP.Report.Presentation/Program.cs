using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Casper.Library.Dapper;
using Casper.Library.FireBase.DependencyInjection;
using Casper.Library.Helpers.HttpClients;
using Casper.Library.Helpers.HttpClients.Models;
using Casper.Library.Localization;
using Casper.Library.OutboxMessage.Context;
using Casper.Library.RabbitMq;
using Casper.Library.Redis;
using Casper.Library.SAP;
using Casper.Library.Services;
using Casper.Library.Services.Hosted;
using Casper.Library.SettingOptions;
using Consul;
using CP.Report.Application.Common.Behaviors;
using CP.Report.Application.Common.Middlewares;
using CP.Report.Application.DependencyInjection.Extensions;
using CP.Report.Job.DependencyInjections;
using CP.Report.Persistence.Data;
using CP.Report.Persistence.Interceptors;
using CP.Report.Presentation.Configurations;
using CP.Report.Presentation.Job;
using CP.Report.Presentation.Middlewares;
using CP.Report.Presentation.Middlewares.Extensions;
using CP.Report.Service.Common.Models;
using CP.Report.Service.DTOs.PowerBiOptions;
using CP.Report.Service.Services.PowerBiTokens;
using FluentValidation;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json.Serialization;
using RabbitMQ.Client;
using Scrutor;
using StackExchange.Redis;
using System.Text.Json;
using System.Text.Json.Serialization;
using LogLevel = Microsoft.Extensions.Logging.LogLevel;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Add Configuration to the container.
builder.Configuration
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("appsettings.json", true, true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", true, true)
    .AddJsonFile("logconfigs.json", optional: true, reloadOnChange: true)
    .Build();

var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
var fileName = $"appsettings.{env}.json";

Console.WriteLine($"===== LOG CONFIG FILE: {fileName} =====");

var json = File.ReadAllText(fileName);
var doc = JsonDocument.Parse(json);

void Dump(JsonElement element, string path = "")
{
    foreach (var prop in element.EnumerateObject())
    {
        var key = string.IsNullOrEmpty(path) ? prop.Name : $"{path}:{prop.Name}";
        if (prop.Value.ValueKind == JsonValueKind.Object)
        {
            Dump(prop.Value, key);
        }
        else
        {
            Console.WriteLine($"{key} = {prop.Value}");
        }
    }
}
builder.Services.AddControllers(options =>
{
    options.Conventions.Add(new RouteTokenTransformerConvention(new LowercaseControllerTransformer()));
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    options.Conventions.Insert(0, new RoutePrefixConvention("casper-warehouse/api/"));
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
})
.AddNewtonsoftJson(options =>
{
    options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
})
.ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = c =>
    {

        return new JsonResult(new
        {
            ErrorCode = "Validation",
            Errors = c.ModelState.Keys.SelectMany(key => c.ModelState[key].Errors.Select(x => new ValidationErrorModel(key, x.ErrorMessage))).ToList()
        })
        {
            StatusCode = 400
        };
    };
});

// Add Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);

builder.Services.AddMediatR(CP.Report.Application.AssemblyReference.Assembly);
builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(HandleBehavior<,>));
builder.Services.AddScoped<UpdateAuditableEntitiesInterceptor>();
builder.Services.AddSingleton<CommandInterceptor>();
builder.Services.AddTransient<ISapIntegrationService, SapIntegrationService>();

// Cấu hình backgroud job
RegisterJobExtention.AddJobServices(builder.Services);
//builder.Services.AddAppHostedService();

#region redis
builder.Services.AddAppHangfire(builder.Configuration);
var config = builder.Configuration.GetSection("Redis").Get<RedisSettings>();

LoggerFactory.Create(builder =>
{
    builder
        .AddConsole()
        .SetMinimumLevel(LogLevel.Information);
}).CreateLogger("RedisConfig").LogInformation("Redis Config: {@config}", JsonSerializer.Serialize(config));

var configOptions = new ConfigurationOptions
{
    EndPoints = { config.Host! },
    Password = config.Password,
    Ssl = config.SSL,
    AbortOnConnectFail = config.AbortOnConnectFail,
    DefaultDatabase = config.DefaultDb,
    AllowAdmin = false,
    ConnectRetry = config.ConnectRetry
};
var multiplexer = ConnectionMultiplexer.Connect(configOptions);
builder.Services.AddSingleton<IDatabase>(x => multiplexer.GetDatabase());
builder.Services.AddSingleton<IRedisService, RedisService>();
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var configuration = builder.Configuration.GetConnectionString("Redis");
    return ConnectionMultiplexer.Connect(configuration);
});
#endregion

#region rabitmq
var rabbitSettings = builder.Configuration
    .GetSection("RabbitMQ")
    .Get<RabbitMqSettings>();

// Tạo factory từ config
var factory = new ConnectionFactory
{
    HostName = rabbitSettings.HostName,
    Port = rabbitSettings.Port,
    UserName = rabbitSettings.UserName,
    Password = rabbitSettings.Password,
    VirtualHost = rabbitSettings.VirtualHost,
    //DispatchConsumersAsync = true
};

// ⚡ Tạo connection duy nhất
var connection = await factory.CreateConnectionAsync();

// Đăng ký vào DI
builder.Services.AddSingleton<IConnection>(connection);
builder.Services.AddSingleton<IRabbitMqService, RabbitMqService>();
builder.Services.Configure<PowerBiOptionDto>(
    builder.Configuration.GetSection(PowerBiOptionDto.SectionName));

builder.Services.AddMemoryCache();

builder.Services.AddHttpClient();

builder.Services.AddScoped<IPowerBiTokenService, PowerBiTokenService>();
//builder.Services.AddRabbitMqMessaging(builder.Configuration);
#endregion

//firebase  
// Add PushNotification
builder.Services.AddPushNotification();

//#region automapper
//builder.Services.AddAutoMapper(
//    typeof(CP.Report.Application.AssemblyReference).Assembly,
//    typeof(CP.Report.Service.AssemblyReference).Assembly,
//    typeof(CP.Report.Persistence.AssemblyReference).Assembly
//);
//#endregion


#region fluent validation
builder.Services.AddValidatorsFromAssembly(
    CP.Report.Application.AssemblyReference.Assembly,
    includeInternalTypes: true);
#endregion
//
builder.Services.AddJobServices();
builder
    .Services
    .Scan(
        selector => selector
            .FromAssemblies(
                CP.Report.Infrastructure.AssemblyReference.Assembly,
                CP.Report.Persistence.AssemblyReference.Assembly,
                CP.Report.Service.AssemblyReference.Assembly)
            .AddClasses(false)
            .UsingRegistrationStrategy(RegistrationStrategy.Skip)
            .AsImplementedInterfaces()
            .WithScopedLifetime());
builder
    .Services.AddAttributedServices(AppDomain.CurrentDomain.GetAssemblies());

#region DbContext

builder.Services.AddDbContext<SysDbReadContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DbRead")));
builder.Services.AddDbContext<SysDbWriteContext>((sp, options) =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DbWrite"));
});

builder.Services.AddDbContextFactory<SysDbReadFactoryContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DbRead")));

//Dapper 
builder.Services.AddScoped<Func<DbContext, IDapperUnitOfWork>>(sp => dbContext => new DapperUnitOfWork<DbContext>(dbContext));

#endregion
#region SignalR
var redisConnection = builder.Configuration["SignalR:RedisEndPoint:ConnectionString"];
var redisDbId = builder.Configuration.GetValue<int>("SignalR:RedisEndPoint:DatabaseId");
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;
});

if (!string.IsNullOrWhiteSpace(redisConnection))
{
    builder.Services.AddSignalR()
        .AddStackExchangeRedis(redisConnection, options =>
        {
            options.Configuration.DefaultDatabase = redisDbId;
        });

}
else
{
    builder.Services.AddSignalR();
}
#endregion

#region Service
builder.Services.AddWebServicesExtension(builder.Configuration, builder.Environment);
builder.Services.AddServiceApplication(builder.Configuration);
#endregion

builder.Services.AddSwaggerGen(c =>
{
    //  c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
    c.CustomSchemaIds(type => type.FullName);
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});
builder.Services.ConfigureOptions<ConfigureSwaggerOptions>();
#region API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;

    options.ApiVersionReader = new UrlSegmentApiVersionReader();
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

builder.Services.AddEndpointsApiExplorer();
#endregion
#region AddLocalization
builder.Services.AddLocalization();
builder.Services.AddScoped<JsonStringLocalizer>();
builder.Services.AddScoped<IStringLocalizer, JsonStringLocalizer>();
builder.Services.AddTransient<ISapIntegrationService, SapIntegrationService>();
builder.Services.AddDistributedMemoryCache();
#endregion

#region cors
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", builder =>
    {
        builder.SetIsOriginAllowed(origin =>
        {
            if (string.IsNullOrEmpty(origin)) return false;
            var host = new Uri(origin).Host;
            return host == "localhost" ||
                   host.EndsWith(".casper-electric.com");
        })
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // nếu bạn dùng cookie / signalR
    });
});
#endregion

#region
builder.Services.Configure<ApiClientOptions>(builder.Configuration.GetSection("ApiService"));
builder.Services.Configure<ServiceOptions>(builder.Configuration.GetSection("Service"));
builder.Services.Configure<AuditOptions>(builder.Configuration.GetSection("Audit"));
builder.Services.Configure<Casper.Library.SettingOptions.LocalizationOptions>(builder.Configuration.GetSection("Localization"));
builder.Services.Configure<SAPIntegrationConfig>(builder.Configuration.GetSection("SAP"));
#endregion

#region
builder.Services.AddHttpClient<IApiClientService, ApiClientService>();
builder.Services.AddHostedService<LocalizerService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
#endregion

builder
    .Services
    .Scan(
        selector => selector
            .FromAssemblies(
                CP.Report.Infrastructure.AssemblyReference.Assembly,
                CP.Report.Persistence.AssemblyReference.Assembly,
                CP.Report.Service.AssemblyReference.Assembly)
            .AddClasses(false)
            .UsingRegistrationStrategy(RegistrationStrategy.Skip)
            .AsImplementedInterfaces()
            .WithScopedLifetime());

builder.Services.AddHealthChecks();
var app = builder.Build();

app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "wwwroot/Temp/Downloads")
    ),
    RequestPath = "/Temp/Downloads",
    ServeUnknownFileTypes = true,
});
//app.UseAppHangfireDashboard();
app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = new
        {
            status = report.Status.ToString(),
            results = report.Entries.Select(e => new
            {
                key = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description
            })
        };
        await context.Response.WriteAsJsonAsync(result);
    }
});

app.MapGet("/", (IConfiguration config) =>
{
    var setting = config["MySetting"];
    return $"Environment: {builder.Environment.EnvironmentName}, MySetting: {setting}";
});
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

}
app.UseSwagger();
var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
app.UseSwaggerUI(
    c =>
    {
        foreach (var description in provider.ApiVersionDescriptions)
        {
            c.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json",
                description.GroupName.ToLowerInvariant());
        }
    }
);
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<ErrorCustomizeHandlingMiddleware>();
app.UseMiddleware<JwtMiddleware>();
//app.UseMiddleware<AuthClientMiddleware>();
app.UseHttpsRedirection();
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});
app.Use((ctx, next) =>
{
    ctx.Request.Scheme = "https"; // ép tất cả request thành https
    return next();
});
app.UseCors("AllowAngular");   // phải đặt sau UseRouting

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
