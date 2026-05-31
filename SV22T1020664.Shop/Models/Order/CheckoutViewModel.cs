using Microsoft.AspNetCore.Mvc.Rendering;
using SV22T1020664.Models.Sales;
using System.ComponentModel.DataAnnotations;

namespace SV22T1020664.Shop.Models.Order
{
    public class CheckoutViewModel
    {
        [Display(Name = "Người nhận")]
        [Required(ErrorMessage = "Vui lòng nhập người nhận")]
        public string ReceiverName { get; set; } = "";

        [Display(Name = "Số điện thoại")]
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        public string ReceiverPhone { get; set; } = "";

        [Display(Name = "Tỉnh/thành giao hàng")]
        [Required(ErrorMessage = "Vui lòng chọn tỉnh/thành")]
        public string DeliveryProvince { get; set; } = "";

        [Display(Name = "Địa chỉ giao hàng")]
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        public string DeliveryAddress { get; set; } = "";

        public List<SelectListItem> Provinces { get; set; } = new();
        public List<OrderDetailViewInfo> CartItems { get; set; } = new();
        public decimal Total => CartItems.Sum(x => x.Quantity * x.SalePrice);
    }
}
