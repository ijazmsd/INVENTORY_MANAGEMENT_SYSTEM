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
    public class ManageUserController : Controller
    {
        // GET: ManageUser
        public ActionResult Index()
        {
                return View();
           
        }
        public JsonResult AddNewUsers(int UserID, int RoleID, int shiftid, int StatusId, string UserName, string Password, string Description)
        {
            bool success = true;
            string errorMessage = "";

            Password = PasswordHelper.EncryptPassword(Password);

            try
            {

                var s = (UserRepository.AddUsers(UserID, RoleID, shiftid, StatusId, UserName, Password, Description)).ToJson();

                return Json(new { Success = success, ErrorMessage = errorMessage, UserList = s }, JsonRequestBehavior.DenyGet);
            }
            catch (Exception e)
            {
                var a = "";
                return Json(a);
            }
        }

        public ActionResult ManageUsers_PartialView(int RoleID)
        {
            List<ManageUsers> Users = UserRepository.GetUsers(RoleID);
            return PartialView("ManageUsers_PartialView", Users);

        }
    }
}