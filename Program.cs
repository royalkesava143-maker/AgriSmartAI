using Microsoft.EntityFrameworkCore;
using AgriSmartAI.Data;
using System.Globalization;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resources";
});

builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();

var app = builder.Build();
var supportedCultures = new[]
{
    new CultureInfo("en-IN"),
    new CultureInfo("te-IN"),
    new CultureInfo("hi-IN"),
    new CultureInfo("ta-IN"),
    new CultureInfo("kn-IN"),
    new CultureInfo("ml-IN"),
    new CultureInfo("mr-IN"),
    new CultureInfo("bn-IN"),
    new CultureInfo("gu-IN"),
    new CultureInfo("pa-IN"),
    new CultureInfo("or-IN"),
    new CultureInfo("as-IN"),
    new CultureInfo("ur-IN")
};

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-IN"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};

app.UseRequestLocalization(localizationOptions);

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
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
