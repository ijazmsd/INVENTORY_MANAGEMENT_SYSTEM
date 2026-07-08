using System;

namespace PMSRepository.Models
{
    public class SupplierPayment : BaseEntity
    {
        public int SupplierId { get; set; }

        public long PurchaseId { get; set; }

        public DateTime PaymentDate { get; set; }

        public decimal Amount { get; set; }

        public int PaymentModeId { get; set; }

        public string Remarks { get; set; }
    }
}
