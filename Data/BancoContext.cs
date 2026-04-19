using Microsoft.EntityFrameworkCore;
using organizadorfinanceiro.Models; // Ajustado aqui

namespace organizadorfinanceiro.Data; // Ajustado aqui

public class BancoContext : DbContext
{
    public BancoContext(DbContextOptions<BancoContext> options) : base(options) { }
    public DbSet<Gasto> Gastos { get; set; }
}
