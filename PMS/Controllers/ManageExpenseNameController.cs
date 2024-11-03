using PMS.Controllers.Base;
using PMSRepository.Helpers;
using PMSRepository.Models;
using PMSRepository.Repository;
using System.Collections.Generic;
using System.Web.Mvc;

namespace PMS.Controllers
{
    [BaseController]
    public class ManageExpenseNameController : Controller
    {
        // GET: ManageExpenseName
        public ActionResult Index()
        {
            return View();
        }
        public JsonResult AddExpenseName(int ExpenseNameID, string ExpenseName, int StatusId)
        {
            bool success = true;
            string errorMessage = "";
            var s = ExpenseNameRepository.InsertUpdateExpenseName(ExpenseNameID, ExpenseName, StatusId).ToJson();
            return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
        }
        public ActionResult ExpenseNameDetail_PartialView()
        {
            List<ManageExpenseName> MyList = ExpenseNameRepository.GetExpenseName();
            return PartialView("ExpenseNameDetail_PartialView", MyList);
        }
    }
}