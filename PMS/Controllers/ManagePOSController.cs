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
    public class ManagePOSController : Controller 
    {
        // GET: ManagePOS
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult SaleDetail_PartialView(int SaleID)
        {
            List<ManageSaleDetail> MyList = POSRepository.GetSalesDetails(SaleID);
            return PartialView("SaleDetail_PartialView", MyList);
        }

        [HttpPost]
        public ActionResult CategoryList_PartialView(int StatusID)
        {
            List<ManageCategory> MyList = CategoryRepository.GetCategory(StatusID);
            return PartialView("CategoryList_PartialView", MyList);
        }

        [HttpPost]
        public ActionResult ProductList_PartialView(int CategoryID)
        {
            List<Product> MyList = ProductRepository.GetProduct(CategoryID,0);
            return PartialView("ProductList_PartialView", MyList);
        }


        [HttpPost]
        public JsonResult AddSale(int SaleID, string TotalItems, decimal SubTotal, decimal Total,string Discount, decimal DiscountAmount, decimal PaidAmount, decimal Change, int partyID,  string Tax, decimal TaxAmount, int OrderStatusID, int SaleStatusID, int PaymentModeID,string WalkinCustomer, int SaleTypeID, List<ManageSaleDetail> SaleDetailList)
        {
            bool success = true;
            string errorMessage = "";
            var s = POSRepository.SaleInsertUpdate(SaleID, TotalItems, SubTotal, Total, Discount, DiscountAmount, PaidAmount, Change, partyID, Tax, TaxAmount, OrderStatusID, SaleStatusID, PaymentModeID, WalkinCustomer, SaleTypeID, SaleDetailList).ToJson();
            return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public JsonResult AddSaleWithPayment(int SaleID, decimal PaidAmount, decimal Change, int SaleStatusID, int PaymentModeID)
        {
            bool success = true;
            string errorMessage = "";
            var s = POSRepository.SalePaymentUpdate(SaleID, PaidAmount, Change, SaleStatusID, PaymentModeID).ToJson();
            return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        public JsonResult CancelSaleDetailRow(int SaleDetailID)
        {
            bool success = true;
            string errorMessage = "";
            var s = POSRepository.DeleteSaleDetailRow(SaleDetailID).ToJson();
            return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
        }
        public ActionResult TodaySaleDetail_PartialView()
        {
            List<ManageSale> MyList = POSRepository.GetTodaySales();
            return PartialView("TodaySaleDetail_PartialView", MyList);
        }
        public ActionResult AllSaleDetail_PartialView()
        {
            List<ManageSale> MyList = POSRepository.GeALLSalesDetail();
            return PartialView("AllSaleDetail_PartialView", MyList);
        }

    }
}