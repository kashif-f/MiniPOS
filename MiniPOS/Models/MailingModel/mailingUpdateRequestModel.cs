using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.Models.MailingModel
{
    public class mailingUpdateRequestModel
    {
        public string mailing_phoneNo { get; set; }
        public string mailing_address { get; set; }
        public string mailing_email { get; set; }
        public string comapny_id { get; set; }
  
    }
}