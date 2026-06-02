using RetailPMV.DTOs;
using System;
using System.Collections.Generic;

namespace RetailPMV.ViewModels
{
    public class ReportesViewModel
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public IEnumerable<TrendPointDto> TrendPoints { get; set; }
        public ComparativeResultDto DailyComparative { get; set; }
        public ComparativeResultDto MonthlyComparative { get; set; }
        public IEnumerable<RetailPMV.DTOs.TopProductDto> TopProducts { get; set; }
        public IEnumerable<RetailPMV.DTOs.InventoryStatusDto> InventoryStatus { get; set; }
        public RetailPMV.DTOs.DashboardKpiDto Kpi { get; set; }

        public ReportesViewModel()
        {
            TrendPoints = new System.Collections.Generic.List<TrendPointDto>();
            DailyComparative = new ComparativeResultDto { Trend = new System.Collections.Generic.List<TrendPointDto>() };
            MonthlyComparative = new ComparativeResultDto { Trend = new System.Collections.Generic.List<TrendPointDto>() };
            TopProducts = new System.Collections.Generic.List<RetailPMV.DTOs.TopProductDto>();
            InventoryStatus = new System.Collections.Generic.List<RetailPMV.DTOs.InventoryStatusDto>();
            Kpi = new RetailPMV.DTOs.DashboardKpiDto();
        }
    }
}