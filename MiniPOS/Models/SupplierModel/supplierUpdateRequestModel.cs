using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.Models.SupplierModel
{
    public class supplierUpdateRequestModel
    {
        public string supplier_id { get; set; }
       
        public string supplier_name { get; set; }
        public string supplier_address { get; set; }

        public string supplier_phoneNo { get; set; }

        public string supplier_email { get; set; }
        public string supplier_contactPerson { get; set; }
        public string supplier_contactPersonPhone { get; set; }
    }
}