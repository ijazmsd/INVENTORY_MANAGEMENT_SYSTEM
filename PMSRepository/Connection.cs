using System.Configuration;

namespace PMSRepository
{
    public static class Connection
    {
        public static string LiveConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["live_dbName"].ToString();
        }
    }
}
