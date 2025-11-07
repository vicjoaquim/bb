using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Comunicacao_e_Assembleias.Models;

namespace Comunicacao_e_Assembleias.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}

        public DbSet<AssembleiaPost> AssembleiaPosts { get; set; }
        public DbSet<Aviso> Avisos { get; set; }
        public DbSet<Interacao> Interacoes { get; set; }
        public DbSet<Manutencao> Manutencoes { get; set; }
    }
}
