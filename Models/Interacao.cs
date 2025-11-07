using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Comunicacao_e_Assembleias.Models
{
    public class Interacao
    {
        public int Id { get; set; }
        public string Conteudo { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
        public string AutorId { get; set; } = string.Empty;
        public ApplicationUser? Autor { get; set; }
    }
}