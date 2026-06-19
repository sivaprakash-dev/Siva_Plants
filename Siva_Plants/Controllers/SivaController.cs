using Microsoft.AspNetCore.Mvc;
using Siva_Plants.Models;

namespace Siva_Plants.Controllers
{
    
    public class SivaController : Controller
    {
        private readonly PlantDbContext _context;

        public SivaController(PlantDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Index(Plant context)
        {
            if (ModelState.IsValid) 
            {
                _context.Plants.Add(context);
                _context.SaveChanges();
                return RedirectToAction("Read");
            }
            return View();
        }

        public IActionResult Read()
        {
            var pl=_context.Plants.ToList();
            return View(pl);

        }
    }
}
