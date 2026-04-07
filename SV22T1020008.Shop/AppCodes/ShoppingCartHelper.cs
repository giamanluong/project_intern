using SV22T1020008.Models.Sales;

namespace SV22T1020008.Shop.AppCodes
{
    public static class ShoppingCartHelper
    {
        private const string CART = "SHOPPING_CART";

        public static List<OrderDetailViewInfo> GetCart()
        {
            var cart = ApplicationContext.GetSessionData<List<OrderDetailViewInfo>>(CART);
            if (cart == null)
            {
                cart = new List<OrderDetailViewInfo>();
                ApplicationContext.SetSessionData(CART, cart);
            }
            return cart;
        }

        public static int CountItems() => GetCart().Sum(x => x.Quantity);

        public static void AddItem(OrderDetailViewInfo item)
        {
            var cart = GetCart();
            var existing = cart.FirstOrDefault(x => x.ProductID == item.ProductID);
            if (existing == null)
                cart.Add(item);
            else
                existing.Quantity += item.Quantity;

            ApplicationContext.SetSessionData(CART, cart);
        }

        public static void UpdateItem(int productID, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductID == productID);
            if (item == null) return;

            if (quantity <= 0)
                cart.Remove(item);
            else
                item.Quantity = quantity;

            ApplicationContext.SetSessionData(CART, cart);
        }

        public static void RemoveItem(int productID)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductID == productID);
            if (item != null)
            {
                cart.Remove(item);
                ApplicationContext.SetSessionData(CART, cart);
            }
        }

        public static void Clear()
        {
            ApplicationContext.SetSessionData(CART, new List<OrderDetailViewInfo>());
        }
    }
}
