using Microsoft.AspNetCore.Mvc;

namespace Stock.API.Controllers
{
    public class StocksController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
