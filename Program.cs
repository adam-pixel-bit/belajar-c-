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
            using SqlConnection koneksidatbase = new SqlConnection(connectionString);
            koneksidatbase.Open();
            string query = "SELECT Kode, Nama, Harga, Stock FROM Barang";
            using SqlCommand perintah = new SqlCommand(query, koneksidatbase);
            using SqlDataReader pembaca = perintah.ExecuteReader();

            Console.WriteLine("===== DAFTAR BARANG =====");

            while (pembaca.Read())
            {
                string kode = pembaca.GetString(0);
                string nama = pembaca.GetString(1);
                int harga = pembaca.GetInt32(2);
                int stock = pembaca.GetInt32(3);
                Console.WriteLine($"Kode:{kode} | Nama:{nama} | Harga:{harga} | Stock:{stock} | ");
            }
        }
        catch (Exception error)
        {
            Console.WriteLine("Gagal mengambil data.");
            Console.WriteLine(error.Message);
        }
    }
}