using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MiniPOS.Controllers
{
    public class ReportingController : Controller
    {
        // GET: Reporting
        public ActionResult StockReport()
        {
            return View();
        }
        public ActionResult PurchaseReport()
        {
            return View();
        }
        public ActionResult SaleReport()
        {
            return View();
        }
        public ActionResult IncomeReport()
        {
            return View();
        }
        public ActionResult ExpenseReport()
        {
            return View();
        }
    }
}