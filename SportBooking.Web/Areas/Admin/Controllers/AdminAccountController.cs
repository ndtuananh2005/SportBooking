using Microsoft.AspNetCore.Mvc;
using SportBooking.Application.Auth;
using SportBooking.Application.Bookings;
using SportBooking.Application.Common.Exceptions;
using SportBooking.Application.Venues;
using SportBooking.Domain.Entities;
using SportBooking.Domain.Enums;
using SportBooking.Web.Areas.Admin.Models;

namespace SportBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminAccountController : Controller
    {
        public readonly IAuthService _db;
        public readonly IBookingService _bookings;
        public readonly IVenueService _venues;

        public AdminAccountController(IAuthService db, IBookingService bookings, IVenueService venues)
        {
            _db = db;
            _bookings = bookings;
            _venues = venues;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var ktra = HttpContext.Session.GetString("UserRole");
            bool isAdmin;
            if (ktra == UserRole.Admin.ToString())
            {
                isAdmin = true;
            }
            else
            {
                isAdmin = false;
            }
            
            var users = await _db.GetAllUserAsync(ct);
            if (isAdmin == false) return NotFound();
            var model = users.Select(u => new AdminAccountViewModel
            {
                Id = u.Id,
                FullName = u.Fullname,
                Email = u.Email,
                Phone = u.PhoneNumber,
                Role = u.Role.ToString(),
                CreatedAt = u.CreatedAt.ToString("dd/MM/yyyy")
            }).ToList();
            return View(model);
        }
        
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            if (HttpContext.Session.GetString("UserRole") != UserRole.Admin.ToString())
                return NotFound();

            var currentAdminId = HttpContext.Session.GetInt32("UserId");
            if (currentAdminId == id)
            {
                TempData["Error"] = "Không thể tự xóa tài khoản đang đăng nhập.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _db.DeleteAccAsync(id, ct);
                TempData["Success"] = "Xóa tài khoản thành công.";
            }
            catch (NotFoundException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
        

        [HttpGet]
        public async Task<IActionResult> Detail(DetailsAccountViewModel model ,CancellationToken ct)
        {
            if (ModelState.IsValid) return View(model);

            var detail = await _db.Profile(model.Id, ct);

            var modelview = new DetailsAccountViewModel
            {
                Id = detail.Id,
                FullName = detail.Fullname,
                Email = detail.Email,
                Phone = detail.PhoneNumber,
                Ngaytao = detail.CreatedAt.ToString("dd/MM/yyyy"),
                Role = detail.Role.ToString(),
                OwnedCourtCount = detail.OwnedCourtCount,
                BookingCount = detail.BookingCount
            };
            return View(modelview);
        }
       
    }
}
