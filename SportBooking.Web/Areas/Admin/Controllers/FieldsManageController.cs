using Microsoft.AspNetCore.Mvc;
using SportBooking.Application.Fields;
using SportBooking.Application.Fields.Dtos;
using SportBooking.Web.Areas.Admin.Models;
using SportBooking.Web.Models;
using System.Linq;
using System.Net.Http.Headers;

namespace SportBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class FieldsManageController : Controller
    {
        public readonly IFieldService _service;
        public FieldsManageController(IFieldService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var fields = await _service.GetAllFieldsAsync(ct);
            if (fields is null) return NotFound();

            var viewModel = fields.Select(f => new AdminFieldsViewModel
            {
                id = f.id,
                VenueName = f.VenueName,
                FieldName = f.Name,
                FieldType = f.FieldType,
                isActive = f.isActive,
                ImageUrl = f.ImageUrl
            }).ToList();

            return View(viewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            if (HttpContext.Session.GetString("UserRole") != Domain.Enums.UserRole.Admin.ToString())
                return NotFound();
            var result = await _service.DeleteFieldAsync(id, ct);
            if (result == null)
            {
                return NotFound();
            }
            TempData["Success"] = "Xóa sân thành công.";
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> ToggleActive(int id, CancellationToken ct)
        {
            if (HttpContext.Session.GetString("UserRole") != Domain.Enums.UserRole.Admin.ToString())
                return NotFound();
            var result = await _service.ToggleFieldActiveStatusAsync(id, ct);
            if (result == null)
            {
                return NotFound();
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            if (HttpContext.Session.GetString("UserRole") != Domain.Enums.UserRole.Admin.ToString())
                return NotFound();
            var field = await _service.GetFieldsByIdAsync(id, ct);
            if (field == null)
            {
                return NotFound();
            }
            var viewModel = new AdminFieldsViewModel
            {
                id = field.id,
                VenueName = field.VenueName,
                FieldName = field.Name,
                FieldType = field.FieldType,
                isActive = field.isActive,
                ImageUrl = field.ImageUrl
            };
            return View(viewModel);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AdminFieldsViewModel model, CancellationToken ct)
        {
            if (HttpContext.Session.GetString("UserRole") != Domain.Enums.UserRole.Admin.ToString())
                return NotFound();
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _service.EditFieldAsync(model.id, ct);
            if (result == null)
            {
                return NotFound();
            }
            TempData["Success"] = "Cập nhật sân thành công.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            if (HttpContext.Session.GetString("UserRole") != Domain.Enums.UserRole.Admin.ToString())
                return NotFound();
            return View(new AdminFieldsViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdminFieldsViewModel model, CancellationToken ct)
        {
            if (HttpContext.Session.GetString("UserRole") != Domain.Enums.UserRole.Admin.ToString())
                return NotFound();
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var dto = new CreateFieldDto(
                Name: model.FieldName,
                FieldType: model.FieldType,
                ImageContent: model.ImageContent,
                OriginalFileName: model.ImageUrl,
                IsActive: model.isActive
            );
            var result = await _service.CreateFieldAsync(model.id, dto, ct);
            if (result == null)
            {
                return NotFound();
            }
            TempData["Success"] = "Tạo sân thành công.";
            return RedirectToAction("Index");
        }
    }
}
