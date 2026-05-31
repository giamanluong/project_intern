using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020664.BusinessLayers;
using SV22T1020664.Models.Sales;
using SV22T1020664.Shop.AppCodes;
using SV22T1020664.Shop.Models.Cart;

namespace SV22T1020664.Shop.Controllers
{
    /// <summary>
    /// Controller quản lý các chức năng giỏ hàng của khách hàng:
    /// xem giỏ hàng, thêm sản phẩm, cập nhật số lượng,
    /// xóa từng sản phẩm và xóa toàn bộ giỏ hàng.
    /// </summary>
    [Authorize(Roles = "customer")]
    public class CartController : Controller
    {
        /// <summary>
        /// Hiển thị danh sách sản phẩm hiện có trong giỏ hàng.
        /// </summary>
        /// <returns>Trang giỏ hàng cùng danh sách sản phẩm.</returns>
        [HttpGet]
        public IActionResult Index()
        {
            return View(new CartViewModel { Items = ShoppingCartHelper.GetCart() });
        }

        /// <summary>
        /// Thêm một sản phẩm vào giỏ hàng theo mã sản phẩm và số lượng.
        /// </summary>
        /// <param name="productID">Mã sản phẩm cần thêm.</param>
        /// <param name="quantity">Số lượng sản phẩm, mặc định là 1.</param>
        /// <param name="returnUrl">Đường dẫn quay lại sau khi thêm sản phẩm.</param>
        /// <returns>Chuyển hướng về trang trước hoặc trang giỏ hàng.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productID, int quantity = 1, string? returnUrl = null)
        {
            var product = await CatalogDataService.GetProductAsync(productID);
            if (product == null)
            {
                TempData["Error"] = "Sản phẩm không tồn tại.";
                return RedirectToAction("Index", "Product");
            }

            if (quantity < 1) quantity = 1;

            ShoppingCartHelper.AddItem(new OrderDetailViewInfo
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                Unit = product.Unit,
                Quantity = quantity,
                SalePrice = product.Price,
                Photo = product.Photo ?? "nophoto.png"
            });

            TempData["Success"] = "Đã thêm sản phẩm vào giỏ hàng.";

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Cập nhật số lượng của một sản phẩm trong giỏ hàng.
        /// </summary>
        /// <param name="productID">Mã sản phẩm cần cập nhật.</param>
        /// <param name="quantity">Số lượng mới.</param>
        /// <returns>Quay lại trang giỏ hàng.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int productID, int quantity)
        {
            ShoppingCartHelper.UpdateItem(productID, quantity);
            TempData["Success"] = "Giỏ hàng đã được cập nhật.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Xóa một sản phẩm khỏi giỏ hàng.
        /// </summary>
        /// <param name="productID">Mã sản phẩm cần xóa.</param>
        /// <returns>Quay lại trang giỏ hàng.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productID)
        {
            ShoppingCartHelper.RemoveItem(productID);
            TempData["Success"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Xóa toàn bộ sản phẩm trong giỏ hàng.
        /// </summary>
        /// <returns>Quay lại trang giỏ hàng.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            ShoppingCartHelper.Clear();
            TempData["Success"] = "Đã xóa toàn bộ giỏ hàng.";
            return RedirectToAction(nameof(Index));
        }
    }
}