using Microsoft.AspNetCore.Mvc;
using Rejestracja.Models;
using Rejestracja.Models;

namespace Rejestracja.Controllers
{
    public class FormularzController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new RejestracjaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(RejestracjaViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Tu normalnie można by zapisać dane, wysłać e-mail itd.
                return RedirectToAction("Sukces");
            }

            // Jeśli walidacja nie przeszła, wracamy do formularza
            return View(model);
        }

        public IActionResult Sukces()
        {
            ViewBag.Message = "Rejestracja zakończona pomyślnie";
            return View();
        }
    }
}
