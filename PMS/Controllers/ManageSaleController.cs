using PMS.Controllers.Base;
using PMS.Filters;
using PMSRepository.Helpers;
using PMSRepository.Models;
using PMSRepository.Repository;
using System.Collections.Generic;
using System.Web.Mvc;

namespace PMS.Controllers
{
    [CustomAuthorize]
    [BaseController]
    public class ManageSaleController : Controller
    {
        // GET: ManageSale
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
        public JsonResult SaleDetail_PartialView(int SaleID)
        {
            var s = POSRepository.GetSalesDetails(SaleID).ToJson();
            return Json(new { Response = s }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult Sales_PartialView()
        {
            List<ManageSale> MyList = SalesRepository.GetAllSales();
            return PartialView("Sales_PartialView", MyList);
        }
       
        public ActionResult DeleteRecord(int SaleID)
        {
            bool success = true;
            string errorMessage = "";
            var s = SalesRepository.DeleteSale(SaleID).ToJson();
            return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
        }
    }
}