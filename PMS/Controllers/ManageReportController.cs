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
    public class ManageReportController : Controller
    {
        // GET: ManageReport
        public ActionResult Index()
        {
            //if (Convert.ToString(Session["RoleId"]) == "1")
            //{
                ManageReports MyList = ReportRepository.GetReportDetail();
                ViewBag.TotalCustomer = MyList.TotalCustomer;
                ViewBag.TotalCategory = MyList.TotalCategory;
                ViewBag.TotalProduct = MyList.TotalProduct;
                ViewBag.DailySale = MyList.DailySale;
                return View(new DropDowns());
            //}
            //else
            //{
            //    return null;

            //}
            
        }
        [HttpPost]
        public JsonResult PieChartDetail()
        {
            var s = ReportRepository.GetPieChartDetail().ToJson();
            return Json(new { Response = s }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public JsonResult MonthlyGraphDetail()
        {
            var s = ReportRepository.MonthlyGraphDetail().ToJson();
            return Json(new { Response = s }, JsonRequestBehavior.DenyGet);
        }
        [HttpPost]
        public ActionResult ProductDetail_PartialView(int ProductID, DateTime FromDate, DateTime EndDate)
        {
            List<ManageSaleDetail> MyList = ReportRepository.GetProductByDate(ProductID, FromDate, EndDate);
            return PartialView("ProductDetail_PartialView", MyList);
        }
        [HttpPost]
        public ActionResult SaleTypeDetail_PartialView(int SaleTypeID, DateTime FromDate, DateTime EndDate)
        {
            List<ManageSale> MyList = ReportRepository.GetSaleTypeByDate(SaleTypeID, FromDate, EndDate);
            return PartialView("SaleTypeDetail_PartialView", MyList);
        }
    }
}