using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.Models.ProductModel
{
    public class productUpdateRequestModel
    {
        public string product_id { get; set; }
        public string product_name { get; set; }
    }
}