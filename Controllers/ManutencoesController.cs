using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Comunicacao_e_Assembleias.Data;
using Comunicacao_e_Assembleias.Models;
using System.Linq;

namespace Comunicacao_e_Assembleias.Controllers
{
[Authorize]
public class ManutencoesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public ManutencoesController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public IActionResult Index()
    {
        var lista = _db.Manutencoes
            .Include(m => m.Autor)
            .OrderBy(m => m.DataInicio)
            .ToList();
        return View(lista);
    }

    [Authorize(Roles = "Administrador,Sindico")]
    public IActionResult Criar() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Sindico")]
    public IActionResult Criar(Manutencao m)
    {
        if (!ModelState.IsValid) return View(m);

        var user = _userManager.GetUserAsync(User).Result;
        m.AutorId = user!.Id;

        _db.Manutencoes.Add(m);
        _db.SaveChanges();

        TempData["Sucesso"] = "Manutenção adicionada!";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrador,Sindico")]
    public IActionResult Excluir(int id)
    {
        var item = _db.Manutencoes.Find(id);
        if (item == null) return NotFound();

        _db.Manutencoes.Remove(item);
        _db.SaveChanges();
        TempData["Sucesso"] = "Manutenção removida!";
        return RedirectToAction(nameof(Index));
    }
}

}
