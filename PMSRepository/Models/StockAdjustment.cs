using System;

namespace PMSRepository.Models
{
    public class StockAdjustment : BaseEntity
    {
        public string AdjustmentNo { get; set; }

        public int WarehouseId { get; set; }

        public DateTime AdjustmentDate { get; set; }

        public string AdjustmentType { get; set; }

        public string Remarks { get; set; }
    }
}
