using first_mvc_web_app.Data;
using first_mvc_web_app.DTOs.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace first_mvc_web_app.Controllers
{
    [Authorize]
    public class DashboardController() : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
