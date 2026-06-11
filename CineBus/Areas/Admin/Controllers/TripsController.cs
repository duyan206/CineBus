using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CineBus.Data;
using CineBus.Models;

namespace CineBus.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TripsController : Controller
    {
        private readonly CineBusDbProContext _context;

        public TripsController(CineBusDbProContext context)
        {
            _context = context;
        }

        // GET: Trips
        public async Task<IActionResult> Index()
        {
            var cineBusDbProContext = _context.Trips.Include(t => t.Bus).Include(t => t.Driver).Include(t => t.Route);
            return View(await cineBusDbProContext.ToListAsync());
        }

        // GET: Trips/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trip = await _context.Trips
                .Include(t => t.Bus)
                .Include(t => t.Driver)
                .Include(t => t.Route)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (trip == null)
            {
                return NotFound();
            }

            return View(trip);
        }

        // GET: Trips/Create
        public IActionResult Create()
        {
            ViewData["BusId"] = new SelectList(_context.Buses, "Id", "Id");
            ViewData["DriverId"] = new SelectList(_context.Users, "Id", "Id");
            ViewData["RouteId"] = new SelectList(_context.Routes, "Id", "Id");
            return View();
        }

        // POST: Trips/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,RouteId,BusId,DriverId,DepartureDate,DepartureTime,ActualPrice,TripStatus")] Trip trip)
        {
            if (ModelState.IsValid)
            {
                // Overlap validation
                var existingTrip = await _context.Trips
                    .Include(t => t.Route)
                    .Where(t => t.BusId == trip.BusId && t.DepartureDate == trip.DepartureDate)
                    .ToListAsync();
                    
                var route = await _context.Routes.FindAsync(trip.RouteId);
                var duration = route?.DurationEstimated ?? new TimeOnly(2, 0);
                
                var isOverlap = existingTrip.Any(t => {
                    var start = t.DepartureTime;
                    var end = start.Add(t.Route?.DurationEstimated.ToTimeSpan() ?? new TimeSpan(2,0,0));
                    
                    var newStart = trip.DepartureTime;
                    var newEnd = newStart.Add(duration.ToTimeSpan());
                    
                    return (newStart >= start && newStart <= end) || (newEnd >= start && newEnd <= end);
                });

                if (isOverlap)
                {
                    ModelState.AddModelError("DepartureTime", "Lỗi: Xe này đã có chuyến chạy trong khoảng thời gian này!");
                    ViewData["BusId"] = new SelectList(_context.Buses, "Id", "BusNumber", trip.BusId);
                    ViewData["DriverId"] = new SelectList(_context.Users, "Id", "Id", trip.DriverId);
                    ViewData["RouteId"] = new SelectList(_context.Routes, "Id", "Id", trip.RouteId);
                    return View(trip);
                }

                _context.Add(trip);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BusId"] = new SelectList(_context.Buses, "Id", "BusNumber", trip.BusId);
            ViewData["DriverId"] = new SelectList(_context.Users, "Id", "Id", trip.DriverId);
            ViewData["RouteId"] = new SelectList(_context.Routes, "Id", "Id", trip.RouteId);
            return View(trip);
        }

        // GET: Trips/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trip = await _context.Trips.FindAsync(id);
            if (trip == null)
            {
                return NotFound();
            }
            ViewData["BusId"] = new SelectList(_context.Buses, "Id", "Id", trip.BusId);
            ViewData["DriverId"] = new SelectList(_context.Users, "Id", "Id", trip.DriverId);
            ViewData["RouteId"] = new SelectList(_context.Routes, "Id", "Id", trip.RouteId);
            return View(trip);
        }

        // POST: Trips/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,RouteId,BusId,DriverId,DepartureDate,DepartureTime,ActualPrice,TripStatus")] Trip trip)
        {
            if (id != trip.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(trip);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TripExists(trip.Id))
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
            ViewData["BusId"] = new SelectList(_context.Buses, "Id", "Id", trip.BusId);
            ViewData["DriverId"] = new SelectList(_context.Users, "Id", "Id", trip.DriverId);
            ViewData["RouteId"] = new SelectList(_context.Routes, "Id", "Id", trip.RouteId);
            return View(trip);
        }

        // GET: Trips/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trip = await _context.Trips
                .Include(t => t.Bus)
                .Include(t => t.Driver)
                .Include(t => t.Route)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (trip == null)
            {
                return NotFound();
            }

            return View(trip);
        }

        // POST: Trips/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var trip = await _context.Trips.FindAsync(id);
            if (trip != null)
            {
                _context.Trips.Remove(trip);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TripExists(int id)
        {
            return _context.Trips.Any(e => e.Id == id);
        }
    }
}
