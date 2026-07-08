using System;

namespace PMSRepository.Models
{
    public class SaleReturn : BaseEntity
    {
        public long SaleId { get; set; }

        public int CustomerId { get; set; }

        public string ReturnNo { get; set; }

        public DateTime ReturnDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string Remarks { get; set; }
    }
}
