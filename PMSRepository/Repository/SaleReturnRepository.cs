using PMSRepository.DataTables;
using PMSRepository.Helpers;
using PMSRepository.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace PMSRepository.Repository
{
    public class SaleReturnRepository
    {
        private static string _connString { get; set; }
        static SaleReturnRepository()
        {
            _connString = Connection.LiveConnectionString();
        }

        // Matches the controller's ManageSaleDetail-based cart (reuses the same rows
        // the sale detail partial already renders, instead of a separate DTO)
        public static Common SaleReturnInsertUpdate(int SaleReturnID, long SaleID, int CustomerID,
            string TotalItems, decimal SubTotal, decimal Total, List<ManageSaleDetail> SaleReturnDetailList)
        {
            Common obj;
            long CurrentReturnId = 0;

            if (SaleReturnDetailList == null || !SaleReturnDetailList.Any())
            {
                return new Common { pFlag = "0", pFlag_Desc = "No items selected for return." };
            }

            try
            {
                SaleReturnDetailDataTable dataTable = new SaleReturnDetailDataTable();
                dataTable.FillDataTable(SaleReturnDetailList);
                var dt = dataTable.DataTable;

                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_SaleReturn", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Insert);
                    cmd.Parameters.AddWithValue("@psale_return_id", SaleReturnID);
                    cmd.Parameters.AddWithValue("@psale_id", SaleID);
                    cmd.Parameters.AddWithValue("@pcustomer_id", CustomerID);
                    cmd.Parameters.AddWithValue("@ptotal_items", TotalItems);
                    cmd.Parameters.AddWithValue("@psubtotal", SubTotal);
                    cmd.Parameters.AddWithValue("@ptotal", Total);

                    SqlParameter pFlag = new SqlParameter("@pFlag", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    SqlParameter pDesc = new SqlParameter("@pFlag_Desc", SqlDbType.VarChar, 100) { Direction = ParameterDirection.Output };
                    SqlParameter pReturnNoOut = new SqlParameter("@preturn_no_out", SqlDbType.VarChar, 50) { Direction = ParameterDirection.Output };
                    SqlParameter pReturnIdOut = new SqlParameter("@preturn_id_out", SqlDbType.BigInt) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(pFlag);
                    cmd.Parameters.Add(pDesc);
                    cmd.Parameters.Add(pReturnNoOut);
                    cmd.Parameters.Add(pReturnIdOut);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    string flag = pFlag.Value.ToString();
                    obj = new Common
                    {
                        pFlag = flag,
                        pFlag_Desc = pDesc.Value.ToString(),
                        TransactionId = pReturnIdOut.Value == DBNull.Value ? 0 : Convert.ToInt64(pReturnIdOut.Value),
                        TransactionNo = pReturnNoOut.Value == DBNull.Value ? "" : pReturnNoOut.Value.ToString()
                    };
                    CurrentReturnId = obj.TransactionId;

                    // Only write detail rows + push stock back if the header insert succeeded
                    if (flag == "1")
                    {
                        using (var connection = new SqlConnection(_connString))
                        {
                            SqlCommand command = new SqlCommand("proc_sale_return_detail_insertupdate", connection);
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@dt", dt);
                            command.Parameters.AddWithValue("@psale_return_id", CurrentReturnId);
                            connection.Open();
                            command.ExecuteNonQuery();
                        }
                    }
                }
                return obj;
            }
            catch (Exception)
            {
                obj = new Common { pFlag = "0", pFlag_Desc = "An Internal Error Occurred" };
                return obj;
            }
        }

        // Loads sale items + qty already returned, kept from your earlier version
        public static List<SaleReturnDetailView> GetSaleDetailForReturn(int SaleID)
        {
            SaleReturnDetailView detail = null;
            List<SaleReturnDetailView> mylist = new List<SaleReturnDetailView>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_SaleReturn", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Select);
                    cmd.Parameters.AddWithValue("@psale_id", SaleID);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            detail = new SaleReturnDetailView
                            {
                                SaleDetailId = Convert.ToInt32(reader["SaleDetailID"]),
                                ProductId = Convert.ToInt32(reader["ProductID"]),
                                ProductName = Convert.ToString(reader["ProductName"]),
                                SoldQuantity = Convert.ToDecimal(reader["quantity"]),
                                AlreadyReturnedQuantity = Convert.ToDecimal(reader["returned_quantity"]),
                                Price = Convert.ToDecimal(reader["price"])
                            };
                            mylist.Add(detail);
                        }
                    }
                }
                return mylist;
            }
            catch (Exception)
            {
                return mylist;
            }
        }

        public static List<ManageSaleReturn> GetAllSaleReturns()
        {
            ManageSaleReturn ret = null;
            List<ManageSaleReturn> mylist = new List<ManageSaleReturn>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_AllSaleReturnDetail", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            ret = new ManageSaleReturn
                            {
                                SaleReturnId = Convert.ToInt64(reader["SaleReturnID"]),
                                SaleId = Convert.ToInt64(reader["SaleID"]),
                                ReciptNo = Convert.ToString(reader["Reciept_No"]),
                                ReturnNo = Convert.ToString(reader["Return_No"]),
                                ReturnDate = Convert.ToDateTime(reader["ReturnDate"]),
                                CustomerName = Convert.ToString(reader["CustomerName"]),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                Remarks = Convert.ToString(reader["Remarks"])
                            };
                            mylist.Add(ret);
                        }
                    }
                }
                return mylist;
            }
            catch (Exception)
            {
                return mylist;
            }
        }

        public static Common DeleteSaleReturn(long SaleReturnId)
        {
            Common obj;
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_SaleReturn", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Delete);
                    cmd.Parameters.AddWithValue("@psale_return_id", SaleReturnId);
                    SqlParameter pFlag = new SqlParameter("@pFlag", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    SqlParameter pDesc = new SqlParameter("@pFlag_Desc", SqlDbType.VarChar, 100) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(pFlag);
                    cmd.Parameters.Add(pDesc);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    obj = new Common { pFlag = pFlag.Value.ToString(), pFlag_Desc = pDesc.Value.ToString() };
                    return obj;
                }
            }
            catch (Exception)
            {
                obj = new Common { pFlag = "0", pFlag_Desc = "An Internal Error Occurred" };
                return obj;
            }
        }
    }
}