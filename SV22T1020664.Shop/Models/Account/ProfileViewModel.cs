using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SV22T1020664.Shop.Models.Account
{
    public class ProfileViewModel
    {
        public int CustomerID { get; set; }

        [Display(Name = "Họ và tên")]
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        public string CustomerName { get; set; } = "";

        [Display(Name = "Tên liên hệ")]
        public string ContactName { get; set; } = "";

        [Display(Name = "Email")]
        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = "";

        [Display(Name = "Số điện thoại")]
        public string? Phone { get; set; }

        [Display(Name = "Tỉnh/thành")]
        public string? Province { get; set; }

        [Display(Name = "Địa chỉ")]
        public string? Address { get; set; }

        public List<SelectListItem> Provinces { get; set; } = new();
    }
}
