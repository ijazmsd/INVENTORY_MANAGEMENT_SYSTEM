using PMS.Controllers.Base;
using PMS.Filters;
using PMSRepository.Helpers;
using PMSRepository.Models;
using PMSRepository.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PMS.Controllers
{
    [CustomAuthorize]
 
    public class ManageProductController : Controller
    {
        // GET: ManageProduct
        [HttpGet]
        public ActionResult Index()
        {
            //if (Convert.ToString(Session["RoleId"]) == "1")
            //{
                return View(new DropDowns());
            ////}
            //else
            //{
            //    return null;

            //}
            
        }

        [HttpPost]
        public JsonResult AddProduct(Product obj)
        {
            bool success = true;
            string errorMessage = "";
            try
            {
                if (obj.File != null)
                {
                    var filename = Path.GetFileName(obj.File.FileName);
                    var path = Path.Combine(Server.MapPath("~/Image/ProductImage/"), filename);
                    obj.File.SaveAs(path);
                }
                var s = ProductRepository.InsertUpdateProduct(obj.ProductID, obj.ProductName,obj.CategoryID, obj.ProductCode,obj.AlertQuantity, obj.FileName, obj.Color, obj.Description, obj.StatusID,obj.Discount,obj.Quantity,obj.PurchasePrice,obj.SalePrice,obj.CompanyId).ToJson();
                return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
            }
            catch (Exception e)
            {
                var a = "File Upload Failed";
                return Json(a);
            }

        }

        [Authorize]
        [HttpPost]
        public ActionResult ProductDetail_PartialView(int StatusID)
        {
            List<Product> MyList = ProductRepository.GetProduct(null,StatusID);
            return PartialView("ProductDetail_PartialView", MyList);
        }
    }
}