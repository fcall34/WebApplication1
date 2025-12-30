using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class ProveedorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
