using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StockTransferApi.Models
{
    public class Tax
    {
        public string Tax_Type { get; set; }

        public decimal Tax_Perc { get; set; }

        public decimal Tax_Amount { get; set; }
    }
}