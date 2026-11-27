using Microsoft.AspNetCore.Mvc;
//Collegamento alla cartella Data-->ApplicationDbContext
using EventHub.Data;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Controllers
{
    public class EventiController : Controller
    {
        //Collegamento al database
        private readonly ApplicationDbContext _context;

        //Costruttore
        public EventiController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {

            return View(await _context.Eventi.ToListAsync());
        }
    }
}
