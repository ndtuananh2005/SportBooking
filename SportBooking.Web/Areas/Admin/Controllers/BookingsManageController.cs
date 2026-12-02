using Microsoft.AspNetCore.Mvc;

namespace SportBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BookingsManageController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
