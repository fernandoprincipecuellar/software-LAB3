using Microsoft.EntityFrameworkCore;
using RetailPMV.Data;
using RetailPMV.DTOs;
using RetailPMV.Interfaces;
using RetailPMV.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RetailPMV.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _db;
        public ProductRepository(ApplicationDbContext db) { _db = db; }

        public async Task AddAsync(Product entity) => await _db.Productos.AddAsync(entity);
        public async Task<IEnumerable<Product>> GetAllAsync() => await _db.Productos.ToListAsync();
        public async Task<Product> GetByIdAsync(int id) => await _db.Productos.FindAsync(id);
        public void Remove(Product entity) => _db.Productos.Remove(entity);
        public void Update(Product entity) => _db.Productos.Update(entity);

        // Top products by units sold and revenue
        public async Task<IEnumerable<TopProductDto>> GetTopProductsAsync(int top = 10)
        {
            try
            {
                var query = from d in _db.DetalleVentas
                            join p in _db.Productos on d.ProductoId equals p.Id
                            group d by new { p.Id, p.Nombre } into g
                            select new TopProductDto
                            {
                                ProductoId = g.Key.Id,
                                NombreProducto = g.Key.Nombre,
                                TotalUnidadesVendidas = g.Sum(x => x.Cantidad),
                                TotalIngresos = g.Sum(x => x.Subtotal)
                            };

                return await query.OrderByDescending(x => x.TotalUnidadesVendidas).Take(top).ToListAsync();
            }
            catch
            {
                return new List<TopProductDto>();
            }
        }

        // Inventory status classification
        public async Task<IEnumerable<InventoryStatusDto>> GetInventoryStatusAsync()
        {
            try
            {
                var list = await _db.Productos
                    .Select(p => new InventoryStatusDto
                    {
                        ProductoId = p.Id,
                        Nombre = p.Nombre,
                        StockActual = p.StockActual,
                        StockMinimo = p.StockMinimo,
                        Estado = p.StockActual > p.StockMinimo * 2 ? "Normal" : (p.StockActual <= p.StockMinimo ? "Crítico" : "Bajo")
                    }).ToListAsync();

                return list;
            }
            catch
            {
                return new List<InventoryStatusDto>();
            }
        }

        public async Task<int> CountProductosCriticosAsync()
        {
            try
            {
                return await _db.Productos.CountAsync(p => p.StockActual <= p.StockMinimo);
            }
            catch
            {
                return 0;
            }
        }

        public async Task<int> GetTotalUnitsSoldAsync()
        {
            try
            {
                return await _db.DetalleVentas.SumAsync(d => (int?)d.Cantidad) ?? 0;
            }
            catch
            {
                return 0;
            }
        }

        public async Task<IEnumerable<TopProductDto>> GetTopProductsInRangeAsync(DateTime start, DateTime end, int top = 10)
        {
            try
            {
                var query = from d in _db.DetalleVentas
                            where d.Venta.FechaVenta.Date >= start.Date && d.Venta.FechaVenta.Date <= end.Date
                            join p in _db.Productos on d.ProductoId equals p.Id
                            group d by new { p.Id, p.Nombre } into g
                            select new TopProductDto
                            {
                                ProductoId = g.Key.Id,
                                NombreProducto = g.Key.Nombre,
                                TotalUnidadesVendidas = g.Sum(x => x.Cantidad),
                                TotalIngresos = g.Sum(x => x.Subtotal)
                            };

                return await query.OrderByDescending(x => x.TotalUnidadesVendidas).Take(top).ToListAsync();
            }
            catch
            {
                return new List<TopProductDto>();
            }
        }

        public async Task<int> GetTotalUnitsSoldInRangeAsync(DateTime start, DateTime end)
        {
            try
            {
                return await _db.DetalleVentas.Where(d => d.Venta.FechaVenta.Date >= start.Date && d.Venta.FechaVenta.Date <= end.Date).SumAsync(d => (int?)d.Cantidad) ?? 0;
            }
            catch
            {
                return 0;
            }
        }
    }
}