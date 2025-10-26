using System.ComponentModel.DataAnnotations;

namespace Checkpoint2.Veiculos.Models
{
    public class Vehicle
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [Display(Name = "Marca")]
        public string Make { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Modelo")]
        public string Model { get; set; } = string.Empty;

        [Range(1900, 2100)]
        [Display(Name = "Ano")]
        public int Year { get; set; }

        [Display(Name = "Tipo")]
        public VehicleType Type { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data da Aquisição")]
        public DateTime PurchaseDate { get; set; } = DateTime.Today;

        [Display(Name = "Descrição")]
        public string? Description { get; set; }

        [Display(Name = "À Venda")]
        public bool IsForSale { get; set; }

        [DataType(DataType.Currency)]
        [Display(Name = "Preço (R$)")]
        public decimal Price { get; set; }
    }
}
