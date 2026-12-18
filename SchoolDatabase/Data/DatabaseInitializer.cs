namespace SchoolDatabase.Data;

internal class DatabaseInitializer(string connectionString)
{
    private readonly string _connectionString = connectionString;

    public void Initialize()
    {
        CreateDatabase();
        CreateTables();
        Seed();
    }

    private void CreateDatabase()
    {

    }

    private void CreateTables()
    {

    }

    private void Seed()
    {

    }
}
