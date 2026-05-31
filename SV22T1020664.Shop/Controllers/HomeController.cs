using Microsoft.AspNetCore.Mvc;
using SV22T1020664.BusinessLayers;
using SV22T1020664.Models.Catalog;

namespace SV22T1020664.Shop.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var result = await CatalogDataService.ListProductsAsync(new ProductSearchInput
            {
                Page = 1,
                PageSize = 8,
                SearchValue = ""
            });
            return View(result.DataItems);
        }

        public IActionResult Privacy()
        {
            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
