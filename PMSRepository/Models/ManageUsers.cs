using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMSRepository.Models
{
    public class ManageUsers
    {
        public int UserID { set; get; }

        public string UserName { set; get; }
        public string UserCode { set; get; }


        public string Remarks { set; get; }

        public string RoleName { set; get; }

        public int RoleID { set; get; }

        public string StatusName { set; get; }

        public int StatusID { set; get; }

        public string Password { set; get; }

        public int shiftid { set; get; }
        public string shiftname { set; get; }


        public int priv_ID { set; get; }



    }
}
