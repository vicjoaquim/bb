using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Comunicacao_e_Assembleias.Data;
using Comunicacao_e_Assembleias.Models;

namespace Comunicacao_e_Assembleias.Controllers
{
    [Authorize]
    public class AssembleiasController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public AssembleiasController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public IActionResult Index()
        {
            var lista = _db.AssembleiaPosts
                .Include(a => a.Autor)
                .OrderByDescending(a => a.CriadoEm)
                .ToList();
            return View(lista);
        }

        [Authorize(Roles = "Sindico,Administrador")]
        public IActionResult Criar() => View();

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Sindico,Administrador")]
        public IActionResult Criar(AssembleiaPost vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = _userManager.GetUserAsync(User).Result;
            vm.AutorId = user!.Id;
            vm.CriadoEm = DateTime.UtcNow;

            _db.AssembleiaPosts.Add(vm);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Sindico,Administrador")]
        public IActionResult Excluir(int id)
        {
            var item = _db.AssembleiaPosts.Find(id);
            if (item == null) return NotFound();

            _db.AssembleiaPosts.Remove(item);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
