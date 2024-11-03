using PMSRepository.DataTables;
using PMSRepository.Helpers;
using PMSRepository.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace PMSRepository.Repository
{
    public class POSRepository
    {
        private static string _connString { get; set; }
        static POSRepository()
        {
            _connString = Connection.LiveConnectionString();
        }
        public static List<Common> SaleInsertUpdate(int SaleID, string TotalItems, decimal SubTotal, decimal Total,string Discount, decimal DiscountAmount,  decimal PaidAmount, decimal Change, int partyID, string Tax, decimal TaxAmount, int OrderStatusID, int SaleStatusID, int PaymentModeID, string WalkinCustomer,int SaleTypeID, List<ManageSaleDetail> SaleDetailList)
        {
            long CurrentTransactionId = 0;
            Common obje = null;
            List<Common> mylist = new List<Common>();
            SaleDetailDataTable SaleDataTable = new SaleDetailDataTable();
            SaleDataTable.FillDataTable(SaleDetailList);
            var dt = SaleDataTable.DataTable;
            int StatusId = 0;
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_Sale", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Insert);
                    cmd.Parameters.AddWithValue("@psale_id", SaleID);
                    cmd.Parameters.AddWithValue("@ptotalitems", TotalItems);
                    cmd.Parameters.AddWithValue("@psubtotal", SubTotal);
                    cmd.Parameters.AddWithValue("@ptotal", Total);
                    cmd.Parameters.AddWithValue("@pdiscount", Discount);
                    cmd.Parameters.AddWithValue("@pdiscount_amount", DiscountAmount);
                    cmd.Parameters.AddWithValue("@ppaid_amount", PaidAmount);
                    cmd.Parameters.AddWithValue("@pbalance", Change);
                    cmd.Parameters.AddWithValue("@ppartyID", partyID);
                    cmd.Parameters.AddWithValue("@ptax", Tax);
                    cmd.Parameters.AddWithValue("@ptaxamount", TaxAmount);
                    cmd.Parameters.AddWithValue("@porder_status_id", OrderStatusID);
                    cmd.Parameters.AddWithValue("@psale_status_id", SaleStatusID);
                    cmd.Parameters.AddWithValue("@pPayment_mode_id", PaymentModeID); 
                    cmd.Parameters.AddWithValue("@status_id", StatusId);
                    cmd.Parameters.AddWithValue("@pWalkinCustomer", WalkinCustomer);
                    cmd.Parameters.AddWithValue("@pSaleTypeID", SaleTypeID);
                    SqlParameter pkid = new SqlParameter("@pFlag", SqlDbType.Int, 100) { Direction = ParameterDirection.Output };
                    SqlParameter pDesc = new SqlParameter("@pFlag_Desc", SqlDbType.VarChar, 100) { Direction = ParameterDirection.Output };
                    SqlParameter pReceiptNoOut = new SqlParameter("@preceipt_no_out", SqlDbType.VarChar, 50) { Direction = ParameterDirection.Output };
                    SqlParameter pSaleIdOut = new SqlParameter("@psale_id_out", SqlDbType.BigInt, 100) { Direction = ParameterDirection.Output };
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
                            SqlCommand command = new SqlCommand("proc_sale_detail_insertupdate", connection);
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@dt", dt);
                            command.Parameters.AddWithValue("@psale_id", CurrentTransactionId);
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

        public static Common SalePaymentUpdate(int SaleID, decimal PaidAmount, decimal Change,  int SaleStatusID, int PaymentModeID)
        {
            Common obj = null;
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_Sale", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.PaymentUpdate);
                    cmd.Parameters.AddWithValue("@psale_id", SaleID);
                    cmd.Parameters.AddWithValue("@ppaid_amount", PaidAmount);
                    cmd.Parameters.AddWithValue("@pbalance", Change);
                    cmd.Parameters.AddWithValue("@psale_status_id", SaleStatusID);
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
      
        public static List<ManageSaleDetail> GetSalesDetails(int SaleID)
        {
            ManageSaleDetail saledetail = null;
            List<ManageSaleDetail> mylist = new List<ManageSaleDetail>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_SaleDetail", conn);
                    cmd.Parameters.AddWithValue("@Type", ActionType.Select);
                    cmd.Parameters.AddWithValue("@psale_id", SaleID);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            saledetail = new ManageSaleDetail();
                            saledetail.SaleDetailId = Convert.ToInt32(reader["SaleDetailID"]);
                            saledetail.SaleId = Convert.ToInt32(reader["SaleID"]);
                            saledetail.ProductID = Convert.ToInt32(reader["ProductID"]);
                            saledetail.SaleItem = Convert.ToString(reader["ProductName"]);
                            saledetail.Quantity = Convert.ToString(reader["quantity"]);
                            saledetail.Price = Convert.ToInt32(reader["price"]);
                            saledetail.NetTotal = Convert.ToInt32(reader["net_total"]);
                            mylist.Add(saledetail);
                        }
                    }
                }
                return mylist;
            }
            catch (Exception e)
            {
                saledetail = null;
                return mylist;
            }
        }

        public static Common DeleteSaleDetailRow(int SaleDetailID)
        {
            Common obj = null;
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_SaleDetail", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Delete);
                    cmd.Parameters.AddWithValue("@psaledetailid", SaleDetailID);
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
        public static List<ManageSale> GetTodaySales()
        {
            ManageSale sale = null;
            List<ManageSale> mylist = new List<ManageSale>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_TodaySaleDetail", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            sale = new ManageSale();
                            sale.SaleID = Convert.ToInt32(reader["SaleID"]);
                            sale.SaleTypeID = Convert.ToInt32(reader["SaleTypeID"]);
                            sale.SaleType = Convert.ToString(reader["Sale Type"]);
                            sale.ReciptNo = Convert.ToString(reader["Reciept_No"]);
                            sale.SaleDate = Convert.ToDateTime(reader["SaleDate"]);
                            sale.SubTotal = Convert.ToDecimal(reader["SubTotal"]);
                            sale.TotalAmount = Convert.ToDecimal(reader["TotalAmount"]);
                            sale.TotalItems = Convert.ToString(reader["TotalItems"]);
                            sale.Tax = Convert.ToString(reader["Tax"]);
                            sale.TaxAmount = Convert.ToDecimal(reader["TaxAmount"]);
                            sale.DiscountAmount = Convert.ToDecimal(reader["DiscountAmount"]);
                            
                            sale.PaidAmount = Convert.ToDecimal(reader["PaidAmount"]);
                            sale.Balance = Convert.ToDecimal(reader["Balance"]);
                            sale.WalkinCustomer = Convert.ToString(reader["WalkinCustomer"]);
                            sale.partyID = Convert.ToInt32(reader["partyID"]);
                            sale.CustomerName = Convert.ToString(reader["CustomerName"]);
                            sale.CustomerEmail = Convert.ToString(reader["CustomerEmail"]);
                          
                            sale.CustomerAddress = Convert.ToString(reader["CustomerAddress"]);
                           
                          
                           
                            sale.OrderStatusID = Convert.ToInt32(reader["OrderStatusID"]);
                            sale.OrderStatus = Convert.ToString(reader["Order Status"]);
                            sale.SaleStatusID = Convert.ToInt32(reader["SaleStatusID"]);
                            sale.SaleStatus = Convert.ToString(reader["Sale Status"]);
                            sale.PaymentModeID = Convert.ToInt32(reader["PaymentModeID"]);
                            sale.PaymentMode = Convert.ToString(reader["Payment Mode"]);
                            mylist.Add(sale);
                        }
                    }

                }
                return mylist;
            }
            catch (Exception e)
            {
                sale = null;
                return mylist;
            }
        }
        public static List<ManageSale> GeALLSalesDetail()
        {
            ManageSale sale = null;
            List<ManageSale> mylist = new List<ManageSale>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_AllSaleDetail", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            sale = new ManageSale();
                            sale.SaleID = Convert.ToInt32(reader["SaleID"]);
                            sale.SaleTypeID = Convert.ToInt32(reader["SaleTypeID"]);
                            sale.SaleType = Convert.ToString(reader["Sale Type"]);
                            sale.ReciptNo = Convert.ToString(reader["Reciept_No"]);
                            sale.SaleDate = Convert.ToDateTime(reader["SaleDate"]);
                            sale.SubTotal = Convert.ToDecimal(reader["SubTotal"]);
                            sale.TotalAmount = Convert.ToDecimal(reader["TotalAmount"]);
                            sale.TotalItems = Convert.ToString(reader["TotalItems"]);
                            sale.Tax = Convert.ToString(reader["Tax"]);
                            sale.TaxAmount = Convert.ToDecimal(reader["TaxAmount"]);
                            sale.DiscountAmount = Convert.ToDecimal(reader["DiscountAmount"]);
                           
                            sale.PaidAmount = Convert.ToDecimal(reader["PaidAmount"]);
                            sale.Balance = Convert.ToDecimal(reader["Balance"]);
                            sale.WalkinCustomer = Convert.ToString(reader["WalkinCustomer"]);
                            sale.partyID = Convert.ToInt32(reader["partyID"]);
                            sale.CustomerName = Convert.ToString(reader["CustomerName"]);
                            sale.CustomerEmail = Convert.ToString(reader["CustomerEmail"]);
                            sale.Balance = Convert.ToDecimal(reader["Balance"]);
                            sale.CustomerAddress = Convert.ToString(reader["CustomerAddress"]);
                            
                            sale.OrderStatusID = Convert.ToInt32(reader["OrderStatusID"]);
                            sale.OrderStatus = Convert.ToString(reader["Order Status"]);
                            sale.SaleStatusID = Convert.ToInt32(reader["SaleStatusID"]);
                            sale.SaleStatus = Convert.ToString(reader["Sale Status"]);
                            sale.PaymentModeID = Convert.ToInt32(reader["PaymentModeID"]);
                            sale.PaymentMode = Convert.ToString(reader["Payment Mode"]);
                            mylist.Add(sale);
                        }
                    }

                }
                return mylist;
            }
            catch (Exception e)
            {
                sale = null;
                return mylist;
            }
        }

    }
}
