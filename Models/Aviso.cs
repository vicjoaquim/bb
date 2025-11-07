using System;

namespace Comunicacao_e_Assembleias.Models
{
    public class Aviso
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Conteudo { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
        public string AutorId { get; set; } = string.Empty;
        public ApplicationUser? Autor { get; set; }
    }
}
