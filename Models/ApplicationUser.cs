using Microsoft.AspNetCore.Identity;

namespace Comunicacao_e_Assembleias.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? NomeCompleto { get; set; }
        public string? TipoUsuario { get; set; } // Administrador, Síndico, Morador
    }
}
