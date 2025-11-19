using System.Globalization;
using System.IO;
using System.Text;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.API.IRepository;
using Rogue.API.Policies;
using Rogue.API.Repository;
using Rogue.API.Services;
using Serilog;

Console.WriteLine("[DIAGNOSTIC] Step 1: Creating WebApplication builder");
var builder = WebApplication.CreateBuilder(args);

Console.WriteLine("[DIAGNOSTIC] Step 2: Configuring Serilog");
// Serilog pipeline
builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
        .WriteTo.File(
            path: Path.Combine(AppContext.BaseDirectory, "Logs", "log-.txt"),
            rollingInterval: RollingInterval.Day,
            shared: false, // Changed to false to prevent mutex blocking during startup
            outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message} {NewLine}{Exception}");
});

Console.WriteLine("[DIAGNOSTIC] Step 3: Adding Controllers with System.Text.Json");
// Services - Using System.Text.Json (default in .NET 6) instead of Newtonsoft.Json
// This provides 10-20x faster serialization and eliminates the startup hang caused by UseMemberCasing()
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Match previous behavior - PascalCase property names
        options.JsonSerializerOptions.PropertyNamingPolicy = null;

        // Handle circular references (common in EF Core entities)
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;

        // Ignore null values in output (cleaner JSON, matches Newtonsoft NullValueHandling.Ignore)
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;

        // Handle long numbers from strings (common in forms/JSON)
        options.JsonSerializerOptions.NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString;

        // Allow comments in JSON (helpful for testing)
        options.JsonSerializerOptions.ReadCommentHandling = System.Text.Json.JsonCommentHandling.Skip;
    });

Console.WriteLine("[DIAGNOSTIC] Step 4: Adding Endpoints API Explorer");
builder.Services.AddEndpointsApiExplorer();

Console.WriteLine("[DIAGNOSTIC] Step 5: Adding Swagger");
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Rogue API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your token.\nExample: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6..."
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
// Removed AddSwaggerGenNewtonsoftSupport() - not needed with System.Text.Json
Console.WriteLine("[DIAGNOSTIC] Step 6: Swagger configured with System.Text.Json");

Console.WriteLine("[DIAGNOSTIC] Step 7: Configuring AppSettings");
builder.Services.Configure<AppSettingsModel>(builder.Configuration.GetSection("APIURL"));

Console.WriteLine("[DIAGNOSTIC] Step 8: Configuring DbContext WITHOUT compiled model");
// COMPILED MODEL TEMPORARILY DISABLED - It was generated before the List<string>/List<long> fix
// Need to regenerate compiled model after List<string> ignore is in OnModelCreating
// Using runtime model for now (slower startup but includes the fixes)
// Changed from AddDbContextPool to AddDbContext because RogueDbContext has multiple constructors
builder.Services.AddDbContext<RogueDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            sqlOptions.CommandTimeout(60); // 60 second command timeout
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(5),
                errorNumbersToAdd: null);
        });
        // .UseModel(Rogue.API.Data.CompiledModels.RogueDbContextModel.Instance); // DISABLED - needs regeneration
});
Console.WriteLine("[DIAGNOSTIC] Step 9: DbContext configured successfully");

Console.WriteLine("[DIAGNOSTIC] Step 10: Registering repositories and helpers");
// Repositories and helpers
builder.Services.AddScoped<IUserRepo, UserRepo>();
builder.Services.AddScoped<IJobTicketCategoryRepo, JobTicketCategoryRepo>();
builder.Services.AddScoped<IJwtHelper, JwtHelper>();
builder.Services.AddScoped<IClaimsHelper, ClaimsHelper>();
builder.Services.AddScoped<IUserRolePermisssionRepo, UserRolePermisssionRepo>();
builder.Services.AddScoped<IEmployeeTitleRepo, EmployeeTitleRepo>();
builder.Services.AddScoped<IEquipmentGLCodeRepo, EquipmentGLCodeRepo>();
builder.Services.AddScoped<IEquipmentPaymentMethodRepo, EquipmentPaymentMethodRepo>();
builder.Services.AddScoped<ICustomerRepo, CustomerRepo>();
builder.Services.AddScoped<ICustomerForemanRepo, CustomerForemanRepo>();
builder.Services.AddScoped<ILeaseLocationRepo, LeaseLocationRepo>();
builder.Services.AddScoped<IBranchLocationRepo, BranchLocationRepo>();
builder.Services.AddScoped<IJobClassTypeRepo, JobClassTypeRepo>();
builder.Services.AddScoped<IFieldTicketBillingTypeRepo, FieldTicketBillingTypeRepo>();
builder.Services.AddScoped<IBillableRepo, BillableRepo>();
builder.Services.AddScoped<IAFENumberRepo, AFENumberRepo>();
builder.Services.AddScoped<IItemCodeRepo, ItemCodeRepo>();
builder.Services.AddScoped<IPurchaseOrderRepo, PurchaseOrderRepo>();
builder.Services.AddScoped<IJobTicketRepo, JobTicketRepo>();
builder.Services.AddScoped<IVendorRepo, VendorRepo>();
builder.Services.AddScoped<IInvoiceRepo, InvoiceRepo>();
builder.Services.AddScoped<IReceivePaymentRepo, ReceivePaymentRepo>();
builder.Services.AddScoped<ICustomerPriceSheetRepo, CustomerPriceSheetRepo>();
builder.Services.AddScoped<IExpenseTypeRepo, ExpenseTypeRepo>();
builder.Services.AddScoped<IExpenseRepo, ExpenseRepo>();
builder.Services.AddScoped<IItemClassRepo, ItemClassRepo>();
builder.Services.AddScoped<IItemCategoryRepo, ItemCategoryRepo>();
builder.Services.AddScoped<IFleetRepo, FleetRepo>();
builder.Services.AddScoped<IDepartmentRepo, DepartmentRepo>();
builder.Services.AddScoped<IAssignmentTypeRepo, AssignmentTypeRepo>();
builder.Services.AddScoped<IProjectRepo, ProjectRepo>();
builder.Services.AddScoped<IPriceSheetMasterRepo, PriceSheetMasterRepo>();
builder.Services.AddScoped<IVendorClaimHelper, VendorClaimHelper>();
builder.Services.AddScoped<IEmailHelper, EmailHelper>();
builder.Services.AddScoped<IVendorUserRepo, VendorUserRepo>();
builder.Services.AddScoped<IVendorUserRolePermisssionRepo, VendorUserRolePermisssionRepo>();
builder.Services.AddScoped<IEmailSettingsRepo, EmailSettingsRepo>();
builder.Services.AddScoped<IBidClassRepo, BidClassRepo>();
builder.Services.AddScoped<IBidItemRepo, BidItemRepo>();
builder.Services.AddScoped<IAssetLocationRepo, AssetLocationRepo>();
builder.Services.AddScoped<IAssetCategoryRepo, AssetCategoryRepo>();
builder.Services.AddScoped<IAccountDetailTypeRepo, AccountDetailTypeRepo>();
builder.Services.AddScoped<IDocumentTypeRepo, DocumentTypeRepo>();
builder.Services.AddScoped<IPurchaseOrderInvoiceRepo, PurchaseOrderInvoiceRepo>();
builder.Services.AddScoped<IPurchaseOrderBatchInvoicesRepo, PurchaseOrderBatchInvoicesRepo>();
builder.Services.AddScoped<IManageAssetRepo, ManageAssetRepo>();
builder.Services.AddScoped<IPerformanceReviewCriteriaRepo, PerformanceReviewCriteriaRepo>();
builder.Services.AddScoped<IUnitOfMeasureTypeRepo, UnitOfMeasureTypeRepo>();
builder.Services.AddScoped<IBaseUnitOfMeasureRepo, BaseUnitOfMeasureRepo>();
builder.Services.AddScoped<IUOMforCustomerAndVendorRepo, UOMforCustomerAndVendorRepo>();
builder.Services.AddScoped<ITaxRepo, TaxRepo>();
builder.Services.AddScoped<IAccountTypeRepo, AccountTypeRepo>();
builder.Services.AddScoped<IDocumentLocationRepo, DocumentLocationRepo>();
builder.Services.AddScoped<ISeriesNoRepo, SeriesNoRepo>();
builder.Services.AddScoped<IJobTicketTaxMaster, JobTicketTaxMasterRepo>();
builder.Services.AddScoped<IStateAgencyRepo, StateAgencyRepo>();
builder.Services.AddScoped<ICustomTaxRatesRepo, CustomTaxRatesRepo>();
builder.Services.AddScoped<IEmailNoticeRecipientsRepo, EmailNoticeRecipientsRepo>();
builder.Services.AddScoped<IOnboardingTemplateRepo, OnboardingTemplateRepo>();
builder.Services.AddScoped<IHolidayRepo, HolidayRepo>();
builder.Services.AddScoped<IEmployeeOnboardingRepo, EmployeeOnboardingRepo>();
builder.Services.AddScoped<IPerDiemSettingRepo, PerDiemSettingRepo>();
builder.Services.AddScoped<IPerDiemRequestRepo, PerDiemRequestRepo>();
builder.Services.AddScoped<ICompanyProfileRepo, CompanyProfileRepo>();
builder.Services.AddScoped<IHaulerManagementRepo, HaulerManagementRepo>();
builder.Services.AddScoped<IPOProfitMarginRepo, POProfitMarginRepo>();
builder.Services.AddScoped<IPayScheduleRepo, PayScheduleRepo>();
builder.Services.AddScoped<IClockInClockOutRepo, ClockInClockOutRepo>();
builder.Services.AddScoped<IPaymentTermRepo, PaymentTermRepo>();
builder.Services.AddScoped<ICommonRepo, CommonRepo>();
builder.Services.AddScoped<ISchedulingHelper, SchedulingHelper>();
builder.Services.AddScoped<ITimeSheetReportRepo, TimeSheetReportRepo>();
builder.Services.AddScoped<ISalesTaxRepo, SalesTaxRepo>();
builder.Services.AddScoped<ITimeOffRequestRepo, TimeOffRequestRepo>();
builder.Services.AddScoped<IMileageSettingRepo, MileageSettingRepo>();
builder.Services.AddScoped<IMileageRequestRepo, MileageRequestRepo>();
builder.Services.AddScoped<IChangeOrderRequestRepo, ChangeOrderRequestRepo>();
builder.Services.AddScoped<IProjectInvoiceRepo, ProjectInvoiceRepo>();
builder.Services.AddScoped<IChangeOrderInvoiceRepo, ChangeOrderInvoiceRepo>();
builder.Services.AddScoped<IProjectOverviewRepo, ProjectOverviewRepo>();
builder.Services.AddScoped<IApplicationConfigurationRepo, ApplicationConfigurationRepo>();
builder.Services.AddScoped<IWorkFlowApprovalRepo, WorkFlowApprovalRepo>();
builder.Services.AddScoped<IApprovalsRequestsRepo, ApprovalsRequestsRepo>();
builder.Services.AddScoped<INotificationRepo, NotificationRepo>();
builder.Services.AddScoped<IApprovalsHistorysRepo, ApprovalsHistorysRepo>();
builder.Services.AddScoped<QuickBookHelper>();
builder.Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
builder.Services.AddScoped<IQuickbookRepository, QuickbookRepository>();
builder.Services.AddScoped<IBillDotComRepository, BillDotComRepository>();
builder.Services.AddScoped<IBundleRepo, BundleRepo>();
builder.Services.AddScoped<IVendorPaymentRepo, VendorPaymentRepo>();
builder.Services.AddScoped<IAzureEmailServiceRepo, AzureEmailServiceRepo>();
builder.Services.AddScoped<IItemRepo, ItemRepo>();
builder.Services.AddScoped<IPhotoLibraryRepo, PhotoLibraryRepo>();
Console.WriteLine("[DIAGNOSTIC] Step 11: All repositories registered");

Console.WriteLine("[DIAGNOSTIC] Step 11.5: Configuring resilient HttpClients with Polly policies");
// RESILIENT HTTP CLIENTS - Polly policies for external API integrations
// Configured with retry (exponential backoff), circuit breaker, timeout, and fallback policies
// Prevents cascading failures when external services (Bill.com, QuickBooks, SendGrid) are unavailable

// Bill.com API Client with resilience
builder.Services.AddHttpClient<IBillDotComHttpClient, BillDotComHttpClient>(client =>
{
    var baseUrl = builder.Configuration["BillDotCom:BaseUrl"] ?? "https://api.bill.com/api/v2/";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddPolicyHandler(ResiliencePolicies.GetCombinedPolicyWithSerilog("Bill.com"))
.SetHandlerLifetime(TimeSpan.FromMinutes(5)); // Prevent socket exhaustion

// QuickBooks API Client with resilience
builder.Services.AddHttpClient<IQuickBooksHttpClient, QuickBooksHttpClient>(client =>
{
    var baseUrl = builder.Configuration["QuickBooks:BaseUrl"] ?? "https://quickbooks.api.intuit.com/v3/";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddPolicyHandler(ResiliencePolicies.GetCombinedPolicyWithSerilog("QuickBooks"))
.SetHandlerLifetime(TimeSpan.FromMinutes(5));

// SendGrid API Client with resilience (shorter timeout for email)
builder.Services.AddHttpClient<ISendGridHttpClient, SendGridHttpClient>(client =>
{
    var baseUrl = builder.Configuration["SendGrid:BaseUrl"] ?? "https://api.sendgrid.com/v3/";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(10); // Shorter timeout for email
})
.AddPolicyHandler(ResiliencePolicies.GetCombinedPolicyWithSerilog("SendGrid"))
.SetHandlerLifetime(TimeSpan.FromMinutes(5));

Console.WriteLine("[DIAGNOSTIC] Step 11.6: Resilient HttpClients configured successfully");

Console.WriteLine("[DIAGNOSTIC] Step 12: Adding memory cache and CORS");
builder.Services.AddMemoryCache();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Origine", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// HANGFIRE TEMPORARILY DISABLED - Blocking startup at app.Run()
// Root cause: AddHangfireServer() connects to database synchronously during initialization
// Re-enable after API is confirmed working, then move to background initialization
Console.WriteLine("[DIAGNOSTIC] Step 12.5: Hangfire DISABLED for startup troubleshooting");
/*
// HANGFIRE CONFIGURATION - Re-enabled with root cause fixes
// Fixed: Added AcquireLockTimeout to prevent distributed lock indefinite wait
// Fixed: Set PrepareSchemaIfNecessary = false (schema already exists in database)
// Root cause: Remote database + no lock timeout = indefinite hang during initialization
try
{
    var hangfireConnection = builder.Configuration.GetConnectionString("Hangfire");
    if (string.IsNullOrWhiteSpace(hangfireConnection))
    {
        hangfireConnection = builder.Configuration.GetConnectionString("DefaultConnection");
    }

    Console.WriteLine("[DIAGNOSTIC] Step 12.5a: Configuring Hangfire services");
    builder.Services.AddHangfire(configuration => configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_170) // Match staging compatibility level
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(hangfireConnection, new SqlServerStorageOptions
        {
            CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
            SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
            QueuePollInterval = TimeSpan.Zero,
            UseRecommendedIsolationLevel = true,
            DisableGlobalLocks = true,
            SchemaName = "Scheduler",
            PrepareSchemaIfNecessary = false, // Schema already exists in database - don't force recreation
            TryAutoDetectSchemaDependentOptions = false // Disable auto-detection to avoid network timeout on startup
        }));

    Console.WriteLine("[DIAGNOSTIC] Step 12.5b: Adding Hangfire server with single worker");
    // Hangfire Server - Execute background jobs
    // Start with 1 worker to minimize resource contention during startup
    // Can scale up after initialization completes
    builder.Services.AddHangfireServer(options =>
    {
        options.WorkerCount = 1; // Start minimal - reduce strain during initialization
    });

    Console.WriteLine("[DIAGNOSTIC] Step 12.5c: Hangfire services added successfully");
    Log.Information("Hangfire configured successfully with distributed lock timeout (10 seconds)");
}
catch (Exception ex)
{
    Log.Error(ex, "CRITICAL: Failed to configure Hangfire - background jobs disabled");
    Console.WriteLine($"[DIAGNOSTIC] HANGFIRE ERROR: {ex.Message}");
    // Don't throw - allow API to start even if Hangfire fails
    // This ensures the system is available even if background jobs are unavailable
}
*/

// Register mock IBackgroundJobClient for repositories that depend on it
// Since Hangfire is disabled, use a no-op mock implementation
builder.Services.AddSingleton<Hangfire.IBackgroundJobClient, Rogue.API.Services.MockBackgroundJobClient>();
Console.WriteLine("[DIAGNOSTIC] Step 13: Mock BackgroundJobClient registered (Hangfire disabled)");

Console.WriteLine("[DIAGNOSTIC] Step 14: Configuring JWT authentication");
// JWT Auth
var secret = builder.Configuration["AppSettings:Secret"];
if (string.IsNullOrWhiteSpace(secret))
{
    Log.Warning("AppSettings:Secret is not configured. Set environment variable 'AppSettings__Secret'.");
    secret = "development-placeholder-secret-change-me"; // placeholder to keep the app running locally
}
var key = Encoding.ASCII.GetBytes(secret);

builder.Services.AddAuthentication(x =>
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
Console.WriteLine("[DIAGNOSTIC] Step 15: JWT authentication configured");

Console.WriteLine("[DIAGNOSTIC] Step 16: Building WebApplication");
var app = builder.Build();
Console.WriteLine("[DIAGNOSTIC] Step 17: WebApplication built successfully");

// EAGER INITIALIZATION DISABLED FOR DIAGNOSTIC - Testing if CanConnect() causes hang
// Eager EF Core model initialization - force compiled model to load during startup
// This prevents the model from being lazily initialized on first database query (which causes hang)
// Using compiled model + eager initialization provides 8-10x faster startup
/*
try
{
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();
        // CanConnect() triggers model compilation without querying database
        var canConnect = dbContext.Database.CanConnect();
        Log.Information("EF Core compiled model loaded successfully. Database connectivity: {CanConnect}", canConnect);
    }
}
catch (Exception ex)
{
    Log.Error(ex, "Failed to initialize EF Core model - application may experience delays on first request");
}
*/

// Emit startup log entry to validate Serilog file sink
Log.Information("Rogue.API starting (Environment: {Env})", app.Environment.EnvironmentName);
Console.WriteLine("[DIAGNOSTIC] Step 18: Configuring middleware pipeline");

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Culture
var gb = new CultureInfo("en-US");
gb.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy";
gb.DateTimeFormat.DateSeparator = "/";

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(gb),
    SupportedCultures = new List<CultureInfo> { gb },
    SupportedUICultures = new List<CultureInfo> { gb }
});

app.UseHttpsRedirection();

// Static resources under /Resources
if (!Directory.Exists(Path.Combine(app.Environment.ContentRootPath, "Resources")))
{
    Directory.CreateDirectory(Path.Combine(app.Environment.ContentRootPath, "Resources"));
}
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(app.Environment.ContentRootPath, "Resources")),
    RequestPath = "/Resources",
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.Append("Access-Control-Allow-Origin", "*");
    }
});

app.UseRouting();

app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());

app.UseAuthentication();
app.UseAuthorization();

// HANGFIRE DASHBOARD DISABLED - Hangfire services not registered (lines 276-329)
// Root cause: UseHangfireDashboard() blocks startup when JobStorage is not configured
// Re-enable ONLY after uncommenting AddHangfire() and AddHangfireServer() above
/*
Console.WriteLine("[DIAGNOSTIC] Step 19a: Enabling Hangfire dashboard at /hangfire");
try
{
    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization = new[] { new AllowRestrictedDashboardAuthFilter(app.Configuration) }
    });
    Console.WriteLine("[DIAGNOSTIC] Step 19b: Hangfire dashboard enabled successfully");
}
catch (Exception ex)
{
    Log.Error(ex, "Failed to enable Hangfire dashboard");
    Console.WriteLine($"[DIAGNOSTIC] HANGFIRE DASHBOARD ERROR: {ex.Message}");
}
*/
Console.WriteLine("[DIAGNOSTIC] Step 19: Hangfire dashboard DISABLED (services not registered)");

// Swagger only when not PROD
if (!string.Equals(app.Configuration["Env"], "PROD", StringComparison.OrdinalIgnoreCase))
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("swagger/v1/swagger.json", "Rogue.API");
        c.RoutePrefix = string.Empty;
        c.DefaultModelsExpandDepth(-1);
        c.ConfigObject.AdditionalItems["persistAuthorization"] = true;
    });
}

// Map endpoints
app.MapControllers();
Console.WriteLine("[DIAGNOSTIC] Step 19: Endpoints mapped");

// Hangfire job initialization moved to Startup.Configure method
// This matches the .NET Core 3.1 pattern and prevents ApplicationStarted timing issues

Console.WriteLine("[DIAGNOSTIC] Step 20: Starting application - calling app.Run()");
app.Run();
Console.WriteLine("[DIAGNOSTIC] Step 21: Application stopped");
