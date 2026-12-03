using Microsoft.AspNetCore.Mvc;
using SportBooking.Application.Common.Exceptions;
using SportBooking.Application.Venues;
using SportBooking.Application.Venues.Dtos;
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
        private bool IsAdmin() =>
    HttpContext.Session.GetString("UserRole") == Domain.Enums.UserRole.Admin.ToString();
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            if(!IsAdmin())
                return NotFound();

            return View(new CreateViewModel
            {
                OpenTime = new TimeOnly(6, 0),
                CloseTime = new TimeOnly(22, 0)
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateViewModel model,CancellationToken ct)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userRole != Domain.Enums.UserRole.Admin.ToString())
                return NotFound();
            if(userId is null)
                return RedirectToAction("Login", "Accounts", new { area = "" });

            if(!ModelState.IsValid)
            {
                return View(model);
            }

            if(model.OpenTime >= model.CloseTime)
            {
                ModelState.AddModelError(string.Empty, "Thời gian mở cửa phải nhỏ hơn thời gian đóng cửa.");
                return View(model);
            }

            var venues = await _service.CreateVenueAsync(userId.Value, new CreateVenueDto(
                model.Name,
                model.Address,
                model.Phone,
                model.OpenTime,
                model.CloseTime
            ), ct);
            
           
            TempData["Success"] = "Tạo cụm sân thành công.";
            return RedirectToAction("Index");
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

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            if (HttpContext.Session.GetString("UserRole") != Domain.Enums.UserRole.Admin.ToString())
                return NotFound();
            var venue = await _service.GetDetailAsync(id, ct);
            if (venue == null)
            {
                return NotFound();
            }
            var viewModel = new UpdateViewModel
            {
                Id = venue.Id,
                Name = venue.Name,
                Address = venue.Address,
                Phone = venue.Phone,
                OpenTime = venue.OpenTime,
                CloseTime = venue.CloseTime
            };
            return View(viewModel);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateViewModel model, CancellationToken ct)
        {
            if (HttpContext.Session.GetString("UserRole") != Domain.Enums.UserRole.Admin.ToString())
                return NotFound();
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (model.OpenTime >= model.CloseTime)
            {
                ModelState.AddModelError(string.Empty, "Thời gian mở cửa phải nhỏ hơn thời gian đóng cửa.");
                return View(model);
            }
            try
            {
                var venues = await _service.EditVenueAsync(model.Id, new UpdateVenueDto(
                model.Name,
                model.Address,
                model.Phone,
                model.OpenTime,
                model.CloseTime
                ), ct);
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            TempData["Success"] = "Cập nhật cụm sân thành công.";
            return RedirectToAction("Index");
        }
    }
}
