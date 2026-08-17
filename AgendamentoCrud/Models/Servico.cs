using System.ComponentModel.DataAnnotations;

namespace AgendamentoCrud.Models
{
    public class Servico
    {
        [Key]
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
    }
}
