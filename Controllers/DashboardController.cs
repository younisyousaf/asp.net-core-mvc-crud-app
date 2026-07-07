using first_mvc_web_app.Data;
using Microsoft.AspNetCore.Mvc;

namespace first_mvc_web_app.Controllers
{
    public class DashboardController(AppDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var productsList = _context.Products.ToList();
            return View();
        }
    }
}
