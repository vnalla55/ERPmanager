using AspNetCoreHero.ToastNotification;
using AspNetCoreHero.ToastNotification.Extensions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Serialization;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using Rogue.Web.Service;
using Rogue.Web.Services;
using Rotativa.AspNetCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace Rogue.Web
{
    public class Startup
    {
        public Startup(IWebHostEnvironment env)
        {
            Configuration = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            var sessionTimeout = !string.IsNullOrEmpty(Configuration.GetSection("SessionTimeOut").Value) ?
                TimeSpan.FromMinutes(double.Parse(Configuration.GetSection("SessionTimeOut").Value)) :
                TimeSpan.FromHours(24);

            services.AddMvc().AddSessionStateTempDataProvider();

            services.AddNotyf(config => { config.DurationInSeconds = 10; config.IsDismissable = true; config.Position = NotyfPosition.TopRight; });

            services.AddScoped<IClaimsHelper, ClaimsHelper>();

            // Configure HttpClient with SSL certificate bypass for development (Industry Standard)
            services.AddHttpClient<IApiHelper, ApiHelper>(client =>
            {
                client.Timeout = TimeSpan.FromMinutes(5);
            })
            .ConfigurePrimaryHttpMessageHandler(provider =>
            {
                var logger = provider.GetRequiredService<ILogger<Startup>>();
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
            services.AddScoped<HttpClient>(provider =>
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

            services.AddDistributedMemoryCache();
            services.AddSignalR(options =>
            {
                options.KeepAliveInterval = TimeSpan.FromSeconds(15); // Send keep-alive ping every 15 seconds
                options.ClientTimeoutInterval = TimeSpan.FromMinutes(2); // Client considered disconnected if no response within 2 minutes (120 seconds)
            });
            services.AddHostedService<InactivityMonitorService>();

            //services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            //       .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme,
            //       options =>
            //       {
            //           options.LoginPath = "/home/login";
            //           options.LogoutPath = "/home/logout";
            //           options.Cookie.HttpOnly = true;
            //           options.Cookie.Name = "rogue.web";
            //           options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            //           options.Cookie.MaxAge = sessionTimeout;
            //           options.ExpireTimeSpan = sessionTimeout;
            //           options.SlidingExpiration = true;
            //       });

            //services.AddSession(options =>
            //{
            //    options.IdleTimeout = sessionTimeout;
            //    options.Cookie.MaxAge = sessionTimeout;
            //    options.Cookie.HttpOnly = true; // For better security
            //    options.Cookie.IsEssential = true;
            //});

            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                     .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme,
                     options =>
                     {

                         options.Cookie.Name = "rogue.web";
                         options.SlidingExpiration = true;
                         options.Cookie.HttpOnly = true;
                         options.ExpireTimeSpan = sessionTimeout; // Total session timeout duration

                     });
            services.AddSession(options =>
            {
                options.IdleTimeout = sessionTimeout;
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });


            services.AddKendo();

            services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new DefaultContractResolver();
            });

            services.AddControllersWithViews().AddRazorRuntimeCompilation();

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
            services.AddSingleton<IClaimsHelper, ClaimsHelper>();
            services.AddSingleton<IImageProcessingService, SkiaSharpImageProcessingService>();

            services.AddRouting(options => options.LowercaseUrls = true);
            services.Configure<FormOptions>(options =>
            {
                options.ValueCountLimit = int.MaxValue;
                options.ValueLengthLimit = int.MaxValue;
                options.MultipartBodyLengthLimit = long.MaxValue;
            });
            services.AddControllersWithViews(options =>
            {
                options.MaxModelBindingCollectionSize = int.MaxValue;
            });

            services.AddMvc(options =>
            {
                options.MaxModelBindingCollectionSize = int.MaxValue;
            });
        }

        public void Configure(IApplicationBuilder app,
                              ILoggerFactory loggerFactory,
                              IWebHostEnvironment env)
        {

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }


            var cultureInfo = new CultureInfo("en-US");
            cultureInfo.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy";
            cultureInfo.DateTimeFormat.DateSeparator = "/";

            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(cultureInfo),
                SupportedCultures = new List<CultureInfo>() { cultureInfo },
                SupportedUICultures = new List<CultureInfo>() { cultureInfo },
            });

            app.UseNotyf();

            // Completely disable CSP during development to prevent Kendo UI widget degradation
            app.Use(async (context, next) =>
            {
                // Remove any existing CSP headers that might be set by the browser or other middleware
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

			//Resources - If Resources Folder Inside files Exists then delete it.
			//if (Directory.Exists(Path.Combine(env.ContentRootPath, "Resources")))
			//{
			//    System.IO.DirectoryInfo di = new DirectoryInfo(Path.Combine(env.ContentRootPath, "Resources"));
			//    foreach (FileInfo file in di.GetFiles())
			//    {
			//        file.Delete();
			//    }
			//}

			app.UseCors(policy =>
	            policy.WithOrigins(Configuration.GetSection("WebApiBaseUrl").Value)
		              .AllowAnyHeader()
		              .AllowAnyMethod()
            );

	 

			app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();

            app.UseAuthentication();

            app.UseAuthorization();


            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute("areas", "{area:exists}/{controller=Home}/{action=Index}/{id?}");
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapHub<NotificationHub>("/notificationHub");



                // Custom route for Save action
                endpoints.MapControllerRoute(
                    name: "customSaveRoute",
                    pattern: "JobTypes/Index",
                    defaults: new { controller = "JobClassTypes", action = "Index" }
                );

                // Custom route for Edit action
                endpoints.MapControllerRoute(
                    name: "customEditRoute",
                    pattern: "JobTypes/Edit/{id?}",
                    defaults: new { controller = "JobClassTypes", action = "Edit" }
                );

                // Custom route for Delete action
                endpoints.MapControllerRoute(
                    name: "customDeleteRoute",
                    pattern: "JobTypes/Delete/{id?}",
                    defaults: new { controller = "JobClassTypes", action = "Delete" }
                );

                endpoints.MapControllerRoute(
                   name: "customAddJobTypeRoute",
                   pattern: "Add",
                   defaults: new { controller = "JobClassTypes", action = "AddJobClassTypes" }
               );

                endpoints.MapControllerRoute(
                    name: "customDetailViewRoute",
                    pattern: "JobTypes/DetailView/{id?}",
                    defaults: new { controller = "JobClassTypes", action = "DetailView" }
                );


            });

            UserSession.Configure(app.ApplicationServices.GetRequiredService<IHttpContextAccessor>());
            VendorSession.Configure(app.ApplicationServices.GetRequiredService<IHttpContextAccessor>());

            RotativaConfiguration.Setup(env.WebRootPath, "Rotativa");
        }
    }
}

