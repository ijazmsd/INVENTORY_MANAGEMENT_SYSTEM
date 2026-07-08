using PMS.Controllers.Base;
using PMS.Filters;
using PMSRepository.Helpers;
using PMSRepository.Models;
using PMSRepository.Repository;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace PMS.Controllers
{
    [CustomAuthorize]
    [BaseController]
    public class ManageSaleReturnController : Controller
    {
        // GET: ManageSaleReturn
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult SaleDetail_PartialView(int SaleID)
        {
            // Reuse existing POSRepository to fetch sale details for the given SaleID
            List<ManageSaleDetail> MyList = POSRepository.GetSalesDetails(SaleID);
            return PartialView("SaleDetail_PartialView", MyList);
        }

        [HttpPost]
        public JsonResult AddSaleReturn(int SaleReturnID, long SaleID, int CustomerID, string TotalItems, decimal SubTotal, decimal Total, List<ManageSaleDetail> SaleReturnDetailList)
        {
            bool success = true;
            string errorMessage = "";
            var s = SaleReturnRepository.SaleReturnInsertUpdate(SaleReturnID, SaleID, CustomerID, TotalItems, SubTotal, Total, SaleReturnDetailList).ToJson();
            return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
        }

        //[HttpPost]
        //public ActionResult GetCustomerDropdown()
        //{
        //    //var s = Customer.GetCustomerDropdwon();
        //    //return Json(new { Customers = s }, JsonRequestBehavior.DenyGet);
        //}

        [HttpPost]
        public ActionResult GetSaleDropdown()
        {
            var s = POSRepository.GeALLSalesDetail();
            return Json(new { Sales = s }, JsonRequestBehavior.DenyGet);
        }
    }
}