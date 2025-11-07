using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Comunicacao_e_Assembleias.Models;
using Comunicação_e_Assembleias.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Comunicação_e_Assembleias.Controllers
{
    [Authorize(Roles = "Administrador,Sindico")]
public class UsuariosController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsuariosController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public IActionResult Criar()
    {
        var rolesDisponiveis = new List<string>();
        if (User.IsInRole("Administrador"))
            rolesDisponiveis.AddRange(new[] { "Administrador", "Sindico", "Morador" });
        else if (User.IsInRole("Sindico"))
            rolesDisponiveis.Add("Morador");

        ViewBag.Roles = rolesDisponiveis;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = new ApplicationUser
        {
            UserName = vm.Email,
            Email = vm.Email,
            NomeCompleto = vm.NomeCompleto,
            TipoUsuario = vm.Role
        };

        var result = await _userManager.CreateAsync(user, vm.Senha);
        if (!result.Succeeded)
        {
            foreach (var err in result.Errors) ModelState.AddModelError("", err.Description);
            return View(vm);
        }

        if (!await _roleManager.RoleExistsAsync(vm.Role))
            await _roleManager.CreateAsync(new IdentityRole(vm.Role));

        await _userManager.AddToRoleAsync(user, vm.Role);

        TempData["Sucesso"] = $"Usuário {vm.NomeCompleto} criado com sucesso!";
        return RedirectToAction("Index", "Home");
    }
}

}