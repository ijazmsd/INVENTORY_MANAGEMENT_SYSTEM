using System;

namespace PMSRepository.Models
{
    public class PurchaseReturn : BaseEntity
    {
        public long PurchaseId { get; set; }

        public int SupplierId { get; set; }

        public string ReturnNo { get; set; }

        public DateTime ReturnDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string Remarks { get; set; }
    }
}
