using MiniPOS.DataHelpers.LoginHelper;
using MiniPOS.Models.LoginModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MiniPOS.Models.ViewModel;

namespace MiniPOS.Controllers
{
    public class HomeController : Controller
    {
        #region Views
        public ActionResult Index()
        {
            if(Request.Cookies["pos_user"]!=null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login","Home");
            }
            
        }
        public ActionResult UserProfile()
        {
            return View();
        }
        public ActionResult Login()
        {
            return View();
        }
        #endregion
        #region loginRequest
        [HttpPost]
        public ActionResult loginRequest(string username,string password,string remember)
        {
            var request = new loginRequestModel() {
                login_rememberMe = remember,
                login_userName = username,
                login_userPassword = password
            };
            loginResponseModel response = new loginRequestHelper().userLoginRequest(request);
            if(response.resultCode.Equals("1100"))
            {
                HttpCookie cookie = new HttpCookie("pos_user");
                cookie.Values.Add("name",response.login_user);
                cookie.Values.Add("company", response.login_company);
                if (remember.Equals("1"))
                {
                    cookie.Expires = DateTime.UtcNow.AddHours(5).AddHours(4);
                }
                else
                {
                    cookie.Expires = DateTime.UtcNow.AddHours(5).AddMinutes(30);
                }
                Response.Cookies.Add(cookie);
            }
            var json = Json(response);
            return json;
        }
        #endregion
    }
}