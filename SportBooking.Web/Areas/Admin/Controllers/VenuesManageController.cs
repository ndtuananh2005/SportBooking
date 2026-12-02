using Microsoft.AspNetCore.Mvc;
using SportBooking.Application.Venues;
using SportBooking.Web.Areas.Admin.Models;

namespace SportBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class VenuesManageController : Controller
    {
        public readonly IVenueService _service;
        public VenuesManageController(IVenueService service)
        {
            _service = service;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var getVenues = await _service.GetAllAsync(ct);

            var venues = getVenues.Select(v => new AdminVenuesViewModel 
            {
                Id = v.Id,
                Name = v.Name,
                Address = v.Address,
                Phone = v.Phone,
                OpenTime = v.OpenTime.ToString("HH:mm"),
                CloseTime = v.CloseTime.ToString("HH:mm"),
                FieldCount = v.FieldCount,
                MinPrice = v.MinPrice,
                ThumbnailUrl = v.ThumbnailUrl
            }).ToList();
            return View(venues);
        }

        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            if (HttpContext.Session.GetString("UserRole") != Domain.Enums.UserRole.Admin.ToString())
                return NotFound();
            var result = await _service.DeleteVenueAsync(id, ct);
            if(result.FieldCount > 0)
            {
                TempData["Error"] = "Không thể xóa cụm sân này vì vẫn còn sân con.";
                return RedirectToAction("Index");
            }
            if (result == null)
            {
                return NotFound();
            }
            TempData["Success"] = "Xóa cụm sân thành công.";
            return RedirectToAction("Index");
        }
    }
}
