using CropManagement.DAL.Database;
using Microsoft.EntityFrameworkCore;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.BLL.Service.Impelementation;
using CropManagement.DAL.Repo.Abstraction;
using CropManagement.DAL.Repo.Impelementation;
using CropManagement.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Authorization;
using CropManagement.BLL.Interfaces;
using CropManagement.BLL.Settings;
using CropManagement.PL.Hubs;
using CropManagement.PL.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AuthorizeFilter());
});

builder.Services.AddMemoryCache();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddSignalR();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDbContext<CropManagementDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CropManagementConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
})
    .AddEntityFrameworkStores<CropManagementDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;
});

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(
        Path.Combine(builder.Environment.ContentRootPath, "Keys")));

builder.Services.AddScoped<IApprovalRequestRepo, ApprovalRequestRepo>();
builder.Services.AddScoped<IFarmRepo, FarmRepo>();
builder.Services.AddScoped<ICropRepo, CorpRepo>();
builder.Services.AddScoped<ICareOperationRepo, CareOperationRepo>();
builder.Services.AddScoped<IHarvestRecordRepo, HarvestRecordRepo>();
builder.Services.AddScoped<IDashboardRepo, DashboardRepo>();
builder.Services.AddScoped<IHomeRepo, HomeRepo>();
builder.Services.AddScoped<IFarmService, FarmService>();
builder.Services.AddScoped<ICropService, CropService>();
builder.Services.AddScoped<ICareOperationService, CareOperationService>();
builder.Services.AddScoped<IHarvestRecordService, HarvestRecordService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IHomeService, HomeService>();
builder.Services.AddScoped<IMakerCheckerService, MakerCheckerService>();
builder.Services.AddScoped<IAdminActivityNotificationService, AdminActivityNotificationService>();

builder.Services.AddScoped<IDistributorRepo, DistributorRepo>();
builder.Services.AddScoped<IDistributionRepo, DistributionRepo>();
builder.Services.AddScoped<ITraceabilityRepo, TraceabilityRepo>();
builder.Services.AddScoped<IDistributorService, DistributorService>();
builder.Services.AddScoped<IDistributionService, DistributionService>();
builder.Services.AddScoped<ITraceabilityService, TraceabilityService>();
builder.Services.AddScoped<IInsightsRepo, InsightsRepo>();
builder.Services.AddScoped<IInsightsService, InsightsService>();
builder.Services.AddHostedService<HarvestReminderWorker>();
builder.Services.AddScoped<IMapRepo, MapRepo>();
builder.Services.AddScoped<IMapService, MapService>();
builder.Services.AddScoped<IReportsRepo, ReportsRepo>();
builder.Services.AddScoped<IReportsService, ReportsService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<INotificationService, SignalRNotificationService>();
builder.Services.AddScoped<IUserManagementService, UserManagementService>();

var app = builder.Build();
//-------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CropManagementDbContext>();
    context.Database.Migrate();
    SeedData.Initialize(context);
    await IdentitySeed.InitializeAsync(scope.ServiceProvider);
}
//--------------------------------------------------------
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/Home/HttpStatus/{0}");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.MapHub<NotificationHub>("/hubs/notifications");

app.Run();
