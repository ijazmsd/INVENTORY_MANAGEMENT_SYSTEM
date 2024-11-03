using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMSRepository.Models
{
    public class ManageSupplier
    {
        public int PartyID { get; set; }
        public int PartyTypeID { get; set; }
        public string PartyType { get; set; }
        public string PartyCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PartyFullName { get; set; }
        public string Email { get; set; }
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public int PartyStatusID { get; set; }
        public string PartyStatus { get; set; }
        public int StatusID { get; set; }
        public string Status { get; set; }

        //For Dropdown
        public int SupplierId { get; set; }
        public string SupplierFullName { get; set; }
    }
}
