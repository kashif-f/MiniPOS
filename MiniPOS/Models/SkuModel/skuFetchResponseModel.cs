using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.Models.SkuModel
{
    public class skuFetchResponseModel
    {
        public string sku_id { get; set; }
        public string sku_name { get; set; }
        public string sku_price { get; set; }

        public string sku_packaging { get; set; }

        public string sku_grammage { get; set; }
        public string remarks { get; set; }
        public string resultCode { get; set; }
    }
}