using Microsoft.Data.SqlClient;
using System.Data;

class Program
{
    static void Main()
    {
        Console.Write("Masukkan kode atau nama barang yang ingin dicari: ");
        string pencarian = Console.ReadLine().ToUpper() ?? "";
        if (string.IsNullOrWhiteSpace(pencarian))
        {
            Console.WriteLine("Pencarian tidak boleh kosong.");
            return;
        }

        string connectionString = "Server=localhost,8000;" + "Database=LksCrudDb;" + "User Id=sa;" + "password=ADAM250170!;" + "TrustServerCertificate=True;";
        string query = @"SELECT Kode, Nama, Harga, Stock FROM Barang WHERE Kode LIKE @pencarian or Nama LIKE @pencarian ORDER BY Nama;";

        try
        {
            using SqlConnection koneksi = new SqlConnection(connectionString);
            koneksi.Open();
            using SqlCommand perintah = new SqlCommand(query, koneksi);

            perintah.Parameters.Add("@Pencarian", SqlDbType.NVarChar, 100).Value = "%" + pencarian + "%";

            using SqlDataReader pembaca = perintah.ExecuteReader();

            bool ditemukan = false;

            Console.WriteLine("===== HASIL PENCARIAN =====");
            while (pembaca.Read())
            {
                ditemukan = true;
                string kode = pembaca.GetString(0);
                string nama = pembaca.GetString(1);
                int harga = pembaca.GetInt32(2);
                int stock = pembaca.GetInt32(3);
                Console.WriteLine($"KODE: {kode} | NAMA: {nama} | HARGA: {harga} | STOCK: {stock} | ");
            }
            if (!ditemukan)
            {
                Console.WriteLine("Data barang tidak ditemukan.");
            }
        } catch (Exception error)
        {
            Console.WriteLine("Gagal menemukan data.");
            Console.WriteLine(error.Message);
        }
    }
}