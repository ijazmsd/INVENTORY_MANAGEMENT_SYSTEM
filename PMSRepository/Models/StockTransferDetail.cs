namespace PMSRepository.Models
{
    public class StockTransferDetail : BaseEntity
    {
        public long StockTransferId { get; set; }

        public int ProductId { get; set; }

        public decimal Quantity { get; set; }
    }
}
