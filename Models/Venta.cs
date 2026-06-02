using System;
using System.Collections.Generic;

namespace RetailPMV.Models
{
    // Venta entity
    public class Venta
    {
        public int Id { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal Total { get; set; }

        public ICollection<DetalleVenta> DetalleVentas { get; set; }
    }
}