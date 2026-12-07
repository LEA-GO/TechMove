using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using TechMove.GLMS.Api.Data;
using TechMove.GLMS.Api.Repositories;
using TechMove.GLMS.Api.Services.Application;
using TechMove.GLMS.Api.Services.Auth;
using TechMove.GLMS.Api.Services.Contracts;
using TechMove.GLMS.Api.Services.Currency;
using TechMove.GLMS.Api.Services.FileHandling;
using TechMove.GLMS.Api.Services.Requests;

namespace TechMove.GLMS.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(opts =>
            {
                opts.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "TechMove GLMS API",
                    Version = "v1",
                    Description = "Global Logistics Management System Web API."
                });

                opts.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Description = "Enter: Bearer {your JWT token}",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });
                opts.AddSecurityRequirement(_ => new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecuritySchemeReference("Bearer"),
                        new List<string>()
                    }
                });
            });

            builder.Services.AddDbContext<AppDbContext>(opts =>
                opts.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

            builder.Services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer();

            builder.Services
                .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<IOptions<JwtSettings>>((opts, jwtOptions) =>
                {
                    var jwt = jwtOptions.Value;
                    opts.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwt.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwt.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromSeconds(30)
                    };
                });
            builder.Services.AddAuthorization();

            builder.Services.AddScoped<IClientRepository, ClientRepository>();
            builder.Services.AddScoped<IContractRepository, ContractRepository>();
            builder.Services.AddScoped<IServiceRequestRepository, ServiceRequestRepository>();

            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IClientService, ClientService>();
            builder.Services.AddScoped<IContractService, ContractService>();
            builder.Services.AddScoped<IServiceRequestService, ServiceRequestService>();

            builder.Services.AddTransient<IContractBuilder, ContractBuilder>();
            builder.Services.AddSingleton<IServiceRequestFactory, ServiceRequestFactory>();

            builder.Services.AddScoped<IFileService, FileService>();

            var currencyBaseUrl = builder.Configuration["CurrencyApi:BaseUrl"]
                                  ?? "https://open.er-api.com/v6/";
            builder.Services.AddHttpClient<ICurrencyStrategy, ExchangeRateApiStrategy>(client =>
            {
                client.BaseAddress = new Uri(currencyBaseUrl);
                client.Timeout = TimeSpan.FromSeconds(10);
            });
            builder.Services.AddScoped<CurrencyConversionService>();

            var app = builder.Build();

            if (!app.Environment.IsEnvironment("Testing"))
            {
                using var scope = app.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                try
                {
                    if (db.Database.IsRelational())
                        db.Database.Migrate();
                    else
                        db.Database.EnsureCreated();
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Database initialization failed. The API will start anyway; database-backed endpoints will fail until the DB is reachable.");
                }
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "TechMove GLMS API v1");
                });
            }

            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
