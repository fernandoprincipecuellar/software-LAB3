using RetailPMV.DTOs;
using System.Collections.Generic;

namespace RetailPMV.ViewModels
{
    public class DashboardViewModel
    {
        public IEnumerable<TopProductDto> TopProducts { get; set; }
        public IEnumerable<InventoryStatusDto> InventoryStatus { get; set; }
        public DashboardKpiDto Kpi { get; set; }

        public DashboardViewModel()
        {
            TopProducts = new System.Collections.Generic.List<TopProductDto>();
            InventoryStatus = new System.Collections.Generic.List<InventoryStatusDto>();
            Kpi = new DashboardKpiDto();
        }
    }
}