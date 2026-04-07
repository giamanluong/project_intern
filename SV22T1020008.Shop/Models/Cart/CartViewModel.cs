using SV22T1020008.Models.Sales;

namespace SV22T1020008.Shop.Models.Cart
{
    public class CartViewModel
    {
        public List<OrderDetailViewInfo> Items { get; set; } = new();
        public decimal Total => Items.Sum(x => x.Quantity * x.SalePrice);
    }
}
