using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configuration de la session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Injection de dépendance pour les filtres
builder.Services.AddScoped<CorrectionTodo.Filters.AuthenticationCheckFilter>();
builder.Services.AddScoped<CorrectionTodo.Filters.ThemeCookieFilter>();
builder.Services.AddScoped<CorrectionTodo.Filters.LoggingFilter>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Utilisez UseStaticFiles au lieu de MapStaticAssets

app.UseRouting();

app.UseSession(); // Placer UseSession après UseRouting et avant UseAuthorization

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todos}/{action=Index}/{id?}");


app.Run();

