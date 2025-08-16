using Microsoft.AspNetCore.Mvc;

namespace APICRUD
{
    public class CrudController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
