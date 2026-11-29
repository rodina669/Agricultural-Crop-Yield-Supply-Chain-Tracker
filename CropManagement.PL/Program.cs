using CropManagement.DAL.Database;
using Microsoft.EntityFrameworkCore;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.BLL.Service.Impelementation;
using CropManagement.DAL.Repo.Abstraction;
using CropManagement.DAL.Repo.Impelementation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<CropManagementDbContext>();
builder.Services.AddScoped<IApprovalRequestRepo, ApprovalRequestRepo>();
builder.Services.AddScoped<IFarmService, FarmService>();
builder.Services.AddScoped<ICropService, CropService>();
builder.Services.AddScoped<IMakerCheckerService, MakerCheckerService>();

builder.Services.AddScoped<IDistributorRepo, DistributorRepo>();
builder.Services.AddScoped<IDistributionRepo, DistributionRepo>();
builder.Services.AddScoped<ITraceabilityRepo, TraceabilityRepo>();
builder.Services.AddScoped<IDistributorService, DistributorService>();
builder.Services.AddScoped<IDistributionService, DistributionService>();
builder.Services.AddScoped<ITraceabilityService, TraceabilityService>();

var app = builder.Build();
//-------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var context = new CropManagementDbContext();

    context.Database.Migrate();

    SeedData.Initialize(context);
}
//--------------------------------------------------------
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
