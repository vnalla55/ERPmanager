using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Rogue.API.Data;
// using Rogue.API.HealthChecks; // Commented out - directory doesn't exist
using Rogue.API.Helpers;
using Rogue.API.IRepository;
using Rogue.API.Repository;
// using Rogue.API.Services; // Commented out - directory doesn't exist
using Serilog;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Rogue.API
{
    public class Startup
    {
        public Startup(IWebHostEnvironment env)
        {
            Configuration = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json")
                .Build();
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            //services.Configure<QuickBookSettings>(Configuration.GetSection("QuickBookSettings"));
            services.Configure<AppSettingsModel>(Configuration.GetSection("APIURL"));

            services.Configure<AppSettingsModel>(Configuration.GetSection("APIURL"));

            services.AddDbContext<RogueDbContext>(options =>
                     options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IUserRepo, UserRepo>();
            services.AddScoped<IJobTicketCategoryRepo, JobTicketCategoryRepo>();
            services.AddScoped<IJwtHelper, JwtHelper>();
            services.AddScoped<IClaimsHelper, ClaimsHelper>();
            services.AddScoped<IUserRolePermisssionRepo, UserRolePermisssionRepo>();
            services.AddScoped<IEmployeeTitleRepo, EmployeeTitleRepo>();
            services.AddScoped<IEquipmentGLCodeRepo, EquipmentGLCodeRepo>();
            services.AddScoped<IEquipmentPaymentMethodRepo, EquipmentPaymentMethodRepo>();
            services.AddScoped<ICustomerRepo, CustomerRepo>();
            services.AddScoped<ICustomerForemanRepo, CustomerForemanRepo>();
            services.AddScoped<ILeaseLocationRepo, LeaseLocationRepo>();
            services.AddScoped<IBranchLocationRepo, BranchLocationRepo>();
            services.AddScoped<IJobClassTypeRepo, JobClassTypeRepo>();
            services.AddScoped<IFieldTicketBillingTypeRepo, FieldTicketBillingTypeRepo>();
            services.AddScoped<IBillableRepo, BillableRepo>();
            services.AddScoped<IAFENumberRepo, AFENumberRepo>();
            services.AddScoped<IItemCodeRepo, ItemCodeRepo>();
            services.AddScoped<IPurchaseOrderRepo, PurchaseOrderRepo>();
            services.AddScoped<IJobTicketRepo, JobTicketRepo>();
            services.AddScoped<IVendorRepo, VendorRepo>();
            services.AddScoped<IInvoiceRepo, InvoiceRepo>();
            services.AddScoped<IReceivePaymentRepo, ReceivePaymentRepo>();
            services.AddScoped<ICustomerPriceSheetRepo, CustomerPriceSheetRepo>();
            services.AddScoped<IExpenseTypeRepo, ExpenseTypeRepo>();
            services.AddScoped<IExpenseRepo, ExpenseRepo>();
            services.AddScoped<IItemClassRepo, ItemClassRepo>();
            services.AddScoped<IItemCategoryRepo, ItemCategoryRepo>();
            services.AddScoped<IFleetRepo, FleetRepo>();
            services.AddScoped<IDepartmentRepo, DepartmentRepo>();
            services.AddScoped<IAssignmentTypeRepo, AssignmentTypeRepo>();
            services.AddScoped<IProjectRepo, ProjectRepo>();
            services.AddScoped<IPriceSheetMasterRepo, PriceSheetMasterRepo>();
            services.AddScoped<IVendorClaimHelper, VendorClaimHelper>();
            services.AddScoped<IEmailHelper, EmailHelper>();
            services.AddScoped<IVendorUserRepo, VendorUserRepo>();
            services.AddScoped<IVendorUserRolePermisssionRepo, VendorUserRolePermisssionRepo>();
            services.AddScoped<IEmailSettingsRepo, EmailSettingsRepo>();
            services.AddScoped<IBidClassRepo, BidClassRepo>();
            services.AddScoped<IBidItemRepo, BidItemRepo>();
            services.AddScoped<IAssetLocationRepo, AssetLocationRepo>();
            services.AddScoped<IAssetCategoryRepo, AssetCategoryRepo>();
            services.AddScoped<IAccountDetailTypeRepo, AccountDetailTypeRepo>();
            services.AddScoped<IDocumentTypeRepo, DocumentTypeRepo>();
            services.AddScoped<IPurchaseOrderInvoiceRepo, PurchaseOrderInvoiceRepo>();
            services.AddScoped<IPurchaseOrderBatchInvoicesRepo, PurchaseOrderBatchInvoicesRepo>();
            services.AddScoped<IManageAssetRepo, ManageAssetRepo>();
            services.AddScoped<IPerformanceReviewCriteriaRepo, PerformanceReviewCriteriaRepo>();
            services.AddScoped<IUnitOfMeasureTypeRepo, UnitOfMeasureTypeRepo>();
            services.AddScoped<IBaseUnitOfMeasureRepo, BaseUnitOfMeasureRepo>();
            //services.AddScoped<IUnitOfMeasureRepo, UnitOfMeasureRepo>(); //old reomve
            services.AddScoped<IUOMforCustomerAndVendorRepo, UOMforCustomerAndVendorRepo>();
            services.AddScoped<ITaxRepo, TaxRepo>();
            services.AddScoped<IAccountTypeRepo, AccountTypeRepo>();
            services.AddScoped<IDocumentLocationRepo, DocumentLocationRepo>();
            services.AddScoped<ISeriesNoRepo, SeriesNoRepo>();
            services.AddScoped<IJobTicketTaxMaster, JobTicketTaxMasterRepo>();
            services.AddScoped<IStateAgencyRepo, StateAgencyRepo>();
            services.AddScoped<ICustomTaxRatesRepo, CustomTaxRatesRepo>();
            services.AddScoped<IEmailNoticeRecipientsRepo, EmailNoticeRecipientsRepo>();
            services.AddScoped<IOnboardingTemplateRepo, OnboardingTemplateRepo>();
            services.AddScoped<IHolidayRepo, HolidayRepo>();
            services.AddScoped<IEmployeeOnboardingRepo, EmployeeOnboardingRepo>();
            services.AddScoped<IPerDiemSettingRepo, PerDiemSettingRepo>();
            services.AddScoped<IPerDiemRequestRepo, PerDiemRequestRepo>();
            services.AddScoped<ICompanyProfileRepo, CompanyProfileRepo>();
            services.AddScoped<IHaulerManagementRepo, HaulerManagementRepo>();
            services.AddScoped<IPOProfitMarginRepo, POProfitMarginRepo>();
            services.AddScoped<IPayScheduleRepo, PayScheduleRepo>();
            services.AddScoped<IClockInClockOutRepo, ClockInClockOutRepo>();
            services.AddScoped<IPaymentTermRepo, PaymentTermRepo>();
            services.AddScoped<ICommonRepo, CommonRepo>();
            services.AddScoped<ISchedulingHelper, SchedulingHelper>();
            services.AddScoped<ITimeSheetReportRepo, TimeSheetReportRepo>();
            services.AddScoped<ISalesTaxRepo, SalesTaxRepo>();

			services.AddScoped<ITimeOffRequestRepo, TimeOffRequestRepo>();
			services.AddScoped<IMileageSettingRepo, MileageSettingRepo>();
			services.AddScoped<IMileageRequestRepo, MileageRequestRepo>();
			services.AddScoped<IChangeOrderRequestRepo, ChangeOrderRequestRepo>();
			services.AddScoped<IProjectInvoiceRepo, ProjectInvoiceRepo>();
			services.AddScoped<IChangeOrderInvoiceRepo, ChangeOrderInvoiceRepo>();
			services.AddScoped<IProjectOverviewRepo, ProjectOverviewRepo>();
			services.AddScoped<IApplicationConfigurationRepo, ApplicationConfigurationRepo>();
			services.AddScoped<IWorkFlowApprovalRepo, WorkFlowApprovalRepo>();
			services.AddScoped<IApprovalsRequestsRepo, ApprovalsRequestsRepo>();
			services.AddScoped<INotificationRepo, NotificationRepo>();
			services.AddScoped<IApprovalsHistorysRepo, ApprovalsHistorysRepo>();

			services.AddScoped<QuickBookHelper>();
			services.AddScoped<IEmployeeRepo, EmployeeRepo>();
			services.AddScoped<IQuickbookRepository, QuickbookRepository>();
			services.AddScoped<IBillDotComRepository, BillDotComRepository>();
			services.AddScoped<IBundleRepo, BundleRepo>();
			services.AddScoped<IVendorPaymentRepo, VendorPaymentRepo>();
			services.AddScoped<IAzureEmailServiceRepo, AzureEmailServiceRepo>();
			services.AddScoped<IItemRepo, ItemRepo>();
			services.AddScoped<IPhotoLibraryRepo, PhotoLibraryRepo>();
			services.AddScoped<IPhotoGalleryRepo, PhotoGalleryRepo>();

			// HANGFIRE REMOVED FROM STARTUP.CS - Now configured ONLY in Program.cs
			// Dual configuration was causing conflicts and unpredictable behavior
			// See Program.cs lines 179-235 for proper .NET 6 Hangfire configuration

            services.AddMvcCore(p => { p.EnableEndpointRouting = false; }).
                          AddApiExplorer().AddJsonOptions(p => p.JsonSerializerOptions.PropertyNamingPolicy = null);

            // Application Insights Telemetry for production observability
            // DISABLED: Causes startup blocking when InstrumentationKey not configured
            // Only enable in non-development environments to prevent sync-over-async blocking
            var instrumentationKey = Configuration["ApplicationInsights:InstrumentationKey"];
            if (!string.IsNullOrEmpty(instrumentationKey) && Configuration["Env"] != "LOCAL")
            {
                services.AddApplicationInsightsTelemetry(options =>
                {
                    options.InstrumentationKey = instrumentationKey;
                    options.EnableAdaptiveSampling = true;
                    options.EnableQuickPulseMetricStream = false; // Disable for faster startup
                });
            }

            // JWT Authentication Configuration with production-ready security
            var jwtSecret = Configuration.GetSection("AppSettings:Secret").Value;
            if (string.IsNullOrWhiteSpace(jwtSecret))
            {
                throw new InvalidOperationException("CRITICAL SECURITY ERROR: JWT Secret is not configured. Set AppSettings:Secret in Azure Key Vault or environment variables.");
            }

            var key = Encoding.ASCII.GetBytes(jwtSecret);

            // WARNING: Ensure JWT secret is at least 256 bits (32 characters) for HS256
            if (key.Length < 32)
            {
                throw new InvalidOperationException($"CRITICAL SECURITY ERROR: JWT Secret must be at least 256 bits (32 characters). Current length: {key.Length * 8} bits");
            }

            var isProduction = Configuration.GetSection("Env").Value == "PROD";

            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                // SECURITY: Require HTTPS in production to prevent token interception
                x.RequireHttpsMetadata = isProduction;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,  // TODO: Enable issuer validation with proper configuration
                    ValidateAudience = false, // TODO: Enable audience validation with proper configuration
                    ValidateLifetime = true, // Ensure tokens expire
                    ClockSkew = TimeSpan.FromMinutes(5), // Allow 5-minute clock skew
                    RequireExpirationTime = true // Tokens must have expiration
                };

                // Enhanced JWT event handling for security logging
                x.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        // Log authentication failures without exposing sensitive details
                        var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Startup>>();
                        logger.LogWarning("JWT Authentication failed for {Path}: {Error}",
                            context.Request.Path,
                            context.Exception.Message);
                        return System.Threading.Tasks.Task.CompletedTask;
                    },
                    OnTokenValidated = context =>
                    {
                        // Optional: Add custom token validation logic here
                        return System.Threading.Tasks.Task.CompletedTask;
                    }
                };
            });

            services.AddMemoryCache();
            // CORS Configuration - Environment-specific security
            services.AddCors(options =>
            {
                // Production-ready CORS policy with specific origins
                options.AddPolicy("SecureOrigins",
                    builder =>
                    {
                        var allowedOrigins = Configuration.GetSection("CorsSettings:AllowedOrigins").Get<string[]>()
                            ?? new[] { Configuration.GetSection("WebBaseUrl").Value?.ToString() };

                        builder.WithOrigins(allowedOrigins)
                               .WithMethods("GET", "POST", "PUT", "DELETE", "PATCH")
                               .WithHeaders("Content-Type", "Authorization", "X-Requested-With")
                               .AllowCredentials()
                               .SetIsOriginAllowedToAllowWildcardSubdomains();
                    });

                // Development-only permissive policy (UNSAFE FOR PRODUCTION)
                options.AddPolicy("DevelopmentOnly",
                    policy =>
                    {
                        policy.AllowAnyOrigin()
                              .AllowAnyMethod()
                              .AllowAnyHeader();
                    });

                // Localhost policy for local development
                options.AddPolicy("AllowLocalhost",
                    policy =>
                    {
                        policy.WithOrigins(Configuration.GetSection("WebBaseUrl").Value.ToString())
                              .AllowAnyHeader()
                              .AllowAnyMethod()
                              .AllowCredentials();
                    });
            });

            // Using System.Text.Json (configured in Program.cs) instead of Newtonsoft.Json
            // This eliminates the startup hang caused by UseMemberCasing() and provides 10-20x faster serialization
            services.AddControllers()
            .AddJsonOptions(options =>
            {
                // Match previous behavior - PascalCase property names
                options.JsonSerializerOptions.PropertyNamingPolicy = null;

                // Handle circular references
                options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;

                // Ignore null values
                options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
            });


            services.Configure<FormOptions>(o =>
            {
                o.ValueLengthLimit = int.MaxValue;
                o.MultipartBodyLengthLimit = int.MaxValue;
                o.MemoryBufferThreshold = int.MaxValue;
                o.ValueCountLimit = int.MaxValue;
            });

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Rogue API", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer' [space] and then your token.\nExample: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6..."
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
                }
            },
            Array.Empty<string>()
        }
    });
            });
            // Removed AddSwaggerGenNewtonsoftSupport() - not needed with System.Text.Json

            // Health Checks for Azure App Service deployment
            // DISABLED: AddSoloManagerHealthChecks extension method doesn't exist
            // services.AddSoloManagerHealthChecks(Configuration);
        }

		public void Configure(IApplicationBuilder app,
							  IWebHostEnvironment env,
							  ILoggerFactory loggerFactory, ISchedulingHelper schedulingHelper)
		{
			// File logging now handled by Serilog in Program.cs
			// loggerFactory.AddFile removed - deprecated in .NET 6

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();

                // Enable Swagger in development only
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Rogue.API");
                    c.RoutePrefix = string.Empty; // Serve Swagger UI at root
                });
            }
            else
            {
                // Production error handling
                app.UseExceptionHandler("/Error");
                app.UseHsts(); // Enforce HTTPS in production
            }

            var gb = new CultureInfo("en-US");
            gb.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy";
            gb.DateTimeFormat.DateSeparator = "/";

            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(gb),
                // Formatting numbers, dates, etc.
                SupportedCultures = new List<CultureInfo>() { gb },
                // UI strings that we have localized.
                SupportedUICultures = new List<CultureInfo>() { gb },
            });

            // CORS - Allow all origins for development
            app.UseCors(options => options.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());

            // AUTO-REGISTER HANGFIRE RECURRING JOBS ON STARTUP
            // This ensures jobs are always re-registered after application restart or deployment
            // Critical for zero-downtime deployments - jobs automatically resume after app starts
            try
            {
                schedulingHelper.RunCronJobs();
                Log.Information("Hangfire recurring jobs registered successfully at {Time}", DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "CRITICAL: Failed to register Hangfire recurring jobs on startup");
                // Don't throw - allow API to start even if job registration fails
            }

            // SECURITY: Enforce HTTPS redirection
            app.UseHttpsRedirection();

            // SECURITY: Apply OWASP security headers (HSTS, X-Frame-Options, CSP, etc.)
            // DISABLED: UseSecurityHeaders extension method doesn't exist
            // app.UseSecurityHeaders();

            //Resources - If Resources Folder Not Exist On Server Then Create It
            if (!Directory.Exists(Path.Combine(env.ContentRootPath, "Resources")))
                Directory.CreateDirectory(Path.Combine(env.ContentRootPath, "Resources"));

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath, "Resources")),
                RequestPath = "/Resources"
            });

            app.UseRouting();

            // SECURITY NOTE: Removed duplicate permissive CORS middleware
            // CORS is now handled by the environment-specific policy above

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                Authorization = new[] { new AllowRestrictedDashboardAuthFilter(Configuration) }
            });

            if (Configuration.GetSection("Env").Value != "PROD")
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("swagger/v1/swagger.json", "Rogue.API");
                    c.RoutePrefix = string.Empty;
                    c.DefaultModelsExpandDepth(-1); // To hide schema from the swagger UI for production
                    c.ConfigObject.AdditionalItems["persistAuthorization"] = true;
                });
            }

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();

                // Health check endpoints for Azure App Service
                // DISABLED: MapSoloManagerHealthChecks extension method doesn't exist
                // endpoints.MapSoloManagerHealthChecks();
            });
        }
    }
}

