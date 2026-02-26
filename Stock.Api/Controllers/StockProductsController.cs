using Microsoft.AspNetCore.Mvc;

namespace Stock.API.Controllers
{
    public class StockProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
