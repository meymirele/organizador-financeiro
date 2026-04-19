using Microsoft.EntityFrameworkCore;
using organizadorfinanceiro.Data;
using organizadorfinanceiro.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuração do Banco de Dados SQLite
builder.Services.AddDbContext<BancoContext>(options => 
    options.UseSqlite("Data Source=financas.db"));

builder.Services.AddControllersWithViews();

var app = builder.Build();

// 3. Configuração do Pipeline de Requisições (Middleware)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Importante para carregar seu CSS e JS

app.UseRouting();

app.UseAuthorization();

// 4. Rota padrão: Vai direto para o seu Dashboard
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
