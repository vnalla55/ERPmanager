using AspNetCoreHero.ToastNotification;
using AspNetCoreHero.ToastNotification.Extensions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Newtonsoft.Json.Serialization;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using Rogue.Web.Service;
using Rogue.Web.Services;
using Rotativa.AspNetCore;
using System.Globalization;
using System.Net.Http;

namespace Rogue.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ============================================================
            // SERVICE REGISTRATION (from Startup.ConfigureServices)
            // ============================================================

            // Session timeout configuration
            var sessionTimeout = !string.IsNullOrEmpty(builder.Configuration.GetSection("SessionTimeOut").Value) ?
                TimeSpan.FromMinutes(double.Parse(builder.Configuration.GetSection("SessionTimeOut").Value)) :
                TimeSpan.FromHours(24);

            // MVC with session state
            builder.Services.AddMvc().AddSessionStateTempDataProvider();

            // Toast notifications
            builder.Services.AddNotyf(config =>
            {
                config.DurationInSeconds = 10;
                config.IsDismissable = true;
                config.Position = NotyfPosition.TopRight;
            });

            // Scoped services
            builder.Services.AddScoped<IClaimsHelper, ClaimsHelper>();

            // HttpClient with SSL bypass for development
            builder.Services.AddHttpClient<IApiHelper, ApiHelper>(client =>
            {
                client.Timeout = TimeSpan.FromMinutes(5);
            })
            .ConfigurePrimaryHttpMessageHandler(provider =>
            {
                var logger = provider.GetRequiredService<ILogger<Program>>();
                var envValue = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                logger.LogInformation($"HttpClient SSL Configuration - ASPNETCORE_ENVIRONMENT = '{envValue}'");

                var handler = new HttpClientHandler();
                // Only bypass SSL validation in development environment
                if (envValue == "Development")
                {
                    logger.LogInformation("SSL bypass ENABLED for Development environment");
                    handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                }
                else
                {
                    logger.LogInformation($"SSL bypass NOT enabled. Environment: '{envValue}'");
                }
                return handler;
            });

            // Direct HttpClient registration for controllers that inject HttpClient directly
            builder.Services.AddScoped<HttpClient>(provider =>
            {
                var handler = new HttpClientHandler();
                // Only bypass SSL validation in development environment
                if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
                {
                    handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                }
                var client = new HttpClient(handler);
                client.Timeout = TimeSpan.FromMinutes(5);
                return client;
            });

            // Caching and SignalR
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSignalR(options =>
            {
                options.KeepAliveInterval = TimeSpan.FromSeconds(15); // Send keep-alive ping every 15 seconds
                options.ClientTimeoutInterval = TimeSpan.FromMinutes(2); // Client considered disconnected if no response within 2 minutes
            });
            builder.Services.AddHostedService<InactivityMonitorService>();

            // Authentication and Session
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
                {
                    options.Cookie.Name = "rogue.web";
                    options.SlidingExpiration = true;
                    options.Cookie.HttpOnly = true;
                    options.ExpireTimeSpan = sessionTimeout; // Total session timeout duration
                });

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = sessionTimeout;
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Kendo UI
            builder.Services.AddKendo();

            // Controllers with Newtonsoft JSON
            builder.Services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new DefaultContractResolver();
            });

            // Controllers with Views and Razor runtime compilation
            builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

            // Singleton services
            builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
            builder.Services.AddSingleton<IClaimsHelper, ClaimsHelper>();
            builder.Services.AddSingleton<IImageProcessingService, SkiaSharpImageProcessingService>();

            // Routing and form options
            builder.Services.AddRouting(options => options.LowercaseUrls = true);
            builder.Services.Configure<FormOptions>(options =>
            {
                options.ValueCountLimit = int.MaxValue;
                options.ValueLengthLimit = int.MaxValue;
                options.MultipartBodyLengthLimit = long.MaxValue;
            });
            builder.Services.AddControllersWithViews(options =>
            {
                options.MaxModelBindingCollectionSize = int.MaxValue;
            });

            builder.Services.AddMvc(options =>
            {
                options.MaxModelBindingCollectionSize = int.MaxValue;
            });

            // ============================================================
            // BUILD THE APPLICATION
            // ============================================================
            var app = builder.Build();

            // ============================================================
            // MIDDLEWARE PIPELINE (from Startup.Configure)
            // ============================================================

            // Exception handling
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            // Localization
            var cultureInfo = new CultureInfo("en-US");
            cultureInfo.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy";
            cultureInfo.DateTimeFormat.DateSeparator = "/";

            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(cultureInfo),
                SupportedCultures = new List<CultureInfo>() { cultureInfo },
                SupportedUICultures = new List<CultureInfo>() { cultureInfo },
            });

            // Notyf middleware
            app.UseNotyf();

            // Disable CSP during development to prevent Kendo UI widget degradation
            app.Use(async (context, next) =>
            {
                // Remove any existing CSP headers
                context.Response.OnStarting(() =>
                {
                    context.Response.Headers.Remove("Content-Security-Policy");
                    context.Response.Headers.Remove("Content-Security-Policy-Report-Only");
                    context.Response.Headers.Remove("X-Content-Security-Policy");
                    context.Response.Headers.Remove("X-WebKit-CSP");
                    return Task.CompletedTask;
                });
                await next();
            });

            app.UseHttpsRedirection();

            // CORS
            app.UseCors(policy =>
                policy.WithOrigins(builder.Configuration.GetSection("WebApiBaseUrl").Value)
                      .AllowAnyHeader()
                      .AllowAnyMethod()
            );

            app.UseStaticFiles();
            app.UseRouting();
            app.UseSession();
            app.UseAuthentication();
            app.UseAuthorization();

            // Endpoint configuration
            app.MapControllerRoute("areas", "{area:exists}/{controller=Home}/{action=Index}/{id?}");
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapHub<NotificationHub>("/notificationHub");

            // Custom routes for JobTypes
            app.MapControllerRoute(
                name: "customSaveRoute",
                pattern: "JobTypes/Index",
                defaults: new { controller = "JobClassTypes", action = "Index" }
            );

            app.MapControllerRoute(
                name: "customEditRoute",
                pattern: "JobTypes/Edit/{id?}",
                defaults: new { controller = "JobClassTypes", action = "Edit" }
            );

            app.MapControllerRoute(
                name: "customDeleteRoute",
                pattern: "JobTypes/Delete/{id?}",
                defaults: new { controller = "JobClassTypes", action = "Delete" }
            );

            app.MapControllerRoute(
                name: "customAddJobTypeRoute",
                pattern: "Add",
                defaults: new { controller = "JobClassTypes", action = "AddJobClassTypes" }
            );

            app.MapControllerRoute(
                name: "customDetailViewRoute",
                pattern: "JobTypes/DetailView/{id?}",
                defaults: new { controller = "JobClassTypes", action = "DetailView" }
            );

            // Session and Rotativa configuration
            UserSession.Configure(app.Services.GetRequiredService<IHttpContextAccessor>());
            VendorSession.Configure(app.Services.GetRequiredService<IHttpContextAccessor>());
            RotativaConfiguration.Setup(app.Environment.WebRootPath, "Rotativa");

            app.Run();
        }
    }
}
