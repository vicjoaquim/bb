namespace Comunicacao_e_Assembleias.Models
{
    public class Manutencao
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public string Local { get; set; } = string.Empty;
        public string Status { get; set; } = "Pendente";
        public string AutorId { get; set; } = string.Empty;
        public ApplicationUser? Autor { get; set; }
    }
}
