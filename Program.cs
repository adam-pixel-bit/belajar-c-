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
            string query = "SELECT Id, Kode, Nama, Harga, Stock FROM Barang";
            using SqlCommand perintah = new SqlCommand(query, koneksi);
            using SqlDataReader pembaca = perintah.ExecuteReader();

            Console.WriteLine("===== DAFTAR BARANG =====");

            while (pembaca.Read())
            {
                int id = pembaca.GetInt32(0);
                string kode = pembaca.GetString(1);
                string nama = pembaca.GetString(2);
                int harga = pembaca.GetInt32(3);
                int stock = pembaca.GetInt32(4);

                Console.WriteLine(
                    $"IDas: {id} | Kode: {kode} | Nama: {nama} | " +
                    $"Harga: {harga} | Stock: {stock}");
            }
        }
        catch (Exception error)
        {
            Console.WriteLine("Gagal mengambil data.");
            Console.WriteLine(error.Message);
        }
    }
}