using Azure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using OAuth2Demo.abstractions;
using OAuth2Demo.Application;
using OAuth2Demo.Implementations;
using OAuth2Demo.Infrastructure.Data;
using OAuth2Demo.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Load Azure Key Vault BEFORE services use connection strings
builder.Configuration.AddAzureKeyVault(
    new Uri("https://" + builder.Configuration["KeyVaultName"] + ".vault.azure.net/"),
    new DefaultAzureCredential()
);

// Add Application Insights telemetry
builder.Services.AddApplicationInsightsTelemetry();

// Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

// Controllers
builder.Services.AddControllers();

// Database connection from Key Vault
builder.Services.AddDbContext<AzureTrainingDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Redis connection from Key Vault
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("redisConnectionString");
    options.InstanceName = "azuretrainingcache.redis";
});

// AutoMapper and Services
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IProductRepositoryService, ProductRepositoryService>();
builder.Services.AddScoped<IUserManagementService, UserManagementService>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
