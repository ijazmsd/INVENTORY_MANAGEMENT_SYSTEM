using PMS.Controllers.Base;
using PMS.Filters;
using PMSRepository.Helpers;
using PMSRepository.Models;
using PMSRepository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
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
            List<ManageSaleDetail> MyList = SaleID > 0
                ? POSRepository.GetSalesDetails(SaleID)
                : new List<ManageSaleDetail>();

            return PartialView("SaleDetail_PartialView", MyList);
        }

        [HttpPost]
        public JsonResult AddSaleReturn(int SaleReturnID, long SaleID, int CustomerID,
            string TotalItems, decimal SubTotal, decimal Total, List<ManageSaleDetail> SaleReturnDetailList)
        {
            if (SaleID <= 0)
            {
                return Json(new { Success = false, ErrorMessage = "Please select a sale first." });
            }

            // Only keep rows where a return quantity was actually entered
            var itemsToReturn = (SaleReturnDetailList ?? new List<ManageSaleDetail>())
                .Where(x => !string.IsNullOrWhiteSpace(x.Quantity) && Convert.ToDecimal(x.Quantity) > 0)
                .ToList();

            if (!itemsToReturn.Any())
            {
                return Json(new { Success = false, ErrorMessage = "Please enter a return quantity for at least one item." });
            }

            var result = SaleReturnRepository.SaleReturnInsertUpdate(
                SaleReturnID, SaleID, CustomerID, TotalItems, SubTotal, Total, itemsToReturn);

            bool success = result.pFlag == "1";

            return Json(new
            {
                Success = success,
                ErrorMessage = success ? "" : result.pFlag_Desc,
                Message = success ? result.pFlag_Desc : "",
                ReturnNo = result.TransactionNo,
                ReturnId = result.TransactionId
            }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult GetSaleDropdown()
        {
            var s = POSRepository.GeALLSalesDetail();
            return Json(new { Sales = s }, JsonRequestBehavior.DenyGet);
        }

        //[HttpPost]
        //public ActionResult GetCustomerDropdown()
        //{
        //    // NOTE: adjust to your actual party/customer repository + method name.
        //    // Assuming a PartyRepository.GetAllParties() analogous to POSRepository's other lookups.
        //    var s = cus
        //    return Json(new { Customers = s }, JsonRequestBehavior.DenyGet);
        //}
    }
}