using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportBooking.Application;
using SportBooking.Application.Common.Interfaces;
using SportBooking.Domain.Entities;
using SportBooking.Web.Areas.Admin.Models;

namespace SportBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminHomeController : Controller
    {
        public IApplicationDbContext _ctx;
        public AdminHomeController(IApplicationDbContext ctx)
        {
            _ctx = ctx;
        }
        public async Task<IActionResult> Dashboard(string? keyword)
        {
            keyword = keyword?.Trim();
            var query = _ctx.Users.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                var hasBookingId = int.TryParse(keyword, out var bookingId);

                query = query.Where(u =>
                    u.FullName.Contains(keyword) ||
                    u.Email.Contains(keyword) ||
                    u.Phone.Contains(keyword) ||
                    (hasBookingId && u.Bookings.Any(b => b.Id == bookingId)) ||
                    u.Venues.Any(v =>
                        v.Name.Contains(keyword) ||
                        v.Address.Contains(keyword) ||
                        v.Fields.Any(f => f.Name.Contains(keyword))));
            }

            var model = await query
                .OrderBy(u => u.FullName)
                .Select(u => new DashboardViewModel.UserSummaryDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Phone = u.Phone,
                    BookingCount = u.Bookings.Count(),
                    VenueCount = u.Venues.Count(),
                    FieldCount = u.Venues.SelectMany(v => v.Fields).Count(),
                    Venues = u.Venues.Select(v => new DashboardViewModel.VenueSummaryDto
                    {
                        Name = v.Name,
                        Address = v.Address,
                        FieldCount = v.Fields.Count()
                    }).ToList()
                })
                .ToListAsync();

            ViewBag.Keyword = keyword;
            return View(model);
        }
    }
}
