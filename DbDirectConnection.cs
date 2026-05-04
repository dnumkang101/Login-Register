using MySql.Data.MySqlClient;

public static class DbDirectConnection
{
    // Laragon / local MySQL default: root no password.
    // Set to the database created from the provided dump: `infosys`.
    // Disable SSL for local development (adjust for production).
    public static string ConnectionString = "server=localhost;port=3306;database=infosys;uid=root;pwd=;";

    public static MySqlConnection GetConnection()
    {
        return new MySqlConnection(ConnectionString);
    }
}   