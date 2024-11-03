using PMSRepository.DataTables;
using PMSRepository.Helpers;
using PMSRepository.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace PMSRepository.Repository
{
    public class PurchaseRepository
    {
        private static string _connString { get; set; }
        static PurchaseRepository()
        {
            _connString = Connection.LiveConnectionString();
        }

        public static List<Common> PurchaseInsertUpdate(int PurchaseID, string TotalItems, decimal SubTotal, decimal Total,decimal PaidAmount, decimal Change, int SupplierID, string Tax, decimal TaxAmount,string Discount,decimal DiscountAmount, int PaymentModeID, List<ManagePurchaseDetail> PurchaseDetailList)
        {
            long CurrentTransactionId = 0;
            Common obje = null;
            List<Common> mylist = new List<Common>();
            PurchaseDetailDataTable PurchaseDataTable = new PurchaseDetailDataTable();
            PurchaseDataTable.FillDataTable(PurchaseDetailList);
            var dt = PurchaseDataTable.DataTable;
            int StatusId = 0;
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_Purchase", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Insert);
                    cmd.Parameters.AddWithValue("@ppurchase_id", PurchaseID);
                    cmd.Parameters.AddWithValue("@ptotalitems", TotalItems);
                    cmd.Parameters.AddWithValue("@psubtotal", SubTotal);
                    cmd.Parameters.AddWithValue("@ptotal", Total);
                    cmd.Parameters.AddWithValue("@ppaid_amount", PaidAmount);
                    cmd.Parameters.AddWithValue("@pbalance", Change);
                    cmd.Parameters.AddWithValue("@psupplier_id", SupplierID);
                    cmd.Parameters.AddWithValue("@ptax", Tax);
                    cmd.Parameters.AddWithValue("@ptaxamount", TaxAmount);
                    cmd.Parameters.AddWithValue("@pdiscount", Discount);
                    cmd.Parameters.AddWithValue("@pdiscountamount", DiscountAmount);
                    cmd.Parameters.AddWithValue("@pPayment_mode_id", PaymentModeID);
                    cmd.Parameters.AddWithValue("@status_id", StatusId);
                    SqlParameter pkid = new SqlParameter("@pFlag", SqlDbType.Int, 100) { Direction = ParameterDirection.Output };
                    SqlParameter pDesc = new SqlParameter("@pFlag_Desc", SqlDbType.VarChar, 100) { Direction = ParameterDirection.Output };
                    SqlParameter pReceiptNoOut = new SqlParameter("@preceipt_no_out", SqlDbType.VarChar, 50) { Direction = ParameterDirection.Output };
                    SqlParameter pSaleIdOut = new SqlParameter("@ppurchase_id_out", SqlDbType.BigInt, 100) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(pkid);
                    cmd.Parameters.Add(pDesc);
                    cmd.Parameters.Add(pReceiptNoOut);
                    cmd.Parameters.Add(pSaleIdOut);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    string id = pkid.Value.ToString();
                    string Desc = pDesc.Value.ToString();
                    string RecieptNo = pReceiptNoOut.Value.ToString();
                    long SaleIdOut = Convert.ToInt64(pSaleIdOut.Value);
                    obje = new Common();
                    obje.pFlag = id;
                    obje.pFlag_Desc = Desc;
                    obje.TransactionId = SaleIdOut;
                    obje.TransactionNo = RecieptNo;
                    mylist.Add(obje);
                    CurrentTransactionId = SaleIdOut;
                    if (id == "1")
                    {
                        using (var connection = new SqlConnection(_connString))
                        {
                            SqlCommand command = new SqlCommand("proc_purchase_detail_insertupdate", connection);
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@dt", dt);
                            command.Parameters.AddWithValue("@ppurchase_id", CurrentTransactionId);
                            connection.Open();
                            command.ExecuteNonQuery();
                        }
                    }
                }
                return mylist;
            }
            catch (Exception e)
            {
                obje = new Common();
                obje.pFlag = "0";
                obje.pFlag_Desc = "An Internal Error Occurred";
                mylist.Add(obje);
                return mylist;
            }
        }


        public static Common PurchasePaymentUpdate(int PurchaseID, decimal PaidAmount, decimal Change, int PaymentModeID)
        {
            Common obj = null;
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_Purchase", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.PaymentUpdate);
                    cmd.Parameters.AddWithValue("@pPurchase_id", PurchaseID);
                    cmd.Parameters.AddWithValue("@ppaid_amount", PaidAmount);
                    cmd.Parameters.AddWithValue("@pbalance", Change);
                    cmd.Parameters.AddWithValue("@pPayment_mode_id", PaymentModeID);
                    SqlParameter pkid = new SqlParameter("@pFlag", SqlDbType.Int, 100) { Direction = ParameterDirection.Output };
                    SqlParameter pDesc = new SqlParameter("@pFlag_Desc", SqlDbType.VarChar, 100) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(pkid);
                    cmd.Parameters.Add(pDesc);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    string id = pkid.Value.ToString();
                    string Desc = pDesc.Value.ToString();
                    obj = new Common();
                    obj.pFlag = id;
                    obj.pFlag_Desc = Desc;
                    return obj;
                }
            }
            catch (Exception e)
            {
                obj = new Common();
                obj.pFlag = "0";
                obj.pFlag_Desc = "An Internal Error Occurred";
                return obj;
            }
        }
        public static List<ManagePurchase> GetPurchase()
        {
            ManagePurchase purchase = null;
            List<ManagePurchase> mylist = new List<ManagePurchase>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_Purchase", conn);
                    cmd.Parameters.AddWithValue("@Type", ActionType.Select);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            purchase = new ManagePurchase();
                            purchase.PurchaseID = Convert.ToInt32(reader["PurchaseID"]);
                            purchase.Reciept_No = Convert.ToString(reader["Reciept_No"]);
                            purchase.PurchaseDate = Convert.ToDateTime(reader["PurchaseDate"]);
                            purchase.TotalItems = Convert.ToString(reader["TotalItems"]);
                            purchase.SubTotal = Convert.ToString(reader["SubTotal"]);
                            purchase.TotalAmount = Convert.ToString(reader["TotalAmount"]);
                            purchase.Tax = Convert.ToString(reader["Tax"]);
                            purchase.TaxAmount = Convert.ToString(reader["TaxAmount"]);
                            purchase.Discount = Convert.ToString(reader["Discount"]);
                            purchase.DiscountAmount = Convert.ToString(reader["DiscountAmount"]);
                            purchase.PaidAmount = Convert.ToString(reader["PaidAmount"]);
                            purchase.Balance = Convert.ToString(reader["Balance"]);
                            purchase.SupplierID = Convert.ToInt32(reader["SupplierID"]);
                            purchase.SupplierName = Convert.ToString(reader["SupplierName"]);
                            purchase.PaymentMode = Convert.ToString(reader["PaymentMode"]);
                            purchase.PaymentModeID = Convert.ToInt32(reader["PaymentModeID"]);
                            purchase.StatusID = Convert.ToInt32(reader["Status_id"]);
                            purchase.Status = Convert.ToString(reader["Status"]);
                            mylist.Add(purchase);
                        }
                    }
                }
                return mylist;
            }
            catch (Exception e)
            {
                purchase = null;
                return mylist;
            }
        }
        
        public static List<ManagePurchaseDetail> GetPurchaseDetails(int PurchaseID)
        {
            ManagePurchaseDetail purchasedetail = null;
            List<ManagePurchaseDetail> mylist = new List<ManagePurchaseDetail>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_PurchaseDetail", conn);
                    cmd.Parameters.AddWithValue("@Type", ActionType.Select);
                    cmd.Parameters.AddWithValue("@ppurchase_id", PurchaseID);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            purchasedetail = new ManagePurchaseDetail();
                            purchasedetail.PurchaseDetailID = Convert.ToInt32(reader["PurchaseDetailID"]);
                            purchasedetail.PurchaseID = Convert.ToInt32(reader["PurchaseID"]);
                            purchasedetail.ProductID = Convert.ToInt32(reader["ProductID"]);
                            purchasedetail.ProductName = Convert.ToString(reader["ProductName"]);
                            purchasedetail.Quantity = Convert.ToString(reader["Quantity"]);
                            purchasedetail.Bonus = Convert.ToInt32(reader["Bonus"]);
                            purchasedetail.SalePrice = Convert.ToInt32(reader["SalePrice"]);
                            purchasedetail.PurchasePrice = Convert.ToInt32(reader["PurchasePrice"]);
                            purchasedetail.NetTotal = Convert.ToInt32(reader["NetTotal"]);
                            mylist.Add(purchasedetail);
                        }
                    }
                }
                return mylist;
            }
            catch (Exception e)
            {
                purchasedetail = null;
                return mylist;
            }
        }
        public static List<ManagePurchaseDetail> GetStockInfromationDetail()
        {
            ManagePurchaseDetail purchasedetail = null;
            List<ManagePurchaseDetail> mylist = new List<ManagePurchaseDetail>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_PurchaseDetail", conn);
                    cmd.Parameters.AddWithValue("@Type",4);
                    //cmd.Parameters.AddWithValue("@ppurchase_id", PurchaseID);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            purchasedetail = new ManagePurchaseDetail();
                            purchasedetail.PurchaseDetailID = Convert.ToInt32(reader["PurchaseDetailID"]);
                            purchasedetail.PurchaseID = Convert.ToInt32(reader["PurchaseID"]);
                            purchasedetail.ProductID = Convert.ToInt32(reader["ProductID"]);
                            purchasedetail.ProductName = Convert.ToString(reader["ProductName"]);
                            purchasedetail.Quantity = Convert.ToString(reader["Quantity"]);
                            purchasedetail.Bonus = Convert.ToInt32(reader["Bonus"]);
                            purchasedetail.SalePrice = Convert.ToInt32(reader["SalePrice"]);
                            purchasedetail.PurchasePrice = Convert.ToInt32(reader["PurchasePrice"]);
                            purchasedetail.NetTotal = Convert.ToInt32(reader["NetTotal"]);
                            mylist.Add(purchasedetail);
                        }
                    }
                }
                return mylist;
            }
            catch (Exception e)
            {
                purchasedetail = null;
                return mylist;
            }
        }
        public static List<ManagePurchaseDetail> GetStockDetail()
        {
            ManagePurchaseDetail purchasedetail = null;
            List<ManagePurchaseDetail> mylist = new List<ManagePurchaseDetail>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_GetStockDetail", conn);
                    cmd.Parameters.AddWithValue("@Type",ActionType.Select);
                    //cmd.Parameters.AddWithValue("@ppurchase_id", PurchaseID);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            purchasedetail = new ManagePurchaseDetail();
                           
                            purchasedetail.ProductID = Convert.ToInt32(reader["ProductID"]);
                            purchasedetail.ProductName = Convert.ToString(reader["ProductName"]);
                            //purchasedetail.Quantity = Convert.ToString(reader["Quantity"]);
                            purchasedetail.CompanyName = Convert.ToString(reader["CompanyName"]);
                            purchasedetail.TotalQuantity = Convert.ToInt32(reader["TotalQuantity"]);
                            purchasedetail.SaleQuantity = Convert.ToInt32(reader["SaleQuantity"]);
                            purchasedetail.RemainingStock = Convert.ToInt32(reader["RemainingStock"]);
                            mylist.Add(purchasedetail);
                        }
                    }
                }
                return mylist;
            }
            catch (Exception e)
            {
                purchasedetail = null;
                return mylist;
            }
        }

        public static Common DeletePurchaseDetailRow(int PurchaseDetailID)
        {
            Common obj = null;
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_PurchaseDetail", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Delete);
                    cmd.Parameters.AddWithValue("@ppurchasedetailid", PurchaseDetailID);
                    SqlParameter pkid = new SqlParameter("@pFlag", SqlDbType.Int, 100) { Direction = ParameterDirection.Output };
                    SqlParameter pDesc = new SqlParameter("@pFlag_Desc", SqlDbType.VarChar, 100) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(pkid);
                    cmd.Parameters.Add(pDesc);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    string id = pkid.Value.ToString();
                    string Desc = pDesc.Value.ToString();
                    obj = new Common();
                    obj.pFlag = id;
                    obj.pFlag_Desc = Desc;
                    return obj;
                }
            }
            catch (Exception e)
            {
                obj = new Common();
                obj.pFlag = "0";
                obj.pFlag_Desc = "An Internal Error Occurred";
                return obj;
            }
        }
    }
}
