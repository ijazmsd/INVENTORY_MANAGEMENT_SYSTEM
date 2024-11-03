using PMSRepository.Helpers;
using PMSRepository.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace PMSRepository.Repository
{
    public class ProductRepository
    {
        private static string _connString { get; set; }
        static ProductRepository()
        {
            _connString = Connection.LiveConnectionString();
        }
        public static Common InsertUpdateProduct(int ProductID, string ProductName, int CategoryID, string ProductCode, int AlertQuantity, string Image, string Color, string Description, int StatusID, Decimal Discount, Decimal Quantity, Decimal PurchasePrice, Decimal SalePrice,int CompanyId)
        {
            Common obj = null;
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_Product", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Insert);
                    cmd.Parameters.AddWithValue("@pproduct_id", ProductID);
                    cmd.Parameters.AddWithValue("@pproduct_name", ProductName);
                    cmd.Parameters.AddWithValue("@pcategory_id", CategoryID);
                    cmd.Parameters.AddWithValue("@pproduct_code", ProductCode);
                    cmd.Parameters.AddWithValue("@palert_quantity", AlertQuantity);                  
                    cmd.Parameters.AddWithValue("@pimage", Image);
                    cmd.Parameters.AddWithValue("@pcolor", Color);
                    cmd.Parameters.AddWithValue("@pdescription", Description);
                    cmd.Parameters.AddWithValue("@pstatus_id", StatusID);
                    cmd.Parameters.AddWithValue("@Quantity", Quantity);
                    cmd.Parameters.AddWithValue("@Discount", Discount);
                    cmd.Parameters.AddWithValue("@PurchasePrice", PurchasePrice);
                    cmd.Parameters.AddWithValue("@SalePrice", SalePrice);
                    cmd.Parameters.AddWithValue("@CompanyId", CompanyId);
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
        public static List<Product> GetProduct(int? CategoryID,int StatusID)
        {
            Product Items = null;
            List<Product> mylist = new List<Product>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_Product", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Select);
                    cmd.Parameters.AddWithValue("@pcategory_id", CategoryID);
                    cmd.Parameters.AddWithValue("@pstatus_id", StatusID);
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Items = new Product();
                            Items.ProductID = Convert.ToInt32(reader["ProductID"]);
                            Items.ProductName = Convert.ToString(reader["ProductName"]);
                            Items.CategoryID = Convert.ToInt32(reader["CategoryID"]);
                            if (!(reader["CompanyId"].Equals(DBNull.Value)))
                            { 
                                Items.CompanyId = Convert.ToInt32(reader["CompanyId"]);
                            }
                            Items.CategoryName = Convert.ToString(reader["CategoryName"]);
                            Items.ProductCode = Convert.ToString(reader["ProductCode"]);
                            Items.AlertQuantity = Convert.ToInt32(reader["AlertQuantity"]);
                            Items.FileName = Convert.ToString(reader["Image"]);
                            if (!String.IsNullOrEmpty(Items.FileName))
                            {
                                Items.FilePath = Convert.ToString("/Image/ProductImages/" + Items.FileName);
                            }
                            Items.Color = Convert.ToString(reader["Color"]);
                            Items.Description = Convert.ToString(reader["Description"]);
                            Items.Status = Convert.ToString(reader["Status"]);
                            Items.StatusID = Convert.ToInt32(reader["Status_id"]);
                            Items.PurchasePrice = Convert.ToDecimal(reader["PurchasePrice"]); 
                            Items.SalePrice = Convert.ToDecimal(reader["SalePrice"]); 
                            Items.Discount = Convert.ToInt32(reader["Discount"]);
                            Items.CompanyName = Convert.ToString(reader["CompanyName"]);
                            mylist.Add(Items);
                        }
                    }
                }
                return mylist;
            }
            catch (Exception e)
            {
                Items = null;
                return mylist;
            }
        }

        public static List<ManageCategory> GetCategory()
        {
            ManageCategory Items = null;
            List<ManageCategory> mylist = new List<ManageCategory>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_Category", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.DropDown);
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Items = new ManageCategory()
                            {
                                CategoryID = Convert.ToInt32(reader["CategoryID"]),
                                CategoryName = reader["CategoryName"].ToString()

                            };
                            mylist.Add(Items);
                        }
                    }
                }
                return mylist;
            }
            catch (Exception e)
            {
                Items = null;
                return mylist;
            }
        }

        public static List<Product> GetProductdropdown(int? ProductID,int StatusID)
        {
            Product Items = null;
            List<Product> mylist = new List<Product>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_Product", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", 6);
                    cmd.Parameters.AddWithValue("@pproduct_id", ProductID);
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Items = new Product()
                            {
                                ProductID = Convert.ToInt32(reader["ProductID"]),
                                ProductName = reader["ProductName"].ToString(),
                                PurchasePrice = Convert.ToDecimal(reader["PurchasePrice"]),
                                SalePrice = Convert.ToDecimal(reader["SalePrice"])

                            };
                            mylist.Add(Items);
                        }
                    }
                }
                return mylist;
            }
            catch (Exception e)
            {
                Items = null;
                return mylist;
            }
        }

        public static List<Product> GetAllSubMenuList(int MenuID)
        {
            int StatusID = 0;
            Product Items = null;
            List<Product> mylist = new List<Product>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("proc_sub_menu_List", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@pmenu_id", MenuID);
                    cmd.Parameters.AddWithValue("@pstatus_id", StatusID);
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Items = new Product();
                            Items.ProductID = Convert.ToInt32(reader["ProductID"]);
                            Items.ProductName = Convert.ToString(reader["ProductName"]);
                            Items.ProductID = Convert.ToInt32(reader["ProductID"]);
                            Items.SalePrice = Convert.ToDecimal(reader["SalePrice"]);
                            Items.FileName = Convert.ToString(reader["Image"]);
                            if (Items.FileName != null)
                            {
                                Items.FilePath = Convert.ToString("/Image/MenuImages/" + Items.FileName);
                            }
                            Items.Color = Convert.ToString(reader["Color"]);
                            Items.Description = Convert.ToString(reader["Description"]);
                            Items.Status = Convert.ToString(reader["Status"]);
                            Items.StatusID = Convert.ToInt32(reader["StatusID"]);
                            mylist.Add(Items);
                        }
                    }

                }

                return mylist;
            }
            catch (Exception e)
            {
                Items = null;
                return mylist;
            }
        }

    }
}
