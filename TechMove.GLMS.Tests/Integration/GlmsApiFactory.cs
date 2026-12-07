using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TechMove.GLMS.Api.Data;

namespace TechMove.GLMS.Tests.Integration
{
   
    public class GlmsApiFactory : WebApplicationFactory<TechMove.GLMS.Api.Program>
    {
        private readonly string _databaseName = $"GlmsIntegrationTestsDb_{Guid.NewGuid()}";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["JwtSettings:Issuer"] = "TechMove.GLMS.Api",
                    ["JwtSettings:Audience"] = "TechMove.GLMS.Web",
                    ["JwtSettings:SecretKey"] = "IntegrationTestSecretKey_AtLeastThirtyTwoCharactersLongForHmacSha256!",
                    ["JwtSettings:ExpiryMinutes"] = "60",
                    ["ConnectionStrings:DefaultConnection"] = "Server=ignored;Database=ignored;"
                });
            });

            builder.ConfigureServices(services =>
            {
             
                var efDescriptors = services
                    .Where(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>)
                                || d.ServiceType == typeof(AppDbContext)
                                || d.ServiceType.FullName?.StartsWith("Microsoft.EntityFrameworkCore") == true
                                || d.ServiceType == typeof(IDbContextOptionsConfiguration<AppDbContext>))
                    .ToList();

                foreach (var descriptor in efDescriptors)
                    services.Remove(descriptor);

                services.AddDbContext<AppDbContext>(opts =>
                    opts.UseInMemoryDatabase(_databaseName));
            });
        }
    }
}
