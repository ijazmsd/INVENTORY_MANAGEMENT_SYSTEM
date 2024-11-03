using PMS.Models.Admin;
using PMSRepository.Helpers;
using PMSRepository.Models;
using PMSRepository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace PMS.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        #region Login Management
        [AllowAnonymous]
        public ActionResult Login()
        {
            AdminLoginModel model = new AdminLoginModel();
            return View(model);
        }
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(AdminLoginModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                string code = "PMS-313131";
                string encryptedPassword = PasswordHelper.EncryptPassword(model.UserPassword);
                List<ManageUsers> myList = new List<ManageUsers>();
                List<string> mystringList = new List<string>();
                AdminUser user = AdminRepository.AuthenticateUser(model.UserName, encryptedPassword);
                if (user != null)
                {
                    FormsAuthentication.SetAuthCookie(model.UserName, false);
                    var authTicket = new FormsAuthenticationTicket(720, user.UserName, DateTime.Now, DateTime.Now.AddMinutes(1440), false, code);
                    var v = FormsAuthentication.DefaultUrl;
                    string encryptedTicket = FormsAuthentication.Encrypt(authTicket);
                    var authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
                    //HttpContext.Response.Cookies.Add(authCookie);
                    //{
                    //    Session["UserId"] = user.Id;
                    //    Session["UserName"] = user.UserName;
                    //    return RedirectToAction("Index", "ManagePOS");
                    //}
                    HttpContext.Response.Cookies.Add(authCookie);
                    if (Url.IsLocalUrl(returnUrl) && returnUrl.Length > 1 && returnUrl.StartsWith("/")
                       && !returnUrl.StartsWith("//") && !returnUrl.StartsWith("/\\"))
                    {
                        return Redirect(returnUrl);
                    }
                    else
                    {
                        myList = UserRepository.UserPrieviliegs(model.UserName, encryptedPassword);

                        int ListTotal = myList.Count;

                        for (int i = 0; i < ListTotal; i++)
                        {
                            int z = myList[i].priv_ID;
                            mystringList.Add(z.ToString());
                        }


                        Session["UserId"] = user.Id;
                        Session["UserName"] = user.UserName;
                        //Session["SessionId"] = user.SessionId;
                        //Session["UserId"] = user.Id;
                        Session["UserName"] = user.UserName;
                        Session["UserCode"] = user.UserCode;
                        Session["rolebase"] = mystringList;
                        Session["OutletId"] = user.OutletId;
                        Session["OutletName"] = user.OutletName;
                        Session["KitchenId"] = user.KitchenId;
                        Session["KitchenName"] = user.KitchenName;
                        Session["StoreId"] = user.StoreId;
                        Session["StoreName"] = user.StoreName;
                        Session["GST"] = user.GST;
                        Session["ServiceCharges"] = user.ServiceCharges;


                        //var t = auth.Timeout;
                        Session.Timeout = 120;
                        List<string> MyRoleMenu = new List<string>((List<string>)Session["rolebase"]);

                        if (MyRoleMenu.Contains("1"))
                        {
                            Session["RoleId"] = MyRoleMenu.Contains("1");
                            return RedirectToAction("Index", "ManagePOS");
                        }

                        if (MyRoleMenu.Contains("2") || MyRoleMenu.Contains("3") || MyRoleMenu.Contains("4") || MyRoleMenu.Contains("5"))
                        {
                            Session["RoleId"] = MyRoleMenu.Contains("2");
                            return RedirectToAction("Index", "ManagePOS");
                            //return RedirectToAction("blankpage", "Admin");

                        }
                        else
                        {

                            if (MyRoleMenu.Contains("320"))
                            {
                                return RedirectToAction("Index", "ManageSaleCashier");
                            }
                            if (MyRoleMenu.Contains("319"))
                            {
                                return RedirectToAction("Index", "ManageSaleWaiter");
                            }
                            if (MyRoleMenu.Contains("321"))
                            {
                                return RedirectToAction("Index", "ManageSaleManager");
                            }
                            if (MyRoleMenu.Contains("322"))
                            {
                                return RedirectToAction("Index", "ManageDeliveryBoy");

                            }
                            if (MyRoleMenu.Contains("323"))
                            {
                                return RedirectToAction("Index", "ManageKOT");

                            }

                        }

                    }
                    //if (Url.IsLocalUrl(returnUrl) && returnUrl.Length > 1 && returnUrl.StartsWith("/")
                    //    && !returnUrl.StartsWith("//") && !returnUrl.StartsWith("/\\"))
                    //{
                    //    return Redirect(returnUrl);
                    //}
                    //else
                    //{
                    //    myList = UserRepository.UserPrieviliegs(model.UserName, encryptedPassword);

                    //    int ListTotal = myList.Count;

                    //    for (int i = 0; i < ListTotal; i++)
                    //    {
                    //        int z = myList[i].priv_ID;
                    //        mystringList.Add(z.ToString());
                    //    }

                    //    HttpContext.Response.Cookies.Add(authCookie);
                    //    {
                    //        Session["UserId"] = user.Id;
                    //        Session["UserName"] = user.UserName;
                    //        //Session["SessionId"] = user.SessionId;
                    //        //Session["UserId"] = user.Id;
                    //        Session["UserName"] = user.UserName;
                    //        Session["UserCode"] = user.UserCode;
                    //        Session["rolebase"] = mystringList;
                    //        Session["OutletId"] = user.OutletId;
                    //        Session["OutletName"] = user.OutletName;
                    //        Session["KitchenId"] = user.KitchenId;
                    //        Session["KitchenName"] = user.KitchenName;
                    //        Session["StoreId"] = user.StoreId;
                    //        Session["StoreName"] = user.StoreName;
                    //        Session["GST"] = user.GST;
                    //        Session["ServiceCharges"] = user.ServiceCharges;
                    //        //var t = auth.Timeout;
                    //        Session.Timeout = 1440;
                    //        return RedirectToAction("Index", "ManagePOS");
                    //    }

                    //    List<string> MyRoleMenu = new List<string>((List<string>)Session["rolebase"]);
                    //    if (MyRoleMenu.Contains("-1"))
                    //    {
                    //        return RedirectToAction("Index", "ManagePOS");
                    //    }

                    //    if (MyRoleMenu.Contains("1") || MyRoleMenu.Contains("2") || MyRoleMenu.Contains("3") || MyRoleMenu.Contains("4") || MyRoleMenu.Contains("5"))
                    //    {
                    //        return RedirectToAction("blankpage", "Admin");

                    //    }
                    //    else
                    //    {

                    //        if (MyRoleMenu.Contains("320"))
                    //        {
                    //            return RedirectToAction("Index", "ManageSaleCashier");
                    //        }
                    //        if (MyRoleMenu.Contains("319"))
                    //        {
                    //            return RedirectToAction("Index", "ManageSaleWaiter");
                    //        }
                    //        if (MyRoleMenu.Contains("321"))
                    //        {
                    //            return RedirectToAction("Index", "ManageSaleManager");
                    //        }
                    //        if (MyRoleMenu.Contains("322"))
                    //        {
                    //            return RedirectToAction("Index", "ManageDeliveryBoy");

                    //        }
                    //        if (MyRoleMenu.Contains("323"))
                    //        {
                    //            return RedirectToAction("Index", "ManageKOT");

                    //        }

                    //    }

                    //}
                }
                else
                {
                    ViewBag.ErrorMessage = "Invalid UserName Or Password";
                }
            }
            return View(model);
        }
        public JsonResult Logout()
        {
            Session.Abandon();
            FormsAuthentication.SignOut();
            return null;
        }
        #endregion
    }
}