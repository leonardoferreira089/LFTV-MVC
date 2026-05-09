using LFTV.Application.Services.Implementations;
using LFTV.Application.Services;
using LFTV.Domain.Interfaces;
using LFTV.Domain.UnitOfWork;
using LFTV.Infrastructure.Data;
using LFTV.Infrastructure.Repositories;
using LFTV.Infrastructure.UnitOfWork;
using LFTV.Web.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Ajout des services
builder.Services.AddDbContext<LFTVDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LFTVDbContext")));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LFTVDbContext")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Enregistrement des repositories
builder.Services.AddScoped<IProgrammeRepository, ProgrammeRepository>();
builder.Services.AddScoped<IEmissionRepository, EmissionRepository>();

// Enregistrement du Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Enregistrement des services
builder.Services.AddScoped<IProgrammeService, ProgrammeService>();
builder.Services.AddScoped<IEmissionService, EmissionService>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// Configurez le pipeline de requête HTTP.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();