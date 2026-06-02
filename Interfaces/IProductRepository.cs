using System.Collections.Generic;
using System.Threading.Tasks;
using RetailPMV.DTOs;
using RetailPMV.Models;

namespace RetailPMV.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<TopProductDto>> GetTopProductsAsync(int top = 10);
        Task<IEnumerable<InventoryStatusDto>> GetInventoryStatusAsync();
        Task<int> CountProductosCriticosAsync();
        Task<int> GetTotalUnitsSoldAsync();
        Task<IEnumerable<TopProductDto>> GetTopProductsInRangeAsync(DateTime start, DateTime end, int top = 10);
        Task<int> GetTotalUnitsSoldInRangeAsync(DateTime start, DateTime end);
    }
}