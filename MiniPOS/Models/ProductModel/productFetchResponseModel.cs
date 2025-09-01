using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.Models.ProductModel
{
    public class productFetchResponseModel
    {
        public string product_id { get; set; }
        public string product_name { get; set; }
        public string brand_name { get; set; }
        public string fk_brand { get; set; }
        public string remarks { get; set; }
        public string resultCode { get; set; }
    }
}