using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMSRepository.Models
{
    public class ManagePurchaseDetail
    {
        public long PurchaseDetailID { get; set; }
        public long PurchaseID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Quantity { get; set; }
        public decimal DiscountInPercentage { get; set; }
        public decimal SalePrice { get; set; }
        public int Bonus { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal NetTotal { get; set; }
        public string CompanyName { get; set; }
        public int TotalQuantity { get; set; }
        public int SaleQuantity { get; set; }
        public int RemainingStock { get; set; }
    }
}
