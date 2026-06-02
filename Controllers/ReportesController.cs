using Microsoft.AspNetCore.Mvc;
using RetailPMV.DTOs;
using RetailPMV.Services;
using System;
using System.Threading.Tasks;

namespace RetailPMV.Controllers
{
    public class ReportesController : Controller
    {
        private readonly IVentaService _ventaService;
        private readonly IProductService _productService;

        public ReportesController(IVentaService ventaService, IProductService productService)
        {
            _ventaService = ventaService;
            _productService = productService;
        }

        // GET: /Reportes
        public IActionResult Index()
        {
            var model = new RetailPMV.ViewModels.ReportesViewModel
            {
                FechaInicio = DateTime.Today.AddDays(-7),
                FechaFin = DateTime.Today
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Filtrar(string fechaInicio, string fechaFin)
        {
            // parse incoming date strings (client sends yyyy-MM-dd)
            if (!DateTime.TryParse(fechaInicio, out var inicio)) inicio = DateTime.Today.AddDays(-7);
            if (!DateTime.TryParse(fechaFin, out var fin)) fin = DateTime.Today;
            if (inicio > fin) return BadRequest("Rango inválido");

            var trend = await _ventaService.GetTrendAsync(inicio, fin);
            // comparatives
            var dayCompare = await _ventaService.GetDailyComparativeAsync(DateTime.Today);
            var monthCompare = await _ventaService.GetMonthlyComparativeAsync(DateTime.Today);

            // KPIs for the selected range
            var totalIngresosRange = await _ventaService.GetIngresosInRangeAsync(inicio, fin);
            var totalVentasCountRange = await _ventaService.GetVentasCountInRangeAsync(inicio, fin);
            var daysRange = (fin.Date - inicio.Date).Days + 1;
            var avgDailyRange = daysRange > 0 ? Math.Round(totalIngresosRange / daysRange, 2) : 0m;

            // top products in range
            var top = (await _productService.GetTopProductsInRangeAsync(inicio, fin, 10)).ToList();
            var totalUnitsRange = await _productService.GetTotalUnitsSoldInRangeAsync(inicio, fin);
            foreach (var p in top)
            {
                p.PercentParticipation = totalUnitsRange == 0 ? 0 : Math.Round((decimal)p.TotalUnidadesVendidas / totalUnitsRange * 100m, 2);
            }
            if (top.Count < 10)
            {
                var missing = 10 - top.Count;
                for (int i = 0; i < missing; i++) top.Add(new DTOs.TopProductDto { ProductoId = 0, NombreProducto = "-", TotalUnidadesVendidas = 0, TotalIngresos = 0m, PercentParticipation = 0m });
            }

            var inventory = (await _productService.GetInventoryStatusAsync()).ToList();
            var criticalCount = await _productService.CountProductosCriticosAsync();
            var normales = inventory.Count(i => i.Estado == "Normal");
            var bajos = inventory.Count(i => i.Estado == "Bajo");

            var vm = new RetailPMV.ViewModels.ReportesViewModel
            {
                FechaInicio = inicio,
                FechaFin = fin,
                TrendPoints = trend,
                DailyComparative = dayCompare,
                MonthlyComparative = monthCompare,
                TopProducts = top,
                InventoryStatus = inventory,
                Kpi = new DTOs.DashboardKpiDto
                {
                    TotalVentasCount = totalVentasCountRange,
                    TotalIngresos = totalIngresosRange,
                    ProductosCriticosCount = criticalCount,
                    ProductosNormalesCount = normales,
                    ProductosBajoCount = bajos,
                    TotalProductos = inventory.Count,
                    AvgDailySales = avgDailyRange
                }
            };

            return PartialView("_ReportResults", vm);
        }
    }
}