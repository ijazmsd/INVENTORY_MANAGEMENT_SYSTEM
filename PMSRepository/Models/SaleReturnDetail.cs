namespace PMSRepository.Models
{
    public class SaleReturnDetail : BaseEntity
    {
        public long SaleReturnId { get; set; }

        public int ProductId { get; set; }

        public decimal Quantity { get; set; }

        public decimal SalePrice { get; set; }

        public decimal CostPrice { get; set; }

        public decimal NetAmount { get; set; }
    }
}
