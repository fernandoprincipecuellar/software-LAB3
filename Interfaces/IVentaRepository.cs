using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RetailPMV.DTOs;

namespace RetailPMV.Interfaces
{
    public interface IVentaRepository : IRepository<Models.Venta>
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
}