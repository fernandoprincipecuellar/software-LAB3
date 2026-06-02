using RetailPMV.DTOs;
using RetailPMV.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RetailPMV.Services
{
    public interface IVentaService
    {
        Task<ComparativeResultDto> GetDailyComparativeAsync(DateTime date);
        Task<ComparativeResultDto> GetMonthlyComparativeAsync(DateTime date);
        Task<IEnumerable<TrendPointDto>> GetTrendAsync(DateTime start, DateTime end);
        Task<int> GetTotalVentasCountAsync();
        Task<decimal> GetTotalIngresosAsync();
        Task<decimal> GetAverageDailySalesAsync(int days);
        Task<int> GetVentasCountInRangeAsync(DateTime start, DateTime end);
        Task<decimal> GetIngresosInRangeAsync(DateTime start, DateTime end);
    }

    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _repo;
        public VentaService(IVentaRepository repo) { _repo = repo; }

        public async Task<ComparativeResultDto> GetDailyComparativeAsync(DateTime date) => await _repo.GetDailyComparativeAsync(date);
        public async Task<ComparativeResultDto> GetMonthlyComparativeAsync(DateTime date) => await _repo.GetMonthlyComparativeAsync(date);
        public async Task<IEnumerable<TrendPointDto>> GetTrendAsync(DateTime start, DateTime end) => await _repo.GetTrendAsync(start, end);
        public async Task<int> GetTotalVentasCountAsync() => await _repo.GetTotalVentasCountAsync();
        public async Task<decimal> GetTotalIngresosAsync() => await _repo.GetTotalIngresosAsync();
        public async Task<decimal> GetAverageDailySalesAsync(int days) => await _repo.GetAverageDailySalesAsync(days);
            public async Task<int> GetVentasCountInRangeAsync(DateTime start, DateTime end) => await _repo.GetVentasCountInRangeAsync(start, end);
            public async Task<decimal> GetIngresosInRangeAsync(DateTime start, DateTime end) => await _repo.GetIngresosInRangeAsync(start, end);
    }
}