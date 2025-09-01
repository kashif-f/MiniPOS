using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.Models.LoginModel
{
    public class loginResponseModel
    {
        public string login_id { get; set; }
        public string login_user { get; set; }
        public string login_email { get; set; }
        public string login_phoneNo { get; set; }
        public string login_designation { get; set; }
        public string login_company { get; set; }
        public string login_role { get; set; }
        public string remarks { get; set; }
        public string resultCode { get; set; }
    }
}