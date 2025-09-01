using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.Models.MailingModel
{
    public class mailingAddResponseModel
    {
        public string mailing_id { get; set; }
        public string mailing_phoneNo { get; set; }
        public string mailing_address { get; set; }
        public string mailing_email { get; set; }
        public string mailing_companyFk { get; set; }
        public string remarks { get; set; }
        public string resultCode { get; set; }
    }
}