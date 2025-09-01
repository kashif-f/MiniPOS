using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MiniPOS.Controllers
{
    public class SaleController : Controller
    {
        // GET: Sale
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