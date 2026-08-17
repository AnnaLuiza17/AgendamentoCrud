using System.ComponentModel.DataAnnotations;

namespace AgendamentoCrud.Models
{
    public class AgendamentoItem
    {
        [Key]
        public int Id { get; set; }

        public int AgendamentoId { get; set; }
        public Agendamento? Agendamento { get; set; }

        public int ServicoId { get; set; }
        public Servico? Servico { get; set; }
    }
}
