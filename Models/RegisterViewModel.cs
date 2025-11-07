using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Comunicação_e_Assembleias.Models
{
    public class RegisterViewModel
    {
        [Required] public string NomeCompleto { get; set; } = string.Empty;
    [Required] [EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] [DataType(DataType.Password)] public string Senha { get; set; } = string.Empty;
    [Required] public string Role { get; set; } = string.Empty;
    }
}