using PMS.Controllers.Base;
using PMS.Filters;
using PMSRepository.Helpers;
using PMSRepository.Models;
using PMSRepository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PMS.Controllers
{
    [CustomAuthorize]
    [BaseController]
    public class ManageSupplierController : Controller
    {
        // GET: ManageSupplier
        public ActionResult Index()
        {
            //if (Convert.ToString(Session["RoleId"]) == "1")
            //{
                return View();
            //}
            //else
            //{
            //    return null;

            //}
        }

        [HttpPost]
        public ActionResult AddSupplier(int PartyID, string PartyTypeID, string FirstName, string LastName,string PhoneNumber, string CompanyName, string Email, string Address, int PartyStatusID)
        {
            bool success = true;
            string errorMessage = "";
            var s = SupplierRepository.InsertUpdateSupplier(PartyID, PartyTypeID, FirstName, LastName , PhoneNumber, CompanyName, Email, Address, PartyStatusID).ToJson();
            return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult GetSupplierList()
        {
            List<ManageSupplier> MyList = SupplierRepository.GetSupplier();
            return PartialView("SupplierDetail_partialview", MyList);
        }

        [HttpPost]
        public ActionResult DeleteParty(int partyID)
        {
            bool success = true;
            string errorMessage = "";
            var s = SupplierRepository.DeleteParty(partyID).ToJson();
            return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
        }
    }
}