using System;
using System.Collections.Generic;

namespace SV22T1020008.Admin.Models
{
    public class DashboardOrderViewModel
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string StatusText { get; set; } = string.Empty;
    }

    public class DashboardViewModel
    {
        public int SupplierCount { get; set; }
        public int CustomerCount { get; set; }
        public int ShipperCount { get; set; }
        public int ProductCount { get; set; }

        public int InStockEnoughPercent { get; set; }
        public int InStockLowPercent { get; set; }
        public int InStockOutPercent { get; set; }

        public List<DashboardOrderViewModel> RecentOrders { get; set; } = new List<DashboardOrderViewModel>();
    }
}


