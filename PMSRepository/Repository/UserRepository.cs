using PMSRepository.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMSRepository.Repository
{
   public class UserRepository
    {
        private static string _connString { get; set; }

        static UserRepository()
        {
            _connString = Connection.LiveConnectionString();
        }
        public static List<Common> AddUsers(int UserID, int RoleID, int shiftid, int StatusId, string UserName, string Password, string Description)
        {
            Common obj = null;
            List<Common> mylist = new List<Common>();

            try
            {


                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("WebApp_admin_user_insertupdate", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@pUserID", UserID);
                    cmd.Parameters.AddWithValue("@pRoleID", RoleID);
                    cmd.Parameters.AddWithValue("@pStatusId", StatusId);
                    cmd.Parameters.AddWithValue("@pshift_id", shiftid);

                    cmd.Parameters.AddWithValue("@pUserName", UserName);
                    cmd.Parameters.AddWithValue("@pPassword", Password);
                    cmd.Parameters.AddWithValue("@pDescription", Description);
                    //cmd.Parameters.AddWithValue("@pSessionId", '1');


                    SqlParameter pFlag = new SqlParameter("@pFlag", SqlDbType.Int, 100) { Direction = ParameterDirection.Output };
                    SqlParameter pFlag_Desc = new SqlParameter("@pFlag_Desc", SqlDbType.VarChar, 100) { Direction = ParameterDirection.Output };

                    cmd.Parameters.Add(pFlag);
                    cmd.Parameters.Add(pFlag_Desc);
                    conn.Open();
                    cmd.ExecuteNonQuery();


                    string id = pFlag.Value.ToString();

                    string Desc = pFlag_Desc.Value.ToString();


                    obj = new Common();



                    obj.pFlag = id;
                    obj.pFlag_Desc = Desc;


                    mylist.Add(obj);


                }

                return mylist;
            }
            catch (Exception e)
            {
                mylist = null;
                return mylist;
            }
        }
        public static List<ManageUsers> GetUsers(int RoleID)
        {

            ManageUsers users = null;
            List<ManageUsers> mylist = new List<ManageUsers>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("WebApp_admin_user_Select", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@pstatus_id", RoleID);
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();


                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            users = new ManageUsers();

                            users.UserID = Convert.ToInt32(reader["user_id"]);
                            users.UserName = (reader["User Name"]) as string;
                            users.RoleID = Convert.ToInt32(reader["role_id"]);
                            users.RoleName = (reader["Role Name"]) as string;
                            users.shiftid = Convert.ToInt32(reader["shift_id"]);
                            users.shiftname = (reader["Shift Name"]) as string;
                            users.StatusID = Convert.ToInt32(reader["status_id"]);
                            users.StatusName = (reader["Status Name"]) as string;
                            users.Password = (reader["Password"]) as string;
                            users.UserCode = (reader["User Code"]) as string;
                            users.Remarks = (reader["Remarks"]) as string;
                            mylist.Add(users);


                        }

                    }

                }

                return mylist;
            }
            catch (Exception e)
            {
                users = null;
                return mylist;
            }

        }


        public static List<ManageUsers> UserPrieviliegs(string username, string userpassword)
        {
            ManageUsers gg = null;
            List<ManageUsers> mylist = new List<ManageUsers>();

            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("proc_admin_user_Privligies", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserName", username);
                    cmd.Parameters.AddWithValue("@UserPassword", userpassword);

                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();


                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            gg = new ManageUsers();


                            if ((reader["priv_ID"].Equals(System.DBNull.Value)) == true)
                            {

                                gg.priv_ID = 0;
                            }
                            else
                            {
                                gg.priv_ID = Convert.ToInt32(reader["priv_ID"]);
                            }


                            mylist.Add(gg);


                        }

                    }

                    return mylist;
                }

            }
            catch (Exception e)
            {
                gg = null;
                return mylist;
            }
        }


    }
}
