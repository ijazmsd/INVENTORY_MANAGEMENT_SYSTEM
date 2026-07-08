using System;

namespace PMSRepository.Models
{
    public class CustomerPayment : BaseEntity
    {
        public int CustomerId { get; set; }

        public long SaleId { get; set; }

        public DateTime PaymentDate { get; set; }

        public decimal Amount { get; set; }

        public int PaymentModeId { get; set; }

        public string Remarks { get; set; }
    }
}
