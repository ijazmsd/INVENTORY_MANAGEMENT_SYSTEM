using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMSRepository.Models
{
    public class AdminUser
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string UserPassword { get; set; }
        public string UserCode { get; set; }
       
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public long RoleId { get; set; }
        public string Remarks { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; }

        public int KitchenId { get; set; }
        public string KitchenName { get; set; }
        public int OutletId { get; set; }
        public string OutletName { get; set; }

        public int SectionId { get; set; }
        public string SectionName { get; set; }
        public int StatusId { get; set; }

        public long SessionId { get; set; }
        public long? EndBySessionId { get; set; }

        public int GST { get; set; }
        public int ServiceCharges { get; set; }
        public int GSTprivilage { get; set; }
        public int ServiceChargesprivilage { get; set; }
    }
}
