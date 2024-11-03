using System;
using System.Web.Mvc;
using System.Web.Mvc.Filters;
using System.Web.Security;

namespace PMS.Controllers.Base
{
    public class BaseController : ActionFilterAttribute 
    {

        protected void OnAuthentication(AuthenticationContext filterContext)
        {
            //Check Session is Empty Then set as Result is HttpUnauthorizedResult 
            if (string.IsNullOrEmpty(Convert.ToString(filterContext.HttpContext.Session["UserId"])))
            {
                filterContext.Result = new HttpUnauthorizedResult();
            }
        }

        //Runs after the OnAuthentication method  
        //------------//
        //OnAuthenticationChallenge:- if Method gets called when Authentication or Authorization is 
        //failed and this method is called after
        //Execution of Action Method but before rendering of View
        //------------//
        protected void OnAuthenticationChallenge(AuthenticationChallengeContext filterContext)
        {
            //We are checking Result is null or Result is HttpUnauthorizedResult 
            // if yes then we are Redirect to Error View
            if (filterContext.Result == null || filterContext.Result is HttpUnauthorizedResult)
            {
                FormsAuthentication.SignOut();
                filterContext.Result = new RedirectResult("~/Login/Login");
            }
        }
        //protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        //{
        //    FormsAuthentication.SignOut();
        //    filterContext.Result = new RedirectResult("~/Login/Login");
        //}

        
    }
}