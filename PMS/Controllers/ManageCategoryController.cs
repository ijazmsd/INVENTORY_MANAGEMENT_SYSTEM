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
    public class ManageCategoryController : Controller
    {
        // GET: Category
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
        public JsonResult AddCategory(int CategoryID, string CategoryName, int StatusId)
        {
            bool success = true;
            string errorMessage = "";
            var s = CategoryRepository.InsertUpdateCategory(CategoryID, CategoryName, StatusId).ToJson();
            return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ActionResult CategoryDetail_PartialView(int StatusID)
        {
            List<ManageCategory> MyList = CategoryRepository.GetCategory(StatusID);
            return PartialView("CategoryDetail_PartialView", MyList);
        }
    }
}