using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMSRepository.Models
{
  public  class ManageCompany
    {

        public int CompanyId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public int Status_id { get; set; }
       public string Status { get; set; }

    }
}
