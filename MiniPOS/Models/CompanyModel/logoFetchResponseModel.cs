using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.Models.CompanyModel
{
    public class logoFetchResponseModel
    {
        public string logo_data { get; set; }
        public string logo_size { get; set; }
        public string logo_ext { get; set; }

        public String remarks { get; set; }
        public String resultCode { get; set; }
    }
}