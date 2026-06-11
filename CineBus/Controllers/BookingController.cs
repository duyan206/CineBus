using CineBus.Data;
using CineBus.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace CineBus.Controllers
{
    public class BookingController : Controller
    {
        private readonly CineBusDbProContext _context;

        public BookingController(CineBusDbProContext context)
        {
            _context = context;
        }

        // GET: /Booking/Search
        public async Task<IActionResult> Search(int departureId, int arrivalId, DateOnly date, string timeFilter = "all", string typeFilter = "all")
        {
            var route = await _context.Routes
                .Include(r => r.DepartureStation).ThenInclude(s => s.Province)
                .Include(r => r.ArrivalStation).ThenInclude(s => s.Province)
                .FirstOrDefaultAsync(r => r.DepartureStation.ProvinceId == departureId && r.ArrivalStation.ProvinceId == arrivalId);

            ViewBag.Date = date;
            ViewBag.TimeFilter = timeFilter;
            ViewBag.TypeFilter = typeFilter;

            if (route == null)
            {
                ViewBag.Message = "Không tìm thấy tuyến đường nào phù hợp với tìm kiếm của bạn.";
                return View(new List<Trip>());
            }

            ViewBag.Route = route;

            var tripsQuery = _context.Trips
                .Include(t => t.Bus).ThenInclude(b => b.BusType)
                .Include(t => t.BookingItems)
                .Where(t => t.RouteId == route.Id && t.DepartureDate == date);

            // Filters
            if (timeFilter == "morning")
            {
                tripsQuery = tripsQuery.Where(t => t.DepartureTime < new TimeOnly(12, 0));
            }
            else if (timeFilter == "afternoon")
            {
                tripsQuery = tripsQuery.Where(t => t.DepartureTime >= new TimeOnly(12, 0) && t.DepartureTime < new TimeOnly(18, 0));
            }
            else if (timeFilter == "evening")
            {
                tripsQuery = tripsQuery.Where(t => t.DepartureTime >= new TimeOnly(18, 0));
            }

            if (typeFilter != "all")
            {
                int typeId = int.Parse(typeFilter);
                tripsQuery = tripsQuery.Where(t => t.Bus.BusTypeId == typeId);
            }

            var trips = await tripsQuery.OrderBy(t => t.DepartureTime).ToListAsync();
            
            ViewBag.BusTypes = await _context.BusTypes.ToListAsync();

            return View(trips);
        }

        // GET: /Booking/SeatSelection/5
        public async Task<IActionResult> SeatSelection(int id)
        {
            var trip = await _context.Trips
                .Include(t => t.Route).ThenInclude(r => r.DepartureStation).ThenInclude(s => s.Province)
                .Include(t => t.Route).ThenInclude(r => r.ArrivalStation).ThenInclude(s => s.Province)
                .Include(t => t.Bus).ThenInclude(b => b.BusType)
                .Include(t => t.BookingItems)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trip == null) return NotFound();

            return View(trip);
        }
        [HttpPost]
        public async Task<IActionResult> Checkout(int tripId, string selectedSeats)
        {
            if (string.IsNullOrEmpty(selectedSeats)) return RedirectToAction("SeatSelection", new { id = tripId });

            var trip = await _context.Trips
                .Include(t => t.Route).ThenInclude(r => r.DepartureStation).ThenInclude(s => s.Province)
                .Include(t => t.Route).ThenInclude(r => r.ArrivalStation).ThenInclude(s => s.Province)
                .Include(t => t.Bus).ThenInclude(b => b.BusType)
                .FirstOrDefaultAsync(t => t.Id == tripId);

            if (trip == null) return NotFound();

            ViewBag.SelectedSeats = selectedSeats.Split(',').ToList();
            return View(trip);
        }

        [HttpPost]
        public async Task<IActionResult> ProcessBooking(int tripId, string selectedSeats, string guestName, string guestPhone, string guestEmail, string pickup, string dropoff, bool sendZalo)
        {
            var trip = await _context.Trips.FindAsync(tripId);
            if (trip == null) return NotFound();

            var seats = selectedSeats.Split(',').ToList();
            var totalAmount = seats.Count * trip.ActualPrice;

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var booking = new Booking
                {
                    GuestName = guestName,
                    GuestPhone = guestPhone,
                    GuestEmail = guestEmail,
                    PickupLocation = pickup,
                    DropoffLocation = dropoff,
                    TotalAmount = totalAmount,
                    FinalAmount = totalAmount,
                    BookingStatus = "Chờ thanh toán",
                    CreatedAt = DateTime.Now
                };

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                foreach(var seat in seats)
                {
                    _context.BookingItems.Add(new BookingItem
                    {
                        BookingId = booking.Id,
                        TripId = trip.Id,
                        SeatCode = seat,
                        TicketPrice = trip.ActualPrice
                    });
                }
                
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return RedirectToAction("Success", new { id = booking.Id });
            }
            catch(Exception)
            {
                await transaction.RollbackAsync();
                return View("Error");
            }
        }

        public async Task<IActionResult> Success(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.BookingItems).ThenInclude(bi => bi.Trip).ThenInclude(t => t.Route).ThenInclude(r => r.DepartureStation).ThenInclude(s => s.Province)
                .Include(b => b.BookingItems).ThenInclude(bi => bi.Trip).ThenInclude(t => t.Route).ThenInclude(r => r.ArrivalStation).ThenInclude(s => s.Province)
                .FirstOrDefaultAsync(b => b.Id == id);
            return View(booking);
        }
    }
}
