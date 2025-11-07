using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Comunicacao_e_Assembleias.Data;
using Comunicacao_e_Assembleias.Models;

namespace ComunicacaoAssembleias.Controllers
{
    [Authorize]
    public class InteracoesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public InteracoesController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var lista = _db.Interacoes
                .Include(i => i.Autor)
                .OrderByDescending(i => i.CriadoEm)
                .ToList();
            return View(lista);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Postar(string conteudo)
        {
            if (string.IsNullOrWhiteSpace(conteudo))
                return RedirectToAction(nameof(Index));

            var user = _userManager.GetUserAsync(User).Result;
            _db.Interacoes.Add(new Interacao
            {
                Conteudo = conteudo.Trim(),
                AutorId = user!.Id,
                CriadoEm = DateTime.UtcNow
            });

            _db.SaveChanges(); // síncrono
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Excluir(int id)
        {
            var item = _db.Interacoes.Include(i => i.Autor).FirstOrDefault(i => i.Id == id);
            if (item == null) return NotFound();

            bool isAdmin = User.IsInRole("Administrador");
            var user = _userManager.GetUserAsync(User).Result;
            if (!isAdmin && item.AutorId != user!.Id) return Forbid();

            _db.Interacoes.Remove(item);
            _db.SaveChanges(); // síncrono
            return RedirectToAction(nameof(Index));
        }
    }
}
