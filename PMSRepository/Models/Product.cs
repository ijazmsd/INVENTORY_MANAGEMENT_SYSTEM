
using System;
using System.Web;

namespace PMSRepository.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public Decimal PurchasePrice { get; set; }
        public Decimal SalePrice { get; set; }
        public string ProductCode { get; set; }
        public int AlertQuantity { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public HttpPostedFileWrapper File { get; set; }
        public string ImagePath { get; set; }
        public string Color { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public int StatusID { get; set; }
        public Decimal Discount { get; set; }    
        public Decimal Quantity { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }

    }
}
