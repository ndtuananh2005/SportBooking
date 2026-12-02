using Microsoft.AspNetCore.Mvc;
using SportBooking.Application.Auth;
using SportBooking.Application.Auth.Dtos;
using SportBooking.Application.Common.Exceptions;
using SportBooking.Web.Models;

namespace SportBooking.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        public AccountController(IAuthService authService) => _authService = authService;

        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _authService.RegisterAsync(
                    new RegisterDto(model.FullName, model.Email, model.Phone, model.Password));

                TempData["Success"] = "Đăng ký thành công, đăng nhập ngay.";
                return RedirectToAction("Login");
            }
            catch (Exception ex) when (ex is ConflictException or BusinessException)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Login() => View(new LoginViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                var user = await _authService.ValidateAsync(model.Email, model.Password);
                if(user == null)
                {
                    TempData["Error"] = "Bạn chưa đăng nhập, vui lòng thử lại.";
                }
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserRole", user.Role.ToString());
                HttpContext.Session.SetString("UserName", user.Fullname);
                TempData["Success"] = "Đăng nhập thành công";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex) when (ex is ConflictException or BusinessException)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }
        public async Task<IActionResult> Profile(int id, ProfileViewModel model)
        {
            var profile = await _authService.Profile(id);
            var modelview = new ProfileViewModel
            {
                Id = profile.Id,
                FullName = profile.Fullname,
                Email = profile.Email,
                Phone = profile.PhoneNumber,
                Ngaytao = profile.CreatedAt.ToString("dd/MM/yyyy")
            };

            return View(modelview);
        }
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
        public int? currentUser => HttpContext.Session.GetInt32("UserId");
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (currentUser == null)
            {
                TempData["Error"] = "Vui lòng đăng nhập để thao tác.";
                return RedirectToAction("Login");
            }

            try
            {
                await _authService.ChangePasswordAsync(
                    currentUser.Value,
                    model.currentpass,
                    model.newpass,
                    ct);

                HttpContext.Session.Clear(); 
                TempData["Success"] = "Thay đổi mật khẩu thành công, vui lòng đăng nhập lại.";
                return RedirectToAction("Login");
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (NotFoundException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Login");
            }
            catch (Exception)
            {
                TempData["Error"] = "Thao tác không thành công do có lỗi trong quá trình xử lý.";
                return View(model);
            }
        }
    }
}
