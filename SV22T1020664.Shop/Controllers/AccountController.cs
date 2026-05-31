using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020664.BusinessLayers;
using SV22T1020664.Models.Partner;
using SV22T1020664.Shop.AppCodes;
using SV22T1020664.Shop.Models.Account;

namespace SV22T1020664.Shop.Controllers
{
    /// <summary>
    /// Controller quản lý các chức năng tài khoản khách hàng trong hệ thống Shop,
    /// bao gồm đăng nhập, đăng ký, quản lý hồ sơ cá nhân,
    /// đổi mật khẩu và đăng xuất.
    /// </summary>
    public class AccountController : Controller
    {
        /// <summary>
        /// Hiển thị giao diện đăng nhập cho khách hàng.
        /// </summary>
        /// <param name="returnUrl">Đường dẫn chuyển hướng sau khi đăng nhập thành công.</param>
        /// <returns>Trang đăng nhập.</returns>
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        /// <summary>
        /// Xử lý đăng nhập khách hàng bằng email và mật khẩu,
        /// xác thực tài khoản, tạo cookie đăng nhập
        /// và chuyển hướng về trang chủ hoặc trang trước đó.
        /// </summary>
        /// <param name="model">Thông tin đăng nhập từ form.</param>
        /// <param name="returnUrl">Đường dẫn quay lại sau đăng nhập.</param>
        /// <returns>Kết quả đăng nhập.</returns>
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
                return View(model);

            var user = await SecurityDataService.AuthorizeAsync(model.Email.Trim(), model.Password);
            if (user == null || !user.RoleNames.Contains("customer", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng");
                return View(model);
            }

            var principal = new ShopUserData
            {
                UserId = user.UserId,
                UserName = user.UserName,
                DisplayName = user.DisplayName,
                Email = user.Email,
                Photo = user.Photo,
                Roles = user.RoleNames.Replace(";", ",")
                                      .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                      .Select(x => x.Trim())
                                      .ToList()
            }.CreatePrincipal();

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Hiển thị giao diện đăng ký tài khoản khách hàng mới.
        /// </summary>
        /// <returns>Trang đăng ký.</returns>
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        /// <summary>
        /// Xử lý đăng ký tài khoản mới cho khách hàng,
        /// kiểm tra email đã tồn tại và lưu thông tin khách hàng vào hệ thống.
        /// </summary>
        /// <param name="model">Thông tin đăng ký.</param>
        /// <returns>Kết quả đăng ký.</returns>
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool emailAvailable = await PartnerDataService.ValidateCustomerEmailAsync(model.Email.Trim());
            if (!emailAvailable)
            {
                ModelState.AddModelError(nameof(model.Email), "Email này đã được sử dụng, vui lòng đăng ký email khác");
                return View(model);
            }

            var customer = new Customer
            {
                CustomerName = model.CustomerName.Trim(),
                ContactName = model.CustomerName.Trim(),
                Email = model.Email.Trim(),
                Password = model.Password,
                IsLocked = false
            };

            int customerId = await PartnerDataService.AddCustomerAsync(customer);
            if (customerId <= 0)
            {
                ModelState.AddModelError("", "Đăng ký không thành công. Vui lòng thử lại.");
                return View(model);
            }

            TempData["Success"] = "Đăng ký tài khoản thành công. Bạn hãy đăng nhập để tiếp tục.";
            return RedirectToAction(nameof(Login));
        }

        /// <summary>
        /// Hiển thị thông tin hồ sơ cá nhân của khách hàng đang đăng nhập.
        /// </summary>
        /// <returns>Trang hồ sơ cá nhân.</returns>
        [Authorize(Roles = "customer")]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return RedirectToAction(nameof(Login));

            var model = new ProfileViewModel
            {
                CustomerID = customer.CustomerID,
                CustomerName = customer.CustomerName,
                ContactName = string.IsNullOrWhiteSpace(customer.ContactName) ? customer.CustomerName : customer.ContactName,
                Email = customer.Email,
                Phone = customer.Phone,
                Province = customer.Province,
                Address = customer.Address,
                Provinces = await SelectListHelper.Provinces(customer.Province)
            };

            return View(model);
        }

        /// <summary>
        /// Cập nhật thông tin hồ sơ cá nhân của khách hàng,
        /// bao gồm họ tên, email, số điện thoại, địa chỉ và tỉnh thành.
        /// </summary>
        /// <param name="model">Thông tin hồ sơ cần cập nhật.</param>
        /// <returns>Kết quả cập nhật hồ sơ.</returns>
        [Authorize(Roles = "customer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            model.Provinces = await SelectListHelper.Provinces(model.Province);
            if (!ModelState.IsValid)
                return View(model);

            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return RedirectToAction(nameof(Login));

            bool emailAvailable = await PartnerDataService.ValidateCustomerEmailAsync(model.Email.Trim(), customer.CustomerID);
            if (!emailAvailable)
            {
                ModelState.AddModelError(nameof(model.Email), "Email này đã được sử dụng bởi tài khoản khác");
                return View(model);
            }

            customer.CustomerName = model.CustomerName.Trim();
            customer.ContactName = string.IsNullOrWhiteSpace(model.ContactName) ? model.CustomerName.Trim() : model.ContactName.Trim();
            customer.Email = model.Email.Trim();
            customer.Phone = model.Phone?.Trim();
            customer.Province = model.Province;
            customer.Address = model.Address?.Trim();

            bool updated = await PartnerDataService.UpdateCustomerAsync(customer);
            if (!updated)
            {
                ModelState.AddModelError("", "Không thể cập nhật thông tin cá nhân");
                return View(model);
            }

            await RefreshLoginAsync(customer);
            TempData["Success"] = "Cập nhật thông tin cá nhân thành công.";
            return RedirectToAction(nameof(Profile));
        }

        /// <summary>
        /// Hiển thị giao diện đổi mật khẩu cho khách hàng.
        /// </summary>
        /// <returns>Trang đổi mật khẩu.</returns>
        [Authorize(Roles = "customer")]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        /// <summary>
        /// Xử lý đổi mật khẩu cho khách hàng,
        /// kiểm tra mật khẩu hiện tại và cập nhật mật khẩu mới.
        /// </summary>
        /// <param name="model">Thông tin đổi mật khẩu.</param>
        /// <returns>Kết quả đổi mật khẩu.</returns>
        [Authorize(Roles = "customer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = User.GetUserData();
            if (user == null) return RedirectToAction(nameof(Login));

            bool valid = await PartnerDataService.VerifyCustomerPasswordAsync(user.UserName ?? "", model.CurrentPassword);
            if (!valid)
            {
                ModelState.AddModelError(nameof(model.CurrentPassword), "Mật khẩu hiện tại không đúng");
                return View(model);
            }

            bool changed = await PartnerDataService.ChangeCustomerPasswordAsync(user.UserName ?? "", model.NewPassword);
            if (!changed)
            {
                ModelState.AddModelError("", "Đổi mật khẩu không thành công");
                return View(model);
            }

            TempData["Success"] = "Đổi mật khẩu thành công.";
            return RedirectToAction(nameof(Profile));
        }

        /// <summary>
        /// Đăng xuất tài khoản khách hàng,
        /// xóa giỏ hàng, session và cookie đăng nhập.
        /// </summary>
        /// <returns>Chuyển hướng về trang đăng nhập.</returns>

        [Authorize(Roles = "customer")]
        public async Task<IActionResult> Logout()
        {
            ShoppingCartHelper.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
        /// <summary>
        /// Hiển thị trang thông báo từ chối truy cập
        /// khi người dùng không có quyền.
        /// </summary>
        /// <returns>Trang AccessDenied.</returns>
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        /// <summary>
        /// Lấy thông tin khách hàng hiện đang đăng nhập
        /// dựa trên dữ liệu người dùng trong cookie.
        /// </summary>
        /// <returns>Thông tin khách hàng hiện tại.</returns>
        private async Task<Customer?> GetCurrentCustomerAsync()
        {
            var user = User.GetUserData();
            if (user == null || !int.TryParse(user.UserId, out int customerId))
                return null;
            return await PartnerDataService.GetCustomerAsync(customerId);
        }


        /// <summary>
        /// Làm mới thông tin đăng nhập sau khi cập nhật hồ sơ,
        /// cập nhật lại cookie authentication.
        /// </summary>
        /// <param name="customer">Thông tin khách hàng mới nhất.</param>
        private async Task RefreshLoginAsync(Customer customer)
        {
            var principal = new ShopUserData
            {
                UserId = customer.CustomerID.ToString(),
                UserName = customer.Email,
                DisplayName = customer.CustomerName,
                Email = customer.Email,
                Photo = "",
                Roles = new List<string> { "customer" }
            }.CreatePrincipal();

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }
    }
}
