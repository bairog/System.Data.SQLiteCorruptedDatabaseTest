using System.Data.SQLite;

namespace System.Data.SQLiteCorruptedDatabaseTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = new SQLiteConnectionStringBuilder() { DataSource = "test_corrupted.db" };
            using (var connection = new SQLiteConnection(builder.ToString()))
            using (var command = connection.CreateCommand())
            {
                try
                {
                    connection.Open();
                    command.CommandText = "SELECT count(*) FROM Phones";
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine(reader.IsDBNull(0) ? "null" : reader.GetInt32(0).ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception: {ex}");
                }
            }
            Console.ReadKey();
        }
    }
}
