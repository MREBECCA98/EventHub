using Microsoft.AspNetCore.Mvc;
//Collegamento alla cartella Data-->ApplicationDbContext
using EventHub.Data;
using Microsoft.EntityFrameworkCore;
using EventHub.Models;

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

        //Index
        public async Task<IActionResult> Index()
        {

            return View(await _context.Eventi.ToListAsync());
        }

        //Create GET
        public IActionResult Create()
        { return View(); }

        //Create POST
        [HttpPost]
        public async Task<IActionResult> Create(Evento evento)
        {
            if (ModelState.IsValid)
            {
                _context.Add(evento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(evento);
        }


    }
}
