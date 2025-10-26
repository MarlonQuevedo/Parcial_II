using Microsoft.Data.SqlClient;
using System.Configuration;

namespace Cliente.Repositorios
{
    public static class Db
    {
        public static SqlConnection GetConn()
            => new SqlConnection(ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString);
    }
}
