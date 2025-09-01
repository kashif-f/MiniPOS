using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MiniPOS.Controllers
{
    public class StockController : Controller
    {
        // GET: Stock
        public ActionResult Ledger()
        {
            return View();
        }
        public ActionResult Report()
        {
            return View();
        }
    }
}