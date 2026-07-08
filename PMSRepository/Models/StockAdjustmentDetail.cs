namespace PMSRepository.Models
{
    public class StockAdjustmentDetail : BaseEntity
    {
        public long StockAdjustmentId { get; set; }

        public int ProductId { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitCost { get; set; }
    }
}
