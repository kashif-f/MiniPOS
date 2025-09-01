using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.Models.LoginModel
{
    public class loginRequestModel
    {
        public string login_userName { get; set; }
        public string login_userPassword { get; set; }
        public string login_rememberMe { get; set; }
    }
}