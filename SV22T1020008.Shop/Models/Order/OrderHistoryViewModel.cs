using Microsoft.AspNetCore.Mvc.Rendering;
using SV22T1020008.Models.Common;
using SV22T1020008.Models.Sales;

namespace SV22T1020008.Shop.Models.Order
{
    public class OrderHistoryViewModel
    {
        public OrderSearchInput SearchInput { get; set; } = new();
        public PagedResult<OrderViewInfo> Data { get; set; } = new();
        public List<SelectListItem> Statuses { get; set; } = new();
    }
}
