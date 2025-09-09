using OnlineShopBlazor.Components;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using System.Configuration;
using OnlineShopBlazor.Models.Validations;
using OnlineShopBlazor.Models.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddDbContextFactory<OnlineShopBlazor.Models.Db.OnlineShopContext>();
builder.Services.AddQuickGridEntityFrameworkAdapter();
builder.Services.AddBlazorBootstrap();
builder.Services.AddValidatorsFromAssemblyContaining<UserValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<LoginValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<RecoveryValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<ResetPasswordValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<OrderValidator>();
//--------------------------------------------
// --- Authentication Configuration START ---
builder.Services.AddAuthentication("MyCookieAuth") // Use a specific scheme name
    .AddCookie("MyCookieAuth", options => // Must match scheme name above
    {
        options.Cookie.Name = "OnlineShop.Auth";
        options.LoginPath = "/login"; // Page users are sent to when they need to log in
        options.ExpireTimeSpan = TimeSpan.FromDays(30); // Cookie expiration
    });

builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<LoginService>();
builder.Services.AddRazorPages();
//--------------------------------------------
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseMigrationsEndPoint();
}

app.UseHttpsRedirection();




app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
//-------------run razor pages-------------------
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.UseAntiforgery();
//-----------------------------------------------
app.Run();
