using Microsoft.Data.SqlClient;
using System.Data;

class Program
{
    static void Main()
    {
        Console.Write("Masukkan kode barang yang ingin di hapus: ");
        string Kode = Console.ReadLine().ToUpper() ?? "";
        if (string.IsNullOrWhiteSpace(Kode))
        {
            Console.WriteLine("Kode wajib di isi.");
            return;
        }

        Console.Write("Yakin ingin menghapus barang ini? (y/n): ");
        string Konfirmasi = Console.ReadLine().ToLower() ?? "";

        if(Konfirmasi != "y")
        {
            Console.WriteLine("Penghapus dibatalkan.");
            return;
        }

        string connectionString = "Server=localhost,8000;" + "Database=LksCrudDb;" + "User Id=sa;" + "Password=ADAM250170!;" + "TrustServerCertificate=True;";
        string query = @"DELETE FROM Barang WHERE Kode = @Kode";
        
        try
        {
            using SqlConnection koneksi = new SqlConnection(connectionString);
            koneksi.Open();
            using SqlCommand perintah = new SqlCommand(query, koneksi);

            perintah.Parameters.Add("@Kode", SqlDbType.NVarChar, 20).Value = Kode;

            int JumlahBaris = perintah.ExecuteNonQuery();
            if (JumlahBaris == 0)
            {
                Console.WriteLine("Data barang tidak ditemukan.");
            } else
            {
                Console.WriteLine("Data barang berhasil dihapus");
            }
        } catch (Exception error)
        {
            Console.WriteLine("Gagal menghapus data.");
            Console.WriteLine(error.Message);
        }
    }
}