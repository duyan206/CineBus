using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CineBus.Data;
using CineBus.Models;
using Route = CineBus.Models.Route;

namespace CineBus.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RoutesController : Controller
    {
        private readonly CineBusDbProContext _context;

        public RoutesController(CineBusDbProContext context)
        {
            _context = context;
        }

        // GET: Routes
        public async Task<IActionResult> Index()
        {
            var cineBusDbProContext = _context.Routes.Include(r => r.ArrivalStation).Include(r => r.DepartureStation);
            return View(await cineBusDbProContext.ToListAsync());
        }

        // GET: Routes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var route = await _context.Routes
                .Include(r => r.ArrivalStation)
                .Include(r => r.DepartureStation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (route == null)
            {
                return NotFound();
            }

            return View(route);
        }

        // GET: Routes/Create
        public IActionResult Create()
        {
            ViewData["ArrivalStationId"] = new SelectList(_context.Stations, "Id", "Id");
            ViewData["DepartureStationId"] = new SelectList(_context.Stations, "Id", "Id");
            return View();
        }

        // POST: Routes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,DepartureStationId,ArrivalStationId,DistanceKm,DurationEstimated,BasePrice")] Route route)
        {
            if (ModelState.IsValid)
            {
                _context.Add(route);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ArrivalStationId"] = new SelectList(_context.Stations, "Id", "Id", route.ArrivalStationId);
            ViewData["DepartureStationId"] = new SelectList(_context.Stations, "Id", "Id", route.DepartureStationId);
            return View(route);
        }

        // GET: Routes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var route = await _context.Routes.FindAsync(id);
            if (route == null)
            {
                return NotFound();
            }
            ViewData["ArrivalStationId"] = new SelectList(_context.Stations, "Id", "Id", route.ArrivalStationId);
            ViewData["DepartureStationId"] = new SelectList(_context.Stations, "Id", "Id", route.DepartureStationId);
            return View(route);
        }

        // POST: Routes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DepartureStationId,ArrivalStationId,DistanceKm,DurationEstimated,BasePrice")] Route route)
        {
            if (id != route.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(route);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RouteExists(route.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ArrivalStationId"] = new SelectList(_context.Stations, "Id", "Id", route.ArrivalStationId);
            ViewData["DepartureStationId"] = new SelectList(_context.Stations, "Id", "Id", route.DepartureStationId);
            return View(route);
        }

        // GET: Routes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var route = await _context.Routes
                .Include(r => r.ArrivalStation)
                .Include(r => r.DepartureStation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (route == null)
            {
                return NotFound();
            }

            return View(route);
        }

        // POST: Routes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var route = await _context.Routes.FindAsync(id);
            if (route != null)
            {
                _context.Routes.Remove(route);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RouteExists(int id)
        {
            return _context.Routes.Any(e => e.Id == id);
        }
    }
}
