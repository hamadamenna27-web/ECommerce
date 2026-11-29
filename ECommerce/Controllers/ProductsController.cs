using Microsoft.AspNetCore.Mvc;
using ECommerce.Models;
namespace ECommerce.Controllers
{
    public class ProductsController : Controller
    {
        //https:localhost/Products/Index

        public IActionResult Index()
        {
            return View();
        }
    }
}
