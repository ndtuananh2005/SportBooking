using Microsoft.AspNetCore.Mvc;
using SportBooking.Application.Fields;
using SportBooking.Web.Models;

namespace SportBooking.Web.Controllers
{
    public class FieldsController : Controller
    {
        public readonly IFieldService _ctx;

        public FieldsController(IFieldService ctx)
        {
            _ctx = ctx;
        }
  
        public async Task<IActionResult> Index(int id, CancellationToken ct)
        {
            var prices = await _ctx.GetFieldPricesAsync(id, ct);

            var viewModel = prices.Select(f => new FieldPricesViewModel
            {
                Id = f.Id,
                FieldId = f.FieldId,
                StartTime = f.StartTime,
                EndTime = f.EndTime,
                DayType = f.DayType,
                Price = f.Price
            }).ToList();

            ViewBag.FieldId = id;
            return View(viewModel);
        }
    }
}
