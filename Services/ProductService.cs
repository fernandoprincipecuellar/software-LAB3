using RetailPMV.DTOs;
using RetailPMV.Interfaces;
using RetailPMV.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RetailPMV.Services
{
    public interface IProductService
    {
        Task<IEnumerable<TopProductDto>> GetTopProductsAsync(int top = 10);
        Task<IEnumerable<InventoryStatusDto>> GetInventoryStatusAsync();
        Task<int> CountProductosCriticosAsync();
        Task<int> GetTotalUnitsSoldAsync();
        Task<IEnumerable<TopProductDto>> GetTopProductsInRangeAsync(System.DateTime start, System.DateTime end, int top = 10);
        Task<int> GetTotalUnitsSoldInRangeAsync(System.DateTime start, System.DateTime end);
    }

    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo) { _repo = repo; }

        public async Task<int> CountProductosCriticosAsync() => await _repo.CountProductosCriticosAsync();
        public async Task<IEnumerable<InventoryStatusDto>> GetInventoryStatusAsync() => await _repo.GetInventoryStatusAsync();
        public async Task<IEnumerable<TopProductDto>> GetTopProductsAsync(int top = 10) => await _repo.GetTopProductsAsync(top);
        public async Task<int> GetTotalUnitsSoldAsync() => await _repo.GetTotalUnitsSoldAsync();
        public async Task<IEnumerable<TopProductDto>> GetTopProductsInRangeAsync(System.DateTime start, System.DateTime end, int top = 10) => await _repo.GetTopProductsInRangeAsync(start, end, top);
        public async Task<int> GetTotalUnitsSoldInRangeAsync(System.DateTime start, System.DateTime end) => await _repo.GetTotalUnitsSoldInRangeAsync(start, end);
    }
}