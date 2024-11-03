using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMSRepository.Models
{
    public class ManagePurchase
    {
        public int PurchaseID { get; set; }
        public string Reciept_No { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string TotalItems { get; set; }
        public string SubTotal { get; set; }
        public string TotalAmount { get; set; }
        public string Tax { get; set; }
        public string TaxAmount { get; set; }
        public string Discount { get; set; }
        public string DiscountAmount { get; set; }
        public string PaidAmount { get; set; }
        public string Balance { get; set; }
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string PaymentMode { get; set; }
        public int PaymentModeID { get; set; }
        public string PaymentStatus { get; set; }
        public string Status { get; set; }
        public int StatusID { get; set; }
    }
}
