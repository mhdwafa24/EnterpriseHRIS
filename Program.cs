using EnterpriseHRIS.Data;
using EnterpriseHRIS.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Data Protection Keys in Local Workspace
var keysDir = Path.Combine(builder.Environment.ContentRootPath, "temp_keys");
Directory.CreateDirectory(keysDir);
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysDir));

// 2. Database Configuration
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=enterprise_hris.db"));

// 3. HTTP & Session Context
builder.Services.AddHttpContextAccessor();

// 4. Domain Services
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IApprovalService, ApprovalService>();
builder.Services.AddScoped<IPayrollService, PayrollService>();
builder.Services.AddScoped<ISystemQaService, SystemQaService>();

// 5. Web & Razor
builder.Services.AddRazorPages();
builder.Services.AddControllers();

var app = builder.Build();

// 6. Automatic Safe DB Initialization
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Initialize(context);
}

// 7. Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // app.UseHsts();
}

// app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 8. Authentication Gatekeeper Middleware: Enforce Login on all protected routes
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value?.ToLower() ?? "/";

    // Allow public routes
    bool isPublic = path.StartsWith("/login") ||
                    path.StartsWith("/logout") ||
                    path.StartsWith("/api/auth") ||
                    path.StartsWith("/css") ||
                    path.StartsWith("/js") ||
                    path.StartsWith("/images") ||
                    path.StartsWith("/uploads") ||
                    path.StartsWith("/favicon.ico");

    if (!isPublic)
    {
        // Check if session cookie exists
        if (!context.Request.Cookies.ContainsKey("HRIS_ACTIVE_USER") ||
            string.IsNullOrWhiteSpace(context.Request.Cookies["HRIS_ACTIVE_USER"]))
        {
            var returnUrl = context.Request.Path + context.Request.QueryString;
            if (string.IsNullOrEmpty(context.Request.Path.Value) || context.Request.Path.Value == "/")
            {
                context.Response.Redirect("/Login");
            }
            else
            {
                context.Response.Redirect($"/Login?returnUrl={Uri.EscapeDataString(returnUrl)}");
            }
            return;
        }
    }

    await next();
});

app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();

if (args.Contains("--qa"))
{
    using var scope = app.Services.CreateScope();
    var qaService = scope.ServiceProvider.GetRequiredService<ISystemQaService>();
    var results = await qaService.RunAllBusinessRuleTestsAsync();
    Console.WriteLine("================================================================================");
    Console.WriteLine(" ENTERPRISE HRIS — 10 MANDATORY BUSINESS RULE QA SUITE EXECUTION RESULTS");
    Console.WriteLine("================================================================================");
    int passed = 0;
    foreach (var r in results)
    {
        if (r.Passed) passed++;
        var statusStr = r.Passed ? "[PASSED - 100%]" : "[FAILED]";
        Console.WriteLine($"TEST #{r.TestNumber} [{r.Category}] {r.Name} => {statusStr} ({r.ExecutionTimeMs}ms)");
        Console.WriteLine($"   Expected : {r.Expected}");
        Console.WriteLine($"   Actual   : {r.Actual}");
        Console.WriteLine("--------------------------------------------------------------------------------");
    }
    Console.WriteLine($"SUMMARY: {passed}/{results.Count} TESTS PASSED ({(passed == results.Count ? "100% COMPLIANT - ALL BUSINESS RULES VERIFIED" : "WARNING: SOME TESTS FAILED")})");
    Console.WriteLine("================================================================================");
    return;
}

app.Run();
