using Microsoft.AspNetCore.Mvc;
using SV22T1020008.BusinessLayers;
using SV22T1020008.Models.Catalog;
using SV22T1020008.Shop.AppCodes;
using SV22T1020008.Shop.Models.Product;

namespace SV22T1020008.Shop.Controllers
{
    public class ProductController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, string searchValue = "", int categoryID = 0, int supplierID = 0, decimal? minPrice = null, decimal? maxPrice = null)
        {
            var input = new ProductSearchInput
            {
                Page = page,
                PageSize = ApplicationContext.PageSize,
                SearchValue = searchValue,
                CategoryID = categoryID,
                SupplierID = supplierID,
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };

            var data = await CatalogDataService.ListProductsAsync(input);
            var model = new ProductListViewModel
            {
                SearchInput = input,
                Data = data,
                Categories = await SelectListHelper.Categories(categoryID),
                Suppliers = await SelectListHelper.Suppliers(supplierID)
            };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, string? returnUrl = null)
        {
            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null)
                return RedirectToAction(nameof(Index));

            ViewBag.Attributes = await CatalogDataService.ListAttributesAsync(id);
            ViewBag.Photos = await CatalogDataService.ListPhotosAsync(id);
            ViewBag.ReturnUrl = string.IsNullOrWhiteSpace(returnUrl) ? Url.Action(nameof(Index)) : returnUrl;
            return View(product);
        }
    }
}
