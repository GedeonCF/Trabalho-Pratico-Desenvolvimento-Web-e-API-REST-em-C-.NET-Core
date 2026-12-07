using Microsoft.AspNetCore.Mvc;

namespace Estoque.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Products");
    public IActionResult Error() => View();
}
