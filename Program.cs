using Kanban.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// 👉 Configura HttpClient para consumir a API externa (WebFamilyHome)
builder.Services.AddHttpClient("WebFamilyApi", client =>
{
    client.BaseAddress = new Uri("https://webfamilyhome-production.up.railway.app/api/");
    client.Timeout = TimeSpan.FromSeconds(5);
});

// 👉 Configura autenticação por cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";   // rota de login
        options.LogoutPath = "/Login/Logout"; // rota de logout
        options.AccessDeniedPath = "/Login/Index"; // rota se acesso negado
    });

// Adiciona suporte a controllers e views (MVC)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Middlewares padrão
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// 🚀 Ativa autenticação e autorização
app.UseAuthentication();
app.UseAuthorization();

// 🚀 Rota inicial → redireciona para a API WebFamilyHome
app.MapGet("/", context =>
{
    context.Response.Redirect("https://webfamilyhome-production.up.railway.app/api/validate");
    return Task.CompletedTask;
});

// Mantém suporte a MVC caso queira acessar controllers internos
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
