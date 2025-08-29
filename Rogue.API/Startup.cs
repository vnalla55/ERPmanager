using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.API.IRepository;
using Rogue.API.Repository;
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
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true) // Always load base
            .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true) // Load env-specific
            .AddEnvironmentVariables()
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
            services.AddScoped<IFieldTicketBilingTypeRepo, FieldTicketBilingTypeRepo>();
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

            if (System.Diagnostics.Debugger.IsAttached)
            {
                services.AddHangfire(configuration => configuration
                    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UseSqlServerStorage("Server=4.151.208.93,1433;Database=SoloManager_Staging;User Id=solodevuser;Password=1careStar; MultipleActiveResultSets=True;", new SqlServerStorageOptions
                    {
                        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                        QueuePollInterval = TimeSpan.Zero,
                        UseRecommendedIsolationLevel = true,
                        DisableGlobalLocks = true,
                        SchemaName = "Scheduler"
                    }));
            }
            else
            {
                services.AddHangfire(configuration => configuration
                      .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                      .UseSimpleAssemblyNameTypeSerializer()
                      .UseRecommendedSerializerSettings()
                      .UseSqlServerStorage(Configuration.GetConnectionString("DefaultConnection"), new SqlServerStorageOptions
                      {
                          CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                          SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                          QueuePollInterval = TimeSpan.Zero,
                          UseRecommendedIsolationLevel = true,
                          DisableGlobalLocks = true,
                          SchemaName = "Scheduler"
                      }));
            }

            services.AddMvcCore(p => { p.EnableEndpointRouting = false; }).
                          AddApiExplorer().AddJsonOptions(p => p.JsonSerializerOptions.PropertyNamingPolicy = null);
            services.AddHangfireServer();

            var key = Encoding.ASCII.GetBytes(Configuration.GetSection("AppSettings:Secret").Value);

            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

            services.AddMemoryCache();
            services.AddCors(options =>
            {
                options.AddPolicy("Origine",
                    builder => builder
                        .AllowAnyOrigin()  // The origin making the request
                        .AllowAnyMethod()
                        .AllowAnyHeader());
            });

            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policy =>
                    {
                        policy.AllowAnyOrigin()
                              .AllowAnyMethod()
                              .AllowAnyHeader();
                    });
            });

            services.AddCors(options =>
            {
                options.AddPolicy("AllowLocalhost",
                    policy =>
                    {//Configuration.GetSection("WebBaseURL").ToString()
                        policy.WithOrigins("https://localhost:54367", "http://dev-portal.solo-manager.com") // your frontend port
                              .AllowAnyHeader()
                              .AllowAnyMethod()
                              .AllowCredentials();
                    });
            });

            services.AddControllers()
            .AddNewtonsoftJson(options =>
            {
                options.UseMemberCasing();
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
            services.AddSwaggerGenNewtonsoftSupport();
        }

        public void Configure(IApplicationBuilder app,
                              IWebHostEnvironment env,
                              ILoggerFactory loggerFactory, ISchedulingHelper schedulingHelper)
        {
            loggerFactory.AddFile(Configuration.GetSection("Logging:PathFormat").Value,
                outputTemplate: Configuration.GetSection("Logging:OutputTemplate").Value);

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

             app.UseCors("AllowLocalhost");

            //schedulingHelper.RunCronJobs();

            app.UseHttpsRedirection();

            //Resources - If Resources Folder Not Exist On Server Then Create It
            if (!Directory.Exists(Path.Combine(env.ContentRootPath, "Resources")))
                Directory.CreateDirectory(Path.Combine(env.ContentRootPath, "Resources"));

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath, "Resources")),
                RequestPath = "/Resources"
            });

            

            app.UseRouting();

            app.UseCors(options => options.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                Authorization = new[] { new AllowAllDashboardAuthFilter() }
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
            });
        }
    }
}
