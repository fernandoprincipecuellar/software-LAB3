using System;
using System.Collections.Generic;

namespace RetailPMV.DTOs
{
    public class ComparativeReportDto
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public decimal VentasPeriodo { get; set; }
        public int ProductosVendidosPeriodo { get; set; }
    }

    public class TrendPointDto
    {
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
    }

    public class ComparativeResultDto
    {
        public decimal VentasActual { get; set; }
        public decimal VentasAnterior { get; set; }
        public decimal VariacionPercent => VentasAnterior == 0 ? 100 : (VentasActual - VentasAnterior) / (VentasAnterior == 0 ? 1 : VentasAnterior) * 100;

        public int ProductosActual { get; set; }
        public int ProductosAnterior { get; set; }
        public decimal VariacionProductosPercent => ProductosAnterior == 0 ? 100 : (ProductosActual - ProductosAnterior) / (ProductosAnterior == 0 ? 1 : (decimal)ProductosAnterior) * 100;

        public List<TrendPointDto> Trend { get; set; }
    }
}