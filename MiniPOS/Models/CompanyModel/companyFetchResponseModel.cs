using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.Models.CompanyModel
{
    public class companyFetchResponseModel
    {
        public string comapny_id { get; set; }
        public String company_name { get; set; }
        public String company_contactPerson { get; set; }
        public String company_contactPersonContact { get; set; }
        public String company_contactPersonEmail { get; set; }
        public String remarks { get; set; }
        public String resultCode { get; set; }
    }
}