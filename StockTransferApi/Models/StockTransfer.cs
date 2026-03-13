using Microsoft.Build.Tasks.Deployment.Bootstrapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StockTransferApi.Models
{
    public class StockTransfer
    {
        public string TXN_TYPE { get; set; }

        public int ROW_NO { get; set; }

        public string Transfer_No { get; set; }

        public DateTime Transfer_Date { get; set; }

        public string From_Warehouse { get; set; }

        public string To_Warehouse { get; set; }

        public string Narration { get; set; }

        public string Created_By { get; set; }

        public List<Product> Products { get; set; }
    }
}