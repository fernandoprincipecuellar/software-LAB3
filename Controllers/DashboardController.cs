using Microsoft.AspNetCore.Mvc;
using RetailPMV.Services;
using System.Threading.Tasks;

namespace RetailPMV.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IProductService _productService;
        private readonly IVentaService _ventaService;

        public DashboardController(IProductService productService, IVentaService ventaService)
        {
            _productService = productService;
            _ventaService = ventaService;
        }

        // GET: /Dashboard
        public async Task<IActionResult> Index()
        {
            var top = (await _productService.GetTopProductsAsync(10)).ToList();
            var inventory = (await _productService.GetInventoryStatusAsync()).ToList();
            var criticalCount = await _productService.CountProductosCriticosAsync();
            var totalVentasCount = await _ventaService.GetTotalVentasCountAsync();
            var totalIngresos = await _ventaService.GetTotalIngresosAsync();
            var avgDaily = await _ventaService.GetAverageDailySalesAsync(30);
            var totalProducts = inventory.Count;
            var normales = inventory.Count(i => i.Estado == "Normal");
            var bajos = inventory.Count(i => i.Estado == "Bajo");

            // compute percentages for top products relative to total units sold
            var totalUnits = await _productService.GetTotalUnitsSoldAsync();
            foreach (var p in top)
            {
                p.PercentParticipation = totalUnits == 0 ? 0 : Math.Round((decimal)p.TotalUnidadesVendidas / totalUnits * 100m, 2);
            }

            // ensure exactly 10 items (pad with products with zero values if needed)
            if (top.Count < 10)
            {
                var missing = 10 - top.Count;
                for (int i = 0; i < missing; i++) top.Add(new DTOs.TopProductDto { ProductoId = 0, NombreProducto = "-", TotalUnidadesVendidas = 0, TotalIngresos = 0m, PercentParticipation = 0m });
            }

            var viewModel = new RetailPMV.ViewModels.DashboardViewModel
            {
                TopProducts = top,
                InventoryStatus = inventory,
                Kpi = new DTOs.DashboardKpiDto
                {
                    TotalVentasCount = totalVentasCount,
                    TotalIngresos = totalIngresos,
                    ProductosCriticosCount = criticalCount,
                    ProductosNormalesCount = normales,
                    ProductosBajoCount = bajos,
                    TotalProductos = totalProducts,
                    AvgDailySales = avgDaily
                }
            };

            return View(viewModel);
        }

        // GET: /Dashboard/TopProductsData
        public async Task<IActionResult> TopProductsData()
        {
            var top = (await _productService.GetTopProductsAsync(10)).ToList();
            var totalUnits = await _productService.GetTotalUnitsSoldAsync();
            var labels = top.Select(p => p.NombreProducto).ToList();
            var data = top.Select(p => p.TotalUnidadesVendidas).ToList();
            return Json(new { labels, data, totalUnits });
        }
    }
}