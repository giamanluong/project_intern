using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020664.BusinessLayers;
using SV22T1020664.Models.Partner;
using SV22T1020664.Models.Sales;
using SV22T1020664.Shop.AppCodes;
using SV22T1020664.Shop.Models.Order;

namespace SV22T1020664.Shop.Controllers
{
    [Authorize(Roles = "customer")]
    public class OrderController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var cart = ShoppingCartHelper.GetCart();
            if (!cart.Any())
            {
                TempData["Error"] = "Giỏ hàng đang trống.";
                return RedirectToAction("Index", "Cart");
            }

            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return RedirectToAction("Login", "Account");

            var model = new CheckoutViewModel
            {
                ReceiverName = string.IsNullOrWhiteSpace(customer.ContactName) ? customer.CustomerName : customer.ContactName,
                ReceiverPhone = customer.Phone ?? "",
                DeliveryProvince = customer.Province ?? "",
                DeliveryAddress = customer.Address ?? "",
                CartItems = cart,
                Provinces = await SelectListHelper.Provinces(customer.Province)
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            model.CartItems = ShoppingCartHelper.GetCart();
            model.Provinces = await SelectListHelper.Provinces(model.DeliveryProvince);

            if (!model.CartItems.Any())
            {
                TempData["Error"] = "Giỏ hàng đang trống.";
                return RedirectToAction("Index", "Cart");
            }

            if (!ModelState.IsValid)
                return View(model);

            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return RedirectToAction("Login", "Account");

            customer.ContactName = model.ReceiverName.Trim();
            customer.Phone = model.ReceiverPhone.Trim();
            customer.Province = model.DeliveryProvince;
            customer.Address = model.DeliveryAddress.Trim();
            await PartnerDataService.UpdateCustomerAsync(customer);

            int orderId = await SalesDataService.AddOrderAsync(customer.CustomerID, model.DeliveryProvince, model.DeliveryAddress, model.CartItems);
            if (orderId <= 0)
            {
                ModelState.AddModelError("", "Không thể đặt hàng. Vui lòng thử lại.");
                return View(model);
            }

            ShoppingCartHelper.Clear();
            return RedirectToAction(nameof(Success), new { id = orderId });
        }

        [HttpGet]
        public IActionResult Success(int id)
        {
            ViewBag.OrderID = id;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> History(int page = 1, int? status = null)
        {
            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return RedirectToAction("Login", "Account");

            var input = new OrderSearchInput
            {
                Page = page,
                PageSize = ApplicationContext.PageSize,
                CustomerID = customer.CustomerID,
                Status = status.HasValue ? (OrderStatusEnum)status.Value : null
            };

            var data = await SalesDataService.ListOrdersAsync(input);
            var model = new OrderHistoryViewModel
            {
                SearchInput = input,
                Data = data,
                Statuses = SelectListHelper.OrderStatuses(input.Status)
            };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return RedirectToAction("Login", "Account");

            var order = await SalesDataService.GetOrderAsync(id);
            if (order == null || order.CustomerID != customer.CustomerID)
            {
                TempData["Error"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction(nameof(History));
            }

            ViewBag.Details = await SalesDataService.ListDetailsAsync(id);
            return View(order);
        }

        private async Task<Customer?> GetCurrentCustomerAsync()
        {
            var user = User.GetUserData();
            if (user == null || !int.TryParse(user.UserId, out int customerId))
                return null;
            return await PartnerDataService.GetCustomerAsync(customerId);
        }
    }
}
