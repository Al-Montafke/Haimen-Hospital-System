using Microsoft.Data.SqlClient;

namespace HaimenHospital.Core.Data;

// One place that knows where the database is. Every repository opens its connection through here.
public static class Db
{
    public static string ConnectionString { get; set; } =
        @"Server=(localdb)\MSSQLLocalDB;Database=HaimenHospital;Integrated Security=true;TrustServerCertificate=true";

    public static SqlConnection Open()
    {
        var connection = new SqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }
}
