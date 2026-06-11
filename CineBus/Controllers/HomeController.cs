using CineBus.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

using Microsoft.EntityFrameworkCore;

namespace CineBus.Controllers
{
    public class HomeController : Controller
    {
        private readonly Data.CineBusDbProContext _context;

        public HomeController(Data.CineBusDbProContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Provinces = _context.Provinces.ToList();
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Schedule()
        {
            var routes = _context.Routes
                .Include(r => r.DepartureStation).ThenInclude(s => s.Province)
                .Include(r => r.ArrivalStation).ThenInclude(s => s.Province)
                .ToList();
            return View(routes);
        }

        public IActionResult Offers()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
