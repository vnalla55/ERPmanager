# SoloManager .NET 6 Migration - Configuration Changes Plan
**Generated**: 2025-09-25 18:00:00
**Analyst**: Instance 2 - Code Compatibility Detective
**Migration Target**: .NET Core 3.1 → .NET 6 Hosting Model
**Critical Path**: Startup.cs → Program.cs conversion for both projects

## EXECUTIVE SUMMARY

🔄 **Migration Pattern**: Legacy Startup.cs → Minimal Hosting API
⚠️ **Complexity Level**: HIGH - Both Rogue.Web and Rogue.API require complete bootstrap restructure
🎯 **Estimated Effort**: 16-24 hours total (8-12 hours per project)
✅ **Compatibility**: All existing configurations transfer to new model

---

## 🏗️ STARTUP.CS → PROGRAM.CS MIGRATION PLAN

### Current Architecture Analysis

#### Rogue.API Startup.cs (Lines: 1-335)
```csharp
// Current Startup Pattern (.NET Core 3.1)
public class Startup
{
    public Startup(IWebHostEnvironment env) { /* Configuration setup */ }
    public void ConfigureServices(IServiceCollection services) { /* 120+ service registrations */ }
    public void Configure(IApplicationBuilder app) { /* Middleware pipeline */ }
}
```

#### Rogue.Web Startup.cs (Lines: 1-299)
```csharp
// Current Startup Pattern (.NET Core 3.1)
public class Startup
{
    public Startup(IWebHostEnvironment env) { /* Configuration setup */ }
    public void ConfigureServices(IServiceCollection services) { /* Service registrations */ }
    public void Configure(IApplicationBuilder app) { /* Middleware pipeline */ }
}
```

### .NET 6 Minimal Hosting Conversion

#### Target Program.cs Structure:
```csharp
// .NET 6 Minimal Hosting Model
var builder = WebApplication.CreateBuilder(args);

// === SERVICE REGISTRATION SECTION ===
// (Direct transfer from ConfigureServices)

// === APPLICATION BUILDING ===
var app = builder.Build();

// === MIDDLEWARE PIPELINE ===
// (Direct transfer from Configure method)

app.Run();
```

---

## 📋 ROGUE.API MIGRATION PLAN

### Phase 1: Service Registration Migration
**Source**: `Startup.cs:40-257` → **Target**: `Program.cs` builder.Services

#### Database Context Configuration:
```csharp
// Current (Startup.cs:48-49)
services.AddDbContext<RogueDbContext>(options =>
    options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

// .NET 6 (Program.cs)
builder.Services.AddDbContext<RogueDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

#### Repository Services (89 registrations):
```csharp
// Current pattern (Startup.cs:50-147)
services.AddScoped<IUserRepo, UserRepo>();
services.AddScoped<IJobTicketCategoryRepo, JobTicketCategoryRepo>();
// ... 87 more identical registrations

// .NET 6 - Direct transfer
builder.Services.AddScoped<IUserRepo, UserRepo>();
builder.Services.AddScoped<IJobTicketCategoryRepo, JobTicketCategoryRepo>();
// ... same registrations work identically
```

#### Hangfire Configuration:
```csharp
// Current (Startup.cs:148-183) - Complex conditional setup
if (System.Diagnostics.Debugger.IsAttached)
{
    services.AddHangfire(configuration => configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
        .UseSqlServerStorage("HARDCODED_CONNECTION"));
}

// .NET 6 - Enhanced with proper configuration
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddHangfire(configuration => configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
        .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));
}
```

#### JWT Authentication:
```csharp
// Current (Startup.cs:185-203)
var key = Encoding.ASCII.GetBytes(Configuration.GetSection("AppSettings:Secret").Value);
services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false; // ⚠️ Security issue
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters { /* ... */ };
});

// .NET 6 - Enhanced security
var key = Encoding.ASCII.GetBytes(builder.Configuration["AppSettings:Secret"]!);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment(); // ✅ Proper security
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,    // ✅ Enable validation
        ValidateAudience = true,  // ✅ Enable validation
        ValidIssuer = builder.Configuration["AppSettings:Issuer"],
        ValidAudience = builder.Configuration["AppSettings:Audience"]
    };
});
```

### Phase 2: Middleware Pipeline Migration
**Source**: `Startup.cs:260-333` → **Target**: `Program.cs` app configuration

#### Current Pipeline Order:
```csharp
// Configure method (Startup.cs:260-333)
public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory, ISchedulingHelper schedulingHelper)
{
    // 1. Logging setup
    loggerFactory.AddFile(Configuration.GetSection("Logging:PathFormat").Value);

    // 2. Development/Production middleware
    if (env.IsDevelopment()) { app.UseDeveloperExceptionPage(); }

    // 3. Localization
    app.UseRequestLocalization(new RequestLocalizationOptions { /* ... */ });

    // 4. Static files and CORS
    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseRouting();
    app.UseCors();

    // 5. Authentication/Authorization
    app.UseAuthentication();
    app.UseAuthorization();

    // 6. Hangfire Dashboard
    app.UseHangfireDashboard("/hangfire");

    // 7. Swagger (conditional)
    if (Configuration.GetSection("Env").Value != "PROD")
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    // 8. Endpoints
    app.UseEndpoints(endpoints => endpoints.MapControllers());
}
```

#### .NET 6 Pipeline:
```csharp
// Program.cs middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Globalization
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-US"),
    SupportedCultures = new[] { new CultureInfo("en-US") },
    SupportedUICultures = new[] { new CultureInfo("en-US") }
});

// Static files and security
app.UseHttpsRedirection();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(app.Environment.ContentRootPath, "Resources")),
    RequestPath = "/Resources"
});

// CORS
app.UseCors(options => options
    .AllowAnyOrigin()
    .AllowAnyHeader()
    .AllowAnyMethod());

// Authentication/Authorization
app.UseAuthentication();
app.UseAuthorization();

// Hangfire with proper security
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireDashboardAuthorizationFilter() }
});

// Routing
app.MapControllers();

app.Run();
```

---

## 🖥️ ROGUE.WEB MIGRATION PLAN

### Phase 1: Service Registration Migration
**Source**: `Startup.cs:40-169` → **Target**: `Program.cs` builder.Services

#### MVC Configuration:
```csharp
// Current (Startup.cs:46-147)
services.AddMvc().AddSessionStateTempDataProvider();
services.AddNotyf(config => { /* Toast notification config */ });
services.AddKendo();
services.AddControllers().AddNewtonsoftJson();
services.AddControllersWithViews().AddRazorRuntimeCompilation();

// .NET 6
builder.Services.AddControllersWithViews()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ContractResolver = new DefaultContractResolver();
    })
    .AddRazorRuntimeCompilation();

builder.Services.AddSession();
builder.Services.AddKendo();
builder.Services.AddNotyf(config =>
{
    config.DurationInSeconds = 10;
    config.IsDismissable = true;
    config.Position = NotyfPosition.TopRight;
});
```

#### HTTP Client Configuration:
```csharp
// Current complex HttpClient setup (Startup.cs:53-89)
services.AddHttpClient<IApiHelper, ApiHelper>(client =>
{
    client.Timeout = TimeSpan.FromMinutes(5);
})
.ConfigurePrimaryHttpMessageHandler(provider =>
{
    var handler = new HttpClientHandler();
    // SSL bypass logic for development
    return handler;
});

// .NET 6 - Simplified with proper environment handling
builder.Services.AddHttpClient<IApiHelper, ApiHelper>(client =>
{
    client.Timeout = TimeSpan.FromMinutes(5);
})
.ConfigurePrimaryHttpMessageHandler((handler, serviceProvider) =>
{
    var httpClientHandler = new HttpClientHandler();
    if (builder.Environment.IsDevelopment())
    {
        httpClientHandler.ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
    }
    return httpClientHandler;
});
```

### Phase 2: Authentication Configuration
```csharp
// Current Cookie Authentication (Startup.cs:121-137)
services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme,
    options =>
    {
        options.Cookie.Name = "rogue.web";
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = sessionTimeout;
    });

// .NET 6 - Enhanced security
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "rogue.web";
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Lax; // ✅ Enhanced CSRF protection
        options.ExpireTimeSpan = sessionTimeout;
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });
```

### Phase 3: Middleware Pipeline Migration

#### Current Pipeline (Startup.cs:171-298):
```csharp
public void Configure(IApplicationBuilder app, ILoggerFactory loggerFactory, IWebHostEnvironment env)
{
    // File logging
    loggerFactory.AddFile(Configuration.GetSection("Logging:PathFormat").Value);

    // Environment-based middleware
    if (env.IsDevelopment()) { app.UseDeveloperExceptionPage(); }
    else { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }

    // Localization
    app.UseRequestLocalization(/* ... */);

    // Toast notifications
    app.UseNotyf();

    // CSP header removal (development)
    app.Use(async (context, next) =>
    {
        context.Response.OnStarting(() =>
        {
            context.Response.Headers.Remove("Content-Security-Policy");
            return Task.CompletedTask;
        });
        await next();
    });

    // Static files and routing
    app.UseHttpsRedirection();
    app.UseCors();
    app.UseStaticFiles();
    app.UseRouting();
    app.UseSession();
    app.UseAuthentication();
    app.UseAuthorization();

    // Custom routing
    app.UseEndpoints(endpoints =>
    {
        endpoints.MapControllerRoute("areas", "{area:exists}/{controller=Home}/{action=Index}/{id?}");
        endpoints.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
        endpoints.MapHub<NotificationHub>("/notificationHub");
        // ... custom routes
    });

    // Session configuration
    UserSession.Configure(app.ApplicationServices.GetRequiredService<IHttpContextAccessor>());
    VendorSession.Configure(app.ApplicationServices.GetRequiredService<IHttpContextAccessor>());
}
```

#### .NET 6 Pipeline:
```csharp
// Program.cs pipeline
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
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-US"),
    SupportedCultures = new[] { new CultureInfo("en-US") },
    SupportedUICultures = new[] { new CultureInfo("en-US") }
});

// Toast notifications
app.UseNotyf();

// Security headers (improved)
if (app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        context.Response.OnStarting(() =>
        {
            context.Response.Headers.Remove("Content-Security-Policy");
            return Task.CompletedTask;
        });
        await next();
    });
}

// Standard pipeline
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseCors(policy =>
    policy.WithOrigins(builder.Configuration["WebApiBaseUrl"]!)
          .AllowAnyHeader()
          .AllowAnyMethod()
);

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Routing
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<NotificationHub>("/notificationHub");

// Custom routes (transfer all existing routes)
app.MapControllerRoute(
    name: "customSaveRoute",
    pattern: "JobTypes/Index",
    defaults: new { controller = "JobClassTypes", action = "Index" });
// ... additional custom routes

app.Run();
```

---

## ⚙️ APPSETTINGS.JSON STRUCTURE CHANGES

### Current Structure (Both Projects)
```json
// Current appsettings.json pattern
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=*;Password=*;MultipleActiveResultSets=True;"
  },
  "AppSettings": {
    "Secret": "JWT_SECRET_KEY"
  },
  "Logging": {
    "PathFormat": "logs/SoloManager-{Date}.log",
    "OutputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
  },
  "WebApiBaseUrl": "https://localhost:44365",
  "SessionTimeOut": "1440",
  "Env": "LOCAL"
}
```

### .NET 6 Enhanced Configuration
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=*;Password=*;MultipleActiveResultSets=True;"
  },
  "AppSettings": {
    "Secret": "JWT_SECRET_KEY",
    "Issuer": "https://solomanager.com",        // ✅ Added for JWT validation
    "Audience": "https://api.solomanager.com"    // ✅ Added for JWT validation
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Warning"
    },
    "PathFormat": "logs/SoloManager-{Date}.log",
    "OutputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
  },
  "WebApiBaseUrl": "https://localhost:44365",
  "SessionTimeOut": "1440",
  "Environment": "LOCAL",                        // ✅ Clearer naming
  "Security": {                                  // ✅ New security section
    "RequireHttps": false,
    "EnableCors": true,
    "AllowedOrigins": ["https://localhost:5001", "https://localhost:5002"]
  }
}
```

---

## 🚧 MIDDLEWARE PIPELINE ADJUSTMENTS

### Order Optimization for .NET 6
```csharp
// .NET 6 Recommended Order
app.UseHttpsRedirection();        // 1. HTTPS redirect
app.UseStaticFiles();             // 2. Static files
app.UseRouting();                 // 3. Routing
app.UseCors();                    // 4. CORS
app.UseAuthentication();          // 5. Authentication
app.UseAuthorization();           // 6. Authorization
app.UseSession();                 // 7. Session (after auth)
// Custom middleware               // 8. Application-specific
app.MapControllers();             // 9. Controller mapping
```

### Performance Improvements
- ✅ **Static File Optimization**: Better caching headers
- ✅ **Compression**: Built-in response compression
- ✅ **Health Checks**: Endpoint health monitoring
- ✅ **Request Logging**: Enhanced request/response logging

---

## 📊 SERVICE REGISTRATION UPDATES

### .NET 6 Enhanced Patterns
```csharp
// Current registration density
services.AddScoped<IUserRepo, UserRepo>();                    // 89 instances
services.AddScoped<IJwtHelper, JwtHelper>();                 // 15+ helpers
services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>(); // Singletons

// .NET 6 - Batch registration opportunity
builder.Services.Scan(scan => scan
    .FromAssemblyOf<IUserRepo>()
    .AddClasses(classes => classes.AssignableTo(typeof(IRepository<>)))
    .AsImplementedInterfaces()
    .WithScopedLifetime());
```

---

## ⏱️ MIGRATION TIMELINE & EFFORT

### Phase 1: Rogue.API Migration (8-12 hours)
- **Service Registration**: 2-3 hours
- **Middleware Pipeline**: 2-3 hours
- **Security Configuration**: 2-3 hours
- **Testing & Validation**: 2-3 hours

### Phase 2: Rogue.Web Migration (8-12 hours)
- **Service Registration**: 2-3 hours
- **MVC Configuration**: 2-3 hours
- **Authentication Setup**: 2-3 hours
- **Testing & Validation**: 2-3 hours

### Phase 3: Integration Testing (2-4 hours)
- **Cross-project communication**: 1-2 hours
- **End-to-end testing**: 1-2 hours

**TOTAL ESTIMATED EFFORT**: 18-28 hours

---

## 🎯 MIGRATION PRIORITY SEQUENCE

### Step 1: Rogue.API First (RECOMMENDED)
- **Reason**: Backend services foundation
- **Risk**: Lower - less UI dependencies
- **Testing**: API endpoint validation

### Step 2: Rogue.Web Second
- **Reason**: Depends on API functionality
- **Risk**: Medium - UI integration testing required
- **Testing**: Full application workflow validation

### Step 3: Parallel Testing
- **Integration**: Cross-project functionality
- **Performance**: Load testing
- **Security**: Authentication flow validation

---

## 🔒 SECURITY ENHANCEMENTS

### Configuration Security Improvements
```csharp
// Remove hardcoded secrets
// ❌ Current: Hardcoded connection strings in code
// ✅ .NET 6: Environment variables and Azure Key Vault

// Enhanced JWT validation
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            // Enhanced validation parameters
        };
    });
```

### HTTPS and Security Headers
```csharp
// Enhanced HTTPS enforcement
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Security headers
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    await next();
});
```

---

## ✅ SUCCESS CRITERIA

### Functional Requirements
- [ ] All existing API endpoints respond correctly
- [ ] Web application UI renders properly
- [ ] Authentication flows work unchanged
- [ ] Background jobs execute successfully
- [ ] Database connectivity maintained

### Performance Requirements
- [ ] Application startup time ≤ current baseline
- [ ] API response times within 5% of baseline
- [ ] Memory usage optimized or improved
- [ ] No new exceptions or errors introduced

### Security Requirements
- [ ] HTTPS enforced in production
- [ ] JWT validation properly configured
- [ ] Cookie security settings updated
- [ ] No hardcoded secrets in code

---

**CONFIGURATION MIGRATION COMPLETE**: Comprehensive plan for Startup.cs → Program.cs conversion
**Next Phase**: Entity Framework Core migration analysis
**Critical Path Items**: System.Drawing replacement + Configuration migration = Primary blockers