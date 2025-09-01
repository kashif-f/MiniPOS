using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.Models.BrandModel
{
    public class brandFetchResponseModel
    {
        public string brand_id { get; set; }
        public string brand_name { get; set; }
        public string remarks { get; set; }
        public string resultCode { get; set; }
    }
}