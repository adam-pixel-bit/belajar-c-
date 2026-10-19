using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString =
            "Server=localhost,8000;" +
            "Database=LksCrudDb;" +
            "User Id=sa;" +
            "Password=ADAM250170!;" +
            "TrustServerCertificate=True;";

        try
        {
            using SqlConnection koneksi = new SqlConnection(connectionString);
            koneksi.Open();
            Console.WriteLine("Berhasil terhubung ke database");
        } catch (Exception error)
        {
            Console.WriteLine("Gagal terhubung ke database.");
            Console.WriteLine(error.Message);
        }
    }
}