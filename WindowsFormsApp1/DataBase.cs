using MySql.Data.MySqlClient;

namespace SOHATS
{
    
    
        public static class Database
        {
            private static string connStr = "Server=localhost;Port=3306;Database=sohats;Uid=root;Pwd=;Charset=utf8;";

            public static MySqlConnection GetConnection()
            {
                return new MySqlConnection(connStr);
            }
        }

    
}
