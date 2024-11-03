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
    public class ManageCompaniesController : Controller
    {
       
        // GET: ManageCompanies
        public ActionResult Index()
        {
            //if (Convert.ToString(Session["RoleId"])=="1")
            //{
                return View();
            //}
            //else
            //{
            //    return null;

            //}

        }
        [HttpPost]
        public JsonResult AddCompany(int CompanyId, string CompanyName, string Address, int StatusId)
        {
            bool success = true;
            string errorMessage = "";
            var s = CompanyRepository.InsertUpdateCompany(CompanyId, CompanyName, Address, StatusId).ToJson();
            return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ActionResult CompanyDetail_PartialView(int StatusID)
        {
            List<ManageCompany> MyList = CompanyRepository.GetCompany(StatusID);
            return PartialView("CompanyDetail_PartialView", MyList);
        }
    }
}