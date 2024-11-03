using PMSRepository.Helpers;
using PMSRepository.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace PMSRepository.Repository
{
    public class SupplierRepository
    {
        private static string _connString { get; set; }
        static SupplierRepository()
        {
            _connString = Connection.LiveConnectionString();
        }


        public static Common InsertUpdateSupplier(int PartyID, string PartyTypeID, string FirstName, string LastName, string PhoneNumber, string CompanyName, string Email, string Address,  int PartyStatusID)
        {
            Common obj = null;
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_Party", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Insert);
                    cmd.Parameters.AddWithValue("@pparty_id", PartyID);
                    cmd.Parameters.AddWithValue("@ppartytype_id", PartyTypeID);
                    cmd.Parameters.AddWithValue("@pparty_firstname", FirstName);
                    cmd.Parameters.AddWithValue("@pparty_lastname", LastName);
                    cmd.Parameters.AddWithValue("@pparty_companyname", CompanyName);
                    cmd.Parameters.AddWithValue("@pparty_phone", PhoneNumber);
                    cmd.Parameters.AddWithValue("@pparty_email", Email);
                    cmd.Parameters.AddWithValue("@pparty_address", Address);
                    cmd.Parameters.AddWithValue("@ppartystatus_id", PartyStatusID);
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

        public static List<ManageSupplier> GetParty(int StatusID)
        {
            ManageSupplier cus = null;
            List<ManageSupplier> mylist = new List<ManageSupplier>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_Party", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Select);
                    cmd.Parameters.AddWithValue("@pstatus_id", StatusID);
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            cus = new ManageSupplier();
                            cus.PartyID = Convert.ToInt32(reader["PartyID"]);
                            cus.PartyTypeID = Convert.ToInt32(reader["PartyTypeID"]);
                            cus.PartyType = Convert.ToString(reader["PartyType"]);
                            if (reader["PartyCode"] == DBNull.Value)
                                cus.PartyCode = "";
                            else
                                cus.PartyCode = Convert.ToString(reader["PartyCode"]);
                            cus.FirstName = Convert.ToString(reader["FirstName"]);
                            cus.LastName = Convert.ToString(reader["LastName"]);
                            cus.PartyFullName = Convert.ToString(reader["PartyFullName"]);
                            if (reader["Phone"] == DBNull.Value)
                                cus.Phone = "";
                            else
                                cus.Phone = Convert.ToString(reader["Phone"]);
                            if (reader["Email"] == DBNull.Value)
                                cus.Email = "";
                            else
                                cus.Email = Convert.ToString(reader["Email"]);
                            if (reader["CompanyName"] == DBNull.Value)
                                cus.CompanyName = "";
                            else
                                cus.CompanyName = Convert.ToString(reader["CompanyName"]);
                            if (reader["Address"] == DBNull.Value)
                                cus.Address = "";
                            else
                            cus.Address = Convert.ToString(reader["Address"]);
                            cus.PartyStatusID = Convert.ToInt32(reader["PartyStatusID"]);
                            cus.StatusID = Convert.ToInt32(reader["StatusID"]);
                            cus.Status = Convert.ToString(reader["Status"]);
                            mylist.Add(cus);
                        }
                    }
                }
                return mylist;
            }
            catch (Exception e)
            {
                cus = null;
                return mylist;
            }
        }
        public static List<ManageSupplier> GetSupplier()
        {
            ManageSupplier cus = null;
            List<ManageSupplier> mylist = new List<ManageSupplier>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_Party", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Select);
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            cus = new ManageSupplier();
                            cus.PartyID = Convert.ToInt32(reader["PartyID"]);
                            cus.PartyTypeID = Convert.ToInt32(reader["PartyTypeID"]);
                            cus.PartyType = Convert.ToString(reader["PartyType"]);
                            cus.PartyCode = Convert.ToString(reader["PartyCode"]);
                            cus.FirstName = Convert.ToString(reader["FirstName"]);
                            cus.LastName = Convert.ToString(reader["LastName"]);
                            cus.PartyFullName = Convert.ToString(reader["PartyFullName"]);
                            if (reader["Phone"] == DBNull.Value)
                                cus.Phone = "";
                            else
                                cus.Phone = Convert.ToString(reader["Phone"]);
                            if (reader["Email"] == DBNull.Value)
                                cus.Email = "";
                            else
                                cus.Email = Convert.ToString(reader["Email"]);
                            if (reader["CompanyName"] == DBNull.Value)
                                cus.CompanyName = "";
                            else
                                cus.CompanyName = Convert.ToString(reader["CompanyName"]);
                            if (reader["Address"] == DBNull.Value)
                                cus.Address = "";
                            else
                                cus.Address = Convert.ToString(reader["Address"]);
                            cus.PartyStatusID = Convert.ToInt32(reader["PartyStatusID"]);
                            cus.StatusID = Convert.ToInt32(reader["Status_id"]);
                            cus.Status = Convert.ToString(reader["Status"]);
                            mylist.Add(cus);
                        }
                    }
                }
                return mylist;
            }
            catch (Exception e)
            {
                cus = null;
                return mylist;
            }
        }

        public static List<ManageSupplier> GetSupplierDropdwon()
        {
            ManageSupplier Items = null;
            List<ManageSupplier> mylist = new List<ManageSupplier>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_Party", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.DropDown);
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Items = new ManageSupplier()
                            {
                                SupplierId = Convert.ToInt32(reader["PartyID"]),
                                SupplierFullName = (reader["SupplierFullName"].ToString())
                            };
                            mylist.Add(Items);
                        }
                    }

                    return mylist;

                }
            }
            catch (Exception e)
            {
                Items = null;
                return mylist;
            }
           
        }

        public static Common DeleteParty(int partyID)
        {
            Common obj = null;
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_Party", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Delete);
                    cmd.Parameters.AddWithValue("@pparty_id", partyID);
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
