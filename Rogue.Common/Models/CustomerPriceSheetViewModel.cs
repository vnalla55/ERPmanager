using System;

namespace Rogue.Common.Models
{
    public class CustomerPriceSheetViewModel : BaseViewModel
    {
        public Guid CustomerPriceSheetId { get; set; }

        public long CustomerId { get; set; }

        public string CustomerName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Country { get; set; }

        public string ZipCode { get; set; }

        public decimal MarkUpPercentage { get; set; }

        //public string UpdatedByName { get; set; }

        //public List<EmployeeTitlesRateViewModel> EmployeeTitlesRateViewModels { get; set; }

        //public List<FleetRateViewModel> FleetRateViewModels { get; set; }

        //public List<ItemClassRateViewModel> ItemClassRateViewModels { get; set; }

        //public List<long> ItemClassIds { get; set; }

        //public List<long> ItemCategoryIds { get; set; }

        //public List<EquipmentRateViewModel> EquipmentRateViewModels { get; set; }

        //public List<HaulRateViewModel> HaulRateViewModels { get; set; }

        //public List<ServiceRateViewModel> ServiceRateViewModels { get; set; }

        //public List<MaterialRateViewModel> MaterialRateViewModels { get; set; }

        public CustomerPriceSheetViewModel()
        {
            //EmployeeTitlesRateViewModels = new List<EmployeeTitlesRateViewModel>();
            //FleetRateViewModels = new List<FleetRateViewModel>();
            //ItemClassRateViewModels = new List<ItemClassRateViewModel>();
            //ItemClassIds = new List<long>();
            //ItemCategoryIds = new List<long>();
            //EquipmentRateViewModels = new List<EquipmentRateViewModel>();
            //HaulRateViewModels = new List<HaulRateViewModel>();
            //ServiceRateViewModels = new List<ServiceRateViewModel>();
            //MaterialRateViewModels = new List<MaterialRateViewModel>();

        }


    }
}
