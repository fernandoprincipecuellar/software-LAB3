using System;

namespace RetailPMV.DTOs
{
    // DTOs used by Dashboard
    public class TopProductDto
    {
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; }
        public int TotalUnidadesVendidas { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal PercentParticipation { get; set; }
    }

    public class InventoryStatusDto
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public string Estado { get; set; }
    }

    public class DashboardKpiDto
    {
        public int TotalVentasCount { get; set; }
        public decimal TotalIngresos { get; set; }
        public int ProductosCriticosCount { get; set; }
        public int ProductosNormalesCount { get; set; }
        public int ProductosBajoCount { get; set; }
        public int TotalProductos { get; set; }
        public decimal AvgDailySales { get; set; }
    }
}