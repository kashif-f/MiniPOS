using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MiniPOS.Controllers
{
    public class FinancesController : Controller
    {
        // GET: Finances
        public ActionResult Capital()
        {
            return View();
        }
        public ActionResult Expense()
        {
            return View();
        }
        public ActionResult Income()
        {
            return View();
        }
        public ActionResult ExpenseCategory()
        {
            return View();
        }
        public ActionResult IncomeCategory()
        {
            return View();
        }
        public ActionResult Ledger()
        {
            return View();
        }
        public ActionResult BalanceSheet()
        {
            return View();
        }
        public ActionResult ProfitLoss()
        {
            return View();
        }
        public ActionResult IncomeStatement()
        {
            return View();
        }
        public ActionResult ExpenseSheet()
        {
            return View();
        }
        public ActionResult CustomerOutstanding()
        {
            return View();
        }
        public ActionResult SupplierOutstanding()
        {
            return View();
        }
    }
}