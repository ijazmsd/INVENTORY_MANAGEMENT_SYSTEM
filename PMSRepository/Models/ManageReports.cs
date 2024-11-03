using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMSRepository.Models
{
  public  class ManageReports
    {
        public string TotalCustomer { get; set; }
        
        public string TotalCategory { get; set; }

        public string TotalProduct { get; set; }

        public Decimal DailySale { get; set; }

    }
}
