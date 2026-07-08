using System;

namespace PMSRepository.Models
{
    public class StockLedger : BaseEntity
    {
        public int ProductId { get; set; }

        public int? WarehouseId { get; set; }

        public string TransactionType { get; set; } = string.Empty;
        // Purchase, Sale, PurchaseReturn, SaleReturn, StockAdjustment, OpeningStock

        public long? ReferenceId { get; set; }

        public decimal QuantityIn { get; set; }

        public decimal QuantityOut { get; set; }

        public decimal UnitCost { get; set; }

        public decimal BalanceQuantity { get; set; }

        public DateTime TransactionDate { get; set; }

        public string Remarks { get; set; }

    }
}
