using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMSRepository.Models
{
    public class Common
    {
        public string pFlag { set; get; }
        public string pFlag_Desc { set; get; }
        public Int64 CustomerID { get; set; }
        public Int64 TransactionId { set; get; }
        public string TransactionNo { set; get; }
    }
}
