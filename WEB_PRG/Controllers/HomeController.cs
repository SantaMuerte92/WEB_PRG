using Microsoft.AspNetCore.Mvc;

namespace WEB_PRG.Controllers
{
    
    public class HomeController : Controller
    {

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

    [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Index(int AID, int Pieces)
        {
         
            TempData["AID"] = AID;
            TempData["Pieces"] = Pieces;
     
            return RedirectToAction("index");
        }
    }
}
