using Microsoft.Data.SqlClient;
using System.Data;

class Program
{
    static void Main()
    {
        Console.Write("Masukkan kode barang: ");
        string kode = Console.ReadLine() ?? "";

        Console.Write("Masukkan nama barang: ");
        string nama = Console.ReadLine() ?? "";

        Console.Write("Masukkan harga barang: ");
        if(!int.TryParse(Console.ReadLine(), out int harga))
        {
            Console.WriteLine("harga harus berupa angka.");
            return;
        }

        Console.Write("Masukkan stock barang: ");
        if(!int.TryParse(Console.ReadLine(), out int stock))
        {
            Console.WriteLine("stock harus berupa angka.");
            return;
        }

        if(string.IsNullOrWhiteSpace(kode) || string.IsNullOrWhiteSpace(nama))
        {
            Console.WriteLine("Kode dan nama tidak boleh kosong.");
            return;
        }
        
        if(harga < 0 || stock < 0)
        {
            Console.WriteLine("Harga dan stock tidak boleh negatif.");
            return;
        }

        string connectionString =
            "Server=localhost,8000;" +
            "Database=LksCrudDb;" +
            "User Id=sa;" +
            "Password=ADAM250170!;" +
            "TrustServerCertificate=True;";

        string query = @"insert into Barang (Kode, Nama, Harga, Stock) values (@kode, @nama, @harga, @stock)";

        try
        {
            using SqlConnection koneksisdb = new SqlConnection(connectionString);
            koneksisdb.Open();
            using SqlCommand perintah = new SqlCommand(query, koneksisdb);

            perintah.Parameters.Add("@kode", SqlDbType.NVarChar, 20).Value = kode;
            perintah.Parameters.Add("@nama", SqlDbType.NVarChar, 100).Value = nama;
            perintah.Parameters.Add("@harga", SqlDbType.Int).Value = harga;
            perintah.Parameters.Add("@stock", SqlDbType.Int).Value = stock;

            int jumlahbaris = perintah.ExecuteNonQuery();

            Console.WriteLine($"{jumlahbaris} data berhasil ditambahkan.");
        } catch (Exception error)
        {
            Console.WriteLine("Gagal menambahkan data.");
            Console.WriteLine(error.Message);
        }
    }
}