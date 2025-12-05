using System.ComponentModel.DataAnnotations;

namespace MyEntityAPI.Models
{
    public class Produkt
    {
        public int Id { get; set; }

        [Required]
        public string Nazwa { get; set; } = null!;

        [Required]
        public string Kategoria { get; set; } = null!;

        [Range(0, 1000000)]
        public decimal Cena { get; set; }

        public DateTime DataDodania { get; set; }
    }
}
