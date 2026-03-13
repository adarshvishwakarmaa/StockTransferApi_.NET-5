using Amazon.DynamoDBv2;
using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Data.Common;
using System.Data.SqlClient;
using System.Security.AccessControl;
using System.Transactions;
using System.Web.Http;
using System.Web.Util;

namespace StockTransferApi.Controllers
{
    [RoutePrefix("api/StockTransfer")]
    public class StockTransferController : ApiController
    {
        string connstring = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        [HttpPost]
        [Route("SaveTransfer")]
        public IHttpActionResult SaveTransfer(JObject mOrder)
        {
            using (SqlConnection cn = new SqlConnection(connstring))
            {
                cn.Open();
                SqlTransaction transaction = cn.BeginTransaction();

                try
                {
                    int n = 1;
                    string previousTransferNo = string.Empty;
                    JArray transferArray = (JArray)mOrder["StockTransfer_data"];
                    foreach (var transferObj in transferArray)
                    {
                        JObject transferData = JObject.FromObject(transferObj);
                        string mTxnType = transferData["TXN_TYPE"]?.ToString() ?? "";
                        int mRowNo = Convert.ToInt32(transferData["ROW_NO"] ?? 0);
                        if (!DateTime.TryParse(transferData["Transfer_Date"]?.ToString(), out DateTime mDocDate))
                            throw new ArgumentException("Invalid Transfer Date");
                        string mTransferNo = transferData["Transfer_No"]?.ToString() ?? "";
                        string mFromWarehouse = transferData["From_Warehouse"]?.ToString() ?? "";
                        string mToWarehouse = transferData["To_Warehouse"]?.ToString() ?? "";
                        string mNarration = transferData["Narration"]?.ToString() ?? "";
                        string mCreatedBy = transferData["Created_By"]?.ToString() ?? "";

                        DateTime createdAt = DateTime.Now;

                        string mPrefix = GetPrefix(mDocDate);
                        string mlastStockSrl = "";
                       // string mlastLedgerSrl = "";

                        if (mTransferNo != previousTransferNo)
                        {
                          //  mlastLedgerSrl = GetNextAlphanumericSrl(cn, transaction, "StockLedger", "Srl", mPrefix);
                            mlastStockSrl = GetNextAlphanumericSrl(cn, transaction, "StockLedger", "Srl", mPrefix);

                            previousTransferNo = mTransferNo;
                        }

                        decimal cgst = 0;
                        decimal sgst = 0;
                        decimal igst = 0;
                        decimal cess = 0;

                        decimal cgstPerc = 0;
                        decimal sgstPerc = 0;
                        decimal igstPerc = 0;
                        decimal cessPerc = 0;

                        decimal totalCgst = 0;
                        decimal totalSGst = 0;
                        decimal totalIGst = 0;
                        decimal totalCess = 0;

                        JArray productList = (JArray)transferData["Products"];

                        int m = 1;

                        foreach(JObject productJob in productList)
                        {
                            cgst = 0;
                            sgst = 0;
                            igst = 0;
                            cess = 0;

                            cgstPerc = 0;
                            sgstPerc = 0;
                            igstPerc = 0;
                            cessPerc = 0;


                            string mItemCode = productJob["Product_Code"]?.ToString() ?? "";
                            decimal mQty = Convert.ToDecimal(productJob["Qty"] ?? 0);
                            decimal mRate = Convert.ToDecimal(productJob["Rate"] ?? 0);
                            string mUnit = productJob["Unit"]?.ToString() ?? "";
                            decimal mAmount = Convert.ToDecimal(productJob["Amount"] ?? 0);

                            JArray taxList = (JArray)productJob["Taxes"];

                            foreach(JObject tax in taxList)
                            {
                                string taxType = tax["Tax_Type"]?.ToString() ?? "";
                                decimal taxPerc = Convert.ToDecimal(tax["Tax_Perc"] ?? 0);
                                decimal taxAmt = Convert.ToDecimal(tax["Tax_Amount"]?? 0);

                                if(taxType == "CGST")
                                {
                                    cgst = taxAmt;
                                    cgstPerc = taxPerc;
                                }
                                else if(taxType == "SGST")
                                {
                                    sgst = taxAmt;
                                    sgstPerc = taxPerc;
                                }
                                else if(taxType == "IGST")
                                {
                                    igst = taxAmt;
                                    igstPerc = taxPerc;
                                }
                                else if(taxType == "CESS")
                                {
                                    cess = taxAmt;
                                    cessPerc = taxPerc;
                                }

                            }
                            totalCgst += cgst;
                            totalSGst += sgst;
                            totalIGst += igst;
                            totalCess += cess;

                            SqlCommand cmdStockOut = new SqlCommand(@"
                            INSERT INTO StockLedger
                            (Srl,ItemCode,Warehouse,Qty,Rate,Amount,TranType,CreatedBy,CreatedAt)
                            VALUES
                            (@Srl,@ItemCode,@Warehouse,@Qty,@Rate,@Amount,'TRANSFER_OUT',@CreatedBy,@CreatedAt)
                            ", cn, transaction);

                            cmdStockOut.Parameters.AddWithValue("@Srl", mlastStockSrl);
                            cmdStockOut.Parameters.AddWithValue("@ItemCode", mItemCode);
                            cmdStockOut.Parameters.AddWithValue("@Warehouse", mFromWarehouse);
                            cmdStockOut.Parameters.AddWithValue("@Qty", mQty);
                            cmdStockOut.Parameters.AddWithValue("@Rate", mRate);
                            cmdStockOut.Parameters.AddWithValue("@Amount", mAmount);
                          //  cmdStockOut.Parameters.AddWithValue("@TranType", mlastStockSrl);
                            cmdStockOut.Parameters.AddWithValue("@CreatedBy", mCreatedBy);
                            cmdStockOut.Parameters.AddWithValue("@CreatedAt", createdAt);

                            cmdStockOut.ExecuteNonQuery();


                            SqlCommand cmdStockIn = new SqlCommand(@"
                            INSERT INTO StockLedger
                            (Srl,ItemCode,Warehouse,Qty,Rate,Amount,TranType,CreatedBy,CreatedAt)
                            VALUES
                            (@Srl,@ItemCode,@Warehouse,@Qty,@Rate,@Amount,'TRANSFER_IN',@CreatedBy,@CreatedAt)
                            ", cn, transaction);

                            cmdStockIn.Parameters.AddWithValue("@Srl", mlastStockSrl);
                            cmdStockIn.Parameters.AddWithValue("@ItemCode", mItemCode);
                            cmdStockIn.Parameters.AddWithValue("@Warehouse", mToWarehouse);
                            cmdStockIn.Parameters.AddWithValue("@Qty", mQty);
                            cmdStockIn.Parameters.AddWithValue("@Rate", mRate);
                            cmdStockIn.Parameters.AddWithValue("@Amount", mAmount);
                            cmdStockIn.Parameters.AddWithValue("@CreatedBy", mCreatedBy);
                            cmdStockIn.Parameters.AddWithValue("@CreatedAt", createdAt);

                            cmdStockIn.ExecuteNonQuery();

                            m++;

                        }
                        n++;

                    }
                    transaction.Commit();
                    return Ok("Stock Transfer Saved SuccessFully");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return BadRequest(ex.Message);
                }
            }
        }

        private string GetPrefix(DateTime date)
        {
            return "ST" + date.ToString("yyyyMM");
        }

        private string GetNextAlphanumericSrl(SqlConnection cn, SqlTransaction transaction, string table, string column, string prefix)
        {
            {
                SqlCommand cmd = new SqlCommand(
                    $@" SELECT ISNULL(MAX({column}),'{prefix}000')

                    FROM { table }
                     WHERE { column }
                     LIKE '{prefix}%'
                    ",cn,transaction);
                string lastSrl = cmd.ExecuteScalar().ToString();
                    int number = int.Parse(lastSrl.Substring(prefix.Length)) + 1;
                    return prefix + number.ToString("0000");
            }



        }
    }
}