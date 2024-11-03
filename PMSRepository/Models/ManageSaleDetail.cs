using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMSRepository.Models
{
    public class ManageSaleDetail
    {
        public long SaleDetailId { get; set; }
        public long SaleId { get; set; }
        public int ProductID { get; set; }
        public string SaleItem { get; set; }
        public string Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal NetTotal { get; set; }
        public string SaleDate { get; set; }

    }
}
