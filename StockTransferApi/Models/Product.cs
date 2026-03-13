using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StockTransferApi.Models
{
    public class Product
    {
        public string Product_Code { get; set; }

        public decimal Qty { get; set; }

        public decimal Rate { get; set; }

        public string Unit { get; set; }

        public decimal Amount { get; set; }

        public List<Tax> Taxes { get; set; }
    }
}