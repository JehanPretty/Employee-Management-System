using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebsiteAppp.Controllers
{
    public class RolesController : Controller
    {
        
        public IActionResult Index()
        {
            return View();
        }
    }
}
