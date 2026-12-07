using Microsoft.AspNetCore.Authentication.Cookies;
using TechMove.GLMS.Web.Services.Api;

namespace TechMove.GLMS.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();
            builder.Services.AddHttpContextAccessor();


            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(opts =>
            {
                opts.IdleTimeout = TimeSpan.FromHours(2);
                opts.Cookie.HttpOnly = true;
                opts.Cookie.IsEssential = true;
            });

         
            builder.Services
                .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(opts =>
                {
                    opts.LoginPath = "/Account/Login";
                    opts.LogoutPath = "/Account/Logout";
                    opts.AccessDeniedPath = "/Account/Login";
                    opts.ExpireTimeSpan = TimeSpan.FromHours(2);
                });

            builder.Services.AddAuthorization();


            builder.Services.AddTransient<ApiTokenHandler>();

        
            var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
                             ?? "http://localhost:5080/";

            void ConfigureApiClient(HttpClient client)
            {
                client.BaseAddress = new Uri(apiBaseUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
            }

            builder.Services.AddHttpClient<IAuthApiService, AuthApiService>(ConfigureApiClient);

            builder.Services.AddHttpClient<IClientApiService, ClientApiService>(ConfigureApiClient)
                .AddHttpMessageHandler<ApiTokenHandler>();
            builder.Services.AddHttpClient<IContractApiService, ContractApiService>(ConfigureApiClient)
                .AddHttpMessageHandler<ApiTokenHandler>();
            builder.Services.AddHttpClient<IServiceRequestApiService, ServiceRequestApiService>(ConfigureApiClient)
                .AddHttpMessageHandler<ApiTokenHandler>();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseSession();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Contracts}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
