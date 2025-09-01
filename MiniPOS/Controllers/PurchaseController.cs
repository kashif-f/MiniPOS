using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MiniPOS.Controllers
{
    public class PurchaseController : Controller
    {
        // GET: Purchase
        public ActionResult New()
        {
            return View();
        }
        public ActionResult History()
        {
            return View();
        }
    }
}