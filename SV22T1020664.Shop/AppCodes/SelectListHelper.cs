using Microsoft.AspNetCore.Mvc.Rendering;
using SV22T1020664.BusinessLayers;
using SV22T1020664.Models.Common;
using SV22T1020664.Models.Sales;

namespace SV22T1020664.Shop.AppCodes
{
    public static class SelectListHelper
    {
        public static async Task<List<SelectListItem>> Provinces(string? selectedValue = null)
        {
            var list = new List<SelectListItem>
            {
                new SelectListItem { Value = "", Text = "-- Chọn tỉnh/thành --" }
            };

            var provinces = await DictionaryDataService.ListProvincesAsync();
            list.AddRange(provinces.Select(p => new SelectListItem
            {
                Value = p.ProvinceName,
                Text = p.ProvinceName,
                Selected = p.ProvinceName == selectedValue
            }));
            return list;
        }

        public static async Task<List<SelectListItem>> Categories(int selectedValue = 0)
        {
            var list = new List<SelectListItem>
            {
                new SelectListItem { Value = "0", Text = "-- Tất cả loại hàng --" }
            };

            var result = await CatalogDataService.ListCategoriesAsync(new PaginationSearchInput
            {
                Page = 1,
                PageSize = 100,
                SearchValue = ""
            });

            list.AddRange(result.DataItems.Select(c => new SelectListItem
            {
                Value = c.CategoryID.ToString(),
                Text = c.CategoryName,
                Selected = c.CategoryID == selectedValue
            }));
            return list;
        }

        public static async Task<List<SelectListItem>> Suppliers(int selectedValue = 0)
        {
            var list = new List<SelectListItem>
            {
                new SelectListItem { Value = "0", Text = "-- Tất cả nhà cung cấp --" }
            };

            var result = await PartnerDataService.ListSuppliersAsync(new PaginationSearchInput
            {
                Page = 1,
                PageSize = 100,
                SearchValue = ""
            });

            list.AddRange(result.DataItems.Select(s => new SelectListItem
            {
                Value = s.SupplierID.ToString(),
                Text = s.SupplierName,
                Selected = s.SupplierID == selectedValue
            }));
            return list;
        }

        public static List<SelectListItem> OrderStatuses(OrderStatusEnum? selected = null)
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "", Text = "-- Tất cả trạng thái --", Selected = selected == null },
                new SelectListItem { Value = ((int)OrderStatusEnum.New).ToString(), Text = OrderStatusEnum.New.GetDescription(), Selected = selected == OrderStatusEnum.New },
                new SelectListItem { Value = ((int)OrderStatusEnum.Accepted).ToString(), Text = OrderStatusEnum.Accepted.GetDescription(), Selected = selected == OrderStatusEnum.Accepted },
                new SelectListItem { Value = ((int)OrderStatusEnum.Shipping).ToString(), Text = OrderStatusEnum.Shipping.GetDescription(), Selected = selected == OrderStatusEnum.Shipping },
                new SelectListItem { Value = ((int)OrderStatusEnum.Completed).ToString(), Text = OrderStatusEnum.Completed.GetDescription(), Selected = selected == OrderStatusEnum.Completed },
                new SelectListItem { Value = ((int)OrderStatusEnum.Rejected).ToString(), Text = OrderStatusEnum.Rejected.GetDescription(), Selected = selected == OrderStatusEnum.Rejected },
                new SelectListItem { Value = ((int)OrderStatusEnum.Cancelled).ToString(), Text = OrderStatusEnum.Cancelled.GetDescription(), Selected = selected == OrderStatusEnum.Cancelled }
            };
        }
    }
}
