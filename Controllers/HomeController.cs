using Microsoft.AspNetCore.Mvc;
using organizadorfinanceiro.Data;
using organizadorfinanceiro.Models;

namespace organizadorfinanceiro.Controllers;

public class HomeController : Controller
{
    private readonly BancoContext _db;
    public HomeController(BancoContext db) => _db = db;

    public IActionResult Index()
    {
        var lista = _db.Gastos.ToList();
        
        decimal totalSalario = lista.Where(x => x.Tipo == TipoMovimentacao.Entrada).Sum(x => x.Valor);
        decimal totalGastos = lista.Where(x => x.Tipo == TipoMovimentacao.Saida).Sum(x => x.Valor);
        
        ViewBag.TotalSalario = totalSalario;
        ViewBag.TotalGastos = totalGastos;
        ViewBag.Sobra = totalSalario - totalGastos;
        ViewBag.PercentualGasto = totalSalario > 0 ? (totalGastos / totalSalario) * 100 : 0;

        return View(lista.OrderByDescending(x => x.Data).ToList());
    }

    [HttpPost]
    public async Task<IActionResult> Adicionar(Gasto gasto)
    {
        if (ModelState.IsValid)
        {
            _db.Gastos.Add(gasto);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Excluir(int id)
    {
        var item = await _db.Gastos.FindAsync(id);
        if (item != null) { _db.Gastos.Remove(item); await _db.SaveChangesAsync(); }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> ZerarTudo()
    {
        _db.Gastos.RemoveRange(_db.Gastos);
        await _db.SaveChangesAsync();
        return RedirectToAction("Index");
    }
}
