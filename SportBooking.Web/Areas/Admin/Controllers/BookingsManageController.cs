using Microsoft.AspNetCore.Mvc;
using SportBooking.Application.Bookings;

namespace SportBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BookingsManageController : Controller
    {
        public readonly IBookingService _bookingService;

        public BookingsManageController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public async Task<IActionResult> Index(string? keyword, CancellationToken ct)
        {
            var bookings = await _bookingService.GetAllBookingsAsync(keyword?.Trim(), ct);
            ViewBag.Keyword = keyword;
            return View(bookings);
        }
    }
}
