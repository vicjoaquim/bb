using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Comunicacao_e_Assembleias.Data;
using Comunicacao_e_Assembleias.Models;

namespace Comunicacao_e_Assembleias.Controllers
{
    [Authorize]
public class AvisosController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public AvisosController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // Todos veem os avisos
    public IActionResult Index()
    {
        var lista = _db.Avisos
            .Include(a => a.Autor)
            .OrderByDescending(a => a.CriadoEm)
            .ToList();
        return View(lista);
    }

    // Criar aviso — somente ADM e Síndico
    [Authorize(Roles = "Administrador,Sindico")]
    public IActionResult Criar() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Sindico")]
    public IActionResult Criar(Aviso vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = _userManager.GetUserAsync(User).Result;
        vm.AutorId = user!.Id;
        vm.CriadoEm = DateTime.UtcNow;

        _db.Avisos.Add(vm);
        _db.SaveChanges();
        TempData["Sucesso"] = "Aviso publicado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    // Excluir aviso — somente ADM e Síndico
    [Authorize(Roles = "Administrador,Sindico")]
    public IActionResult Excluir(int id)
    {
        var aviso = _db.Avisos.Find(id);
        if (aviso == null) return NotFound();

        _db.Avisos.Remove(aviso);
        _db.SaveChanges();
        TempData["Sucesso"] = "Aviso removido!";
        return RedirectToAction(nameof(Index));
    }
}
}
