using System.ComponentModel.DataAnnotations;

namespace RetailPMV.Models
{
    // Producto entity
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        public int StockActual { get; set; }

        public int StockMinimo { get; set; }

        public decimal Precio { get; set; }
    }
}