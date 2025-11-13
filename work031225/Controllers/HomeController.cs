using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using work031225.Models;

namespace work031225.Controllers
{
    public class HomeController : Controller
    {

        private string _connectionString = @"Data Source=.\sqlexpress;Initial Catalog=Northwnd;Integrated Security=true;TrustServerCertificate=yes;";
        public IActionResult Index()
        {
            var db = new NorthwndDb(_connectionString);
            var ovm = new OrdersViewModel
            {
                orders = db.GetOrders()
            };
            return View(ovm);
        }

    }
}
