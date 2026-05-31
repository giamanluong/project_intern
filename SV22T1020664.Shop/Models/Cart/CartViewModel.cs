using SV22T1020664.Models.Sales;

namespace SV22T1020664.Shop.Models.Cart
{
    public class CartViewModel
    {
        public List<OrderDetailViewInfo> Items { get; set; } = new();
        public decimal Total => Items.Sum(x => x.Quantity * x.SalePrice);
    }
}
