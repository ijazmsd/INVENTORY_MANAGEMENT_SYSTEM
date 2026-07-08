using PMSRepository.DataTables;
using PMSRepository.Helpers;
using PMSRepository.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace PMSRepository.Repository
{
    public class SaleReturnRepository
    {
        private static string _connString { get; set; }
        static SaleReturnRepository()
        {
            _connString = Connection.LiveConnectionString();
        }

        public static List<Common> SaleReturnInsertUpdate(int SaleReturnID, long SaleID, int CustomerID, string TotalItems, decimal SubTotal, decimal Total, List<ManageSaleDetail> SaleReturnDetailList)
        {
            long CurrentTransactionId = 0;
            Common obje = null;
            List<Common> mylist = new List<Common>();

            // Reuse SaleDetailDataTable used by POSRepository
            SaleDetailDataTable SaleDataTable = new SaleDetailDataTable();
            SaleDataTable.FillDataTable(SaleReturnDetailList);
            var dt = SaleDataTable.DataTable;
            int StatusId = 0;
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_SaleReturn", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Insert);
                    cmd.Parameters.AddWithValue("@psalereturn_id", SaleReturnID);
                    cmd.Parameters.AddWithValue("@psale_id", SaleID);
                    cmd.Parameters.AddWithValue("@pparty_id", CustomerID);
                    cmd.Parameters.AddWithValue("@ptotalitems", TotalItems);
                    cmd.Parameters.AddWithValue("@psubtotal", SubTotal);
                    cmd.Parameters.AddWithValue("@ptotal", Total);
                    cmd.Parameters.AddWithValue("@status_id", StatusId);

                    SqlParameter pkid = new SqlParameter("@pFlag", SqlDbType.Int, 100) { Direction = ParameterDirection.Output };
                    SqlParameter pDesc = new SqlParameter("@pFlag_Desc", SqlDbType.VarChar, 100) { Direction = ParameterDirection.Output };
                    SqlParameter pReturnNoOut = new SqlParameter("@preturn_no_out", SqlDbType.VarChar, 50) { Direction = ParameterDirection.Output };
                    SqlParameter pReturnIdOut = new SqlParameter("@psalereturn_id_out", SqlDbType.BigInt, 100) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(pkid);
                    cmd.Parameters.Add(pDesc);
                    cmd.Parameters.Add(pReturnNoOut);
                    cmd.Parameters.Add(pReturnIdOut);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    string id = pkid.Value.ToString();
                    string Desc = pDesc.Value.ToString();
                    string ReturnNo = pReturnNoOut.Value.ToString();
                    long SaleReturnIdOut = Convert.ToInt64(pReturnIdOut.Value);

                    obje = new Common();
                    obje.pFlag = id;
                    obje.pFlag_Desc = Desc;
                    obje.TransactionId = SaleReturnIdOut;
                    obje.TransactionNo = ReturnNo;
                    mylist.Add(obje);
                    CurrentTransactionId = SaleReturnIdOut;

                    if (id == "1")
                    {
                        using (var connection = new SqlConnection(_connString))
                        {
                            SqlCommand command = new SqlCommand("proc_sale_return_detail_insertupdate", connection);
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@dt", dt);
                            command.Parameters.AddWithValue("@psalereturn_id", CurrentTransactionId);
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
    }
}