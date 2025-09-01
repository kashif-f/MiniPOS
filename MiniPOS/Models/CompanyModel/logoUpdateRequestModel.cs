using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.Models.CompanyModel
{
    public class logoUpdateRequestModel
    {
        public string company_id { get; set; }
        public string logo_data { get; set; }
        public string logo_size { get; set; }
        public string logo_ext { get; set; }

    }
}