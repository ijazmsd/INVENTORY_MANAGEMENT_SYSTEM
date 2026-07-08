using System;

namespace PMSRepository.Models
{
    public class StockTransfer : BaseEntity
    {
        public string TransferNo { get; set; }

        public int FromWarehouseId { get; set; }

        public int ToWarehouseId { get; set; }

        public DateTime TransferDate { get; set; }

        public string Remarks { get; set; }
    }
}
