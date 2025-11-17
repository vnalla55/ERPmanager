using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class SeriesNoMaster
    {
        [Key]
        public int Id { get; set; }

        public string PurchaseOrderNo { get; set; }

        public string CustomerInvoiceNo { get; set; }

        public string ExpanseReferenceNo { get; set; }
        public string JobTicketNo { get; set; }
        public string BillNo { get; set; }
    }
}
