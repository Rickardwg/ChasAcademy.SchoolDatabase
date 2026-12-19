using Microsoft.Data.SqlClient;

namespace SchoolDatabase.Data;

internal class DatabaseInitializer
{
    private readonly string _connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Database=SchoolDb;Integrated Security=True;Trust Server Certificate=True;";

    public void Initialize()
    {
        CreateDatabase();
        CreateTables();
        Seed();
    }

    private void CreateDatabase()
    {
        string master = _connectionString.Replace("Database=SchoolDb", "Database=master");

        using var connection = new SqlConnection(master);
        connection.Open();

        string query = "SELECT DB_ID('SchoolDb')";
        using var check = new SqlCommand(query, connection);

        if (check.ExecuteScalar() == DBNull.Value)
        {
            query = "CREATE DATABASE [SchoolDb]";
            using var create = new SqlCommand(query, connection);
            create.ExecuteNonQuery();
        }
    }

    private void CreateTables()
    {

    }

    private void Seed()
    {

    }
}
