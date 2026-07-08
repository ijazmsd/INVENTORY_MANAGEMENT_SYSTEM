namespace PMSRepository.Models
{
    public class PurchaseReturnDetail : BaseEntity
    {
        public long PurchaseReturnId { get; set; }

        public int ProductId { get; set; }

        public decimal Quantity { get; set; }

        public decimal PurchasePrice { get; set; }

        public decimal NetAmount { get; set; }
    }
}
