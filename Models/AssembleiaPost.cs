using System;
using System.ComponentModel.DataAnnotations;

namespace Comunicacao_e_Assembleias.Models
{
    public class AssembleiaPost
    {
        public int Id { get; set; }

        [Required] 
        [StringLength(200)]
        public string Titulo { get; set; } = string.Empty;

        [Required] 
        [StringLength(2000)]
        public string Conteudo { get; set; } = string.Empty;

        public DateTime CriadoEm { get; set; } = DateTime.Now;

        public string? AutorId { get; set; }
        public ApplicationUser? Autor { get; set; }
    }
}
