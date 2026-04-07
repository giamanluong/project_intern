using Microsoft.AspNetCore.Mvc.Rendering;
using SV22T1020008.Models.Catalog;
using SV22T1020008.Models.Common;

namespace SV22T1020008.Shop.Models.Product
{
    public class ProductListViewModel
    {
        public ProductSearchInput SearchInput { get; set; } = new();
        public PagedResult<SV22T1020008.Models.Catalog.Product> Data { get; set; } = new();
        public List<SelectListItem> Categories { get; set; } = new();
        public List<SelectListItem> Suppliers { get; set; } = new();
    }
}
