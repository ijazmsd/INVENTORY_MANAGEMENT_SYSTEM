using System;
using System.Collections.Generic;

namespace PMSRepository.Models
{
   
        public class ManageSaleReturn
        {
            public long SaleReturnId { get; set; }
            public long SaleId { get; set; }
            public string ReciptNo { get; set; }
            public string ReturnNo { get; set; }
            public DateTime ReturnDate { get; set; }
            public string CustomerName { get; set; }
            public decimal TotalAmount { get; set; }
            public string Remarks { get; set; }
        }

        public class SaleReturnDetailView
        {
            public int SaleDetailId { get; set; }
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public decimal SoldQuantity { get; set; }
            public decimal AlreadyReturnedQuantity { get; set; }
            public decimal Price { get; set; }
        }

        // Request payloads from the AJAX call
        public class SaleReturnRequestModel
        {
            public long SaleId { get; set; }
            public int CustomerId { get; set; }
            public decimal TotalAmount { get; set; }
            public string Remarks { get; set; }
            public List<SaleReturnItemModel> Items { get; set; }
        }

        public class SaleReturnItemModel
        {
            public int ProductId { get; set; }
            public decimal Price { get; set; }
            public decimal ReturnQuantity { get; set; }
        }
    }

