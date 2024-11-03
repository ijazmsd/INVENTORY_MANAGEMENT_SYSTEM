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
    public class ManagePurchaseController : Controller
    {
        // GET: ManagePurchase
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
        public ActionResult PurchaseDetail_PartialView(int PurchaseID)
        {
            List<ManagePurchaseDetail> MyList = PurchaseRepository.GetPurchaseDetails(PurchaseID);
            return PartialView("PurchaseDetail_PartialView", MyList);

        }
        public ActionResult StockInfromationDetail_PartialView()
        {
            List<ManagePurchaseDetail> MyList = PurchaseRepository.GetStockDetail();
            return PartialView("StockinformationDetail_PartialView", MyList);
        }

        [HttpPost]
        public ActionResult PurchaseList_PartialView()
        {
            List<ManagePurchase> MyList = PurchaseRepository.GetPurchase();
            return PartialView("PurchaseList_PartialView", MyList);
        }

        [HttpPost]
        public JsonResult AddPurchase(int PurchaseID, string TotalItems, decimal SubTotal, decimal Total, decimal PaidAmount, decimal Change, int SupplierID, string Tax, decimal TaxAmount,string Discount,decimal DiscountAmount,int PaymentModeID, List<ManagePurchaseDetail> PurchaseDetailList)
        {
            bool success = true;
            string errorMessage = "";
            var s = PurchaseRepository.PurchaseInsertUpdate(PurchaseID, TotalItems, SubTotal, Total,  PaidAmount, Change, SupplierID, Tax, TaxAmount, Discount, DiscountAmount, PaymentModeID, PurchaseDetailList).ToJson();
            return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public JsonResult AddPurchaseWithPayment(int PurchaseID, decimal PaidAmount, decimal Change, int PaymentModeID)
        {
            bool success = true;
            string errorMessage = "";
            var s = PurchaseRepository.PurchasePaymentUpdate(PurchaseID, PaidAmount, Change,  PaymentModeID).ToJson();
            return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public JsonResult CancelPurchaseDetailRow(int PurchaseDetailID)
        {
            bool success = true;
            string errorMessage = "";
            var s = PurchaseRepository.DeletePurchaseDetailRow(PurchaseDetailID).ToJson();
            return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult GetSupplierDropdown()
        {
            var s = SupplierRepository.GetSupplierDropdwon();
            return Json(new { Suppliers = s }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public ActionResult GetProductDropdown(int? ProductID)
        {
            var s = ProductRepository.GetProductdropdown(ProductID,0);
            return Json(new { Products = s }, JsonRequestBehavior.DenyGet);
        }
    }
}