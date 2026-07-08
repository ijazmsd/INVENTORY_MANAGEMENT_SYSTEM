using System;

namespace PMSRepository.Models
{
    public class ProductCostHistory : BaseEntity
    {
        public int ProductId { get; set; }

        public long PurchaseId { get; set; }

        public decimal CostPrice { get; set; }

        public DateTime EffectiveDate { get; set; }
    }
}
