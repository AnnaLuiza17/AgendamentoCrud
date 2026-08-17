using System.ComponentModel.DataAnnotations;

namespace AgendamentoCrud.Models
{
    public class Agendamento
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Selecione o cliente")]
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        public DateTime DataHora { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pendente";
        public List<AgendamentoItem> Itens { get; set; } = new();
    }
}
