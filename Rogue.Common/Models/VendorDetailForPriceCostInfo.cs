using Rogue.Common.Enums;

namespace Rogue.Common.Models
{
    public class VendorDetailForPriceCostInfo
    {
        public long Id { get; set; }

        public string VendorId { get; set; }

        public string VendorName { get; set; }

        public string ItemClass { get; set; }

        public string CityName { get; set; }

        public string StateName { get; set; }

        public string PaymentMethodName { get; set; }

        public string ReturnURl { get; set; }

        public int Status { get; set; }

        public string StatusText
        {
            get
            {
                if (Status == (int)StatusEnum.Active)
                    return "Active";
                else if (Status == (int)StatusEnum.InActive)
                    return "InActive";
                else
                    return "";
            }
        }
    }


}
