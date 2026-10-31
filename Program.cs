using Microsoft.Data.SqlClient;
using System.Data;

class Program
{
    static readonly string connectionString = "Server=localhost,8000;" + "Database=LksCrudDb;" + "User Id=sa;" + "Password=ADAM250170!;" + "TrustServerCertificate=True;";

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("===== MENU BARANG =====");
            Console.WriteLine("1. Tampilkan barang");
            Console.WriteLine("2. Tambah barang");
            Console.WriteLine("3. Cari barang");
            Console.WriteLine("4. Edit barang");
            Console.WriteLine("5. Hapus barang");
            Console.WriteLine("0. Keluar");

            Console.Write("Pilih menu: ");
            string pilihan = Console.ReadLine() ?? "";

            switch (pilihan)
            {
                case "1":
                    TampilkanBarang();
                    break;

                case "2":
                    TambahBarang();
                    break;

                case "3":
                    CariBarang();
                    break;

                case "4":
                    EditBarang();
                    break;

                case "5":
                    HapusBarang();
                    break;

                case "0":
                    Console.WriteLine("Program selesai.");
                    return;

                default:
                    Console.WriteLine("Pilihan tidak tersedia.");
                    break;
            }

        }
    }

    static void TampilkanBarang()
    {
        string query = @"SELECT Kode, Nama, Harga, Stock FROM Barang ORDER BY Kode";

        try
        {
            using SqlConnection koneksi = new SqlConnection(connectionString);
            koneksi.Open();
            using SqlCommand perintah = new SqlCommand(query, koneksi);
            using SqlDataReader pembaca = perintah.ExecuteReader();
            bool ditemukan = false;

            Console.WriteLine();
            Console.WriteLine("===== DAFTAR BARANG =====");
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
                Console.WriteLine("Barang belum tersedia.");
            }

        } catch (Exception error)
        {
            Console.WriteLine("Gagal menampilkan data.");
            Console.WriteLine(error.Message);
        }
    }

    static void TambahBarang()
    {
        Console.Write("Masukkan kode barang: ");
        string kode = Console.ReadLine().ToUpper() ?? "";

        Console.Write("Masukkan nama barang: ");
        string nama = Console.ReadLine() ?? "";

        Console.Write("Masukkan harga barang: ");
        if(!int.TryParse(Console.ReadLine(), out int harga))
        {
            Console.WriteLine("Harga harus berupa angka.");
            return;
        }

        Console.Write("Masukkan stock barang: ");
        if(!int.TryParse(Console.ReadLine(), out int stock))
        {
            Console.WriteLine("Stock harus berupa angka.");
            return;
        }

        if(string.IsNullOrWhiteSpace(kode) || string.IsNullOrWhiteSpace(nama))
        {
            Console.WriteLine("Kode dan nama wajid di isi.");
            return;
        }

        if(harga < 0 || stock < 0)
        {
            Console.WriteLine("Harga dan stock tidak boleh negatif.");
            return;
        }

        string query = @"INSERT INTO barang (Kode, Nama, Harga, Stock) VALUES (@kode, @nama, @harga, @stock)";

        try
        {
            using SqlConnection koneksi = new SqlConnection(connectionString);
            koneksi.Open();
            using SqlCommand perintah = new SqlCommand(query, koneksi);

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

    static void CariBarang()
    {
        Console.Write("Masukkan kode atau nama barang: ");
        string KataKunci = Console.ReadLine().ToUpper() ?? "";
        if (string.IsNullOrWhiteSpace(KataKunci))
        {
            Console.WriteLine("Pencarian tidak boleh kosong.");
            return;
        }

        string query = @"SELECT Kode, Nama, Harga, Stock FROM barang WHERE Kode LIKE @KataKunci or Nama LIKE @KataKunci ORDER BY Kode";

        try
        {
            using SqlConnection koneksi = new SqlConnection(connectionString);
            koneksi.Open();
            using SqlCommand perintah = new SqlCommand(query, koneksi);

            perintah.Parameters.Add("@KataKunci", SqlDbType.NVarChar, 100). Value = "%" + KataKunci + "%";
            
            using SqlDataReader pembaca = perintah.ExecuteReader();
            bool ditemukan = false;

            while (pembaca.Read())
            {
                ditemukan = true;
                Console.WriteLine($"KODE: {pembaca.GetString(0)} |  NAMA: {pembaca.GetString(1)} | HARGA: {pembaca.GetInt32(2)} | STOCK: {pembaca.GetInt32(3)}");
            }
            if (!ditemukan)
            {
                Console.WriteLine("Barang tidak ditemukan.");
            }
            
        } catch (Exception error)
        {
            Console.WriteLine("Gagal mencari data.");
            Console.WriteLine(error.Message);
        }
    }

    static void EditBarang()
    {
        Console.Write("Masukkan kode barang yang ingin di edit: ");
        string kode = Console.ReadLine().ToUpper() ?? "";

        Console.Write("Masukkan nama baru: ");
        string nama = Console.ReadLine() ?? "";

        Console.Write("Masukkan harga baru: ");
        if(!int.TryParse(Console.ReadLine(), out int harga))
        {
            Console.WriteLine("Harga harus berupa angka.");
            return;
        }

        Console.Write("Masukkan stock baru: ");
        if(!int.TryParse(Console.ReadLine(), out int stock))
        {
            Console.WriteLine("Stock harus berupa angka.");
            return;
        }

        string query = @"UPDATE barang SET Nama = @nama, Harga = @harga, Stock = @stock WHERE Kode = @kode ";

        try
        {
            using SqlConnection koneksi = new SqlConnection(connectionString);
            koneksi.Open();
            using SqlCommand perintah = new SqlCommand(query, koneksi);

            perintah.Parameters.Add("@kode", SqlDbType.NVarChar, 20).Value = kode;
            perintah.Parameters.Add("@nama", SqlDbType.NVarChar, 100).Value = nama;
            perintah.Parameters.Add("@harga", SqlDbType.Int).Value = harga;
            perintah.Parameters.Add("@stock", SqlDbType.Int).Value = stock;

            int jumlahbaris = perintah.ExecuteNonQuery();

            if(jumlahbaris == 0)
            {
                Console.WriteLine("Barang tidak ditemukan.");
            }
            else
            {
                Console.WriteLine("Barang berhasil diubah.");
            }
        } catch (Exception error)
        {
            Console.WriteLine("Gagal mengubah data.");
            Console.WriteLine(error.Message);
        }
    }

    static void HapusBarang()
    {
        Console.Write("Masukkan kode yang ingin dihapus: ");
        string kode = Console.ReadLine().ToUpper() ?? "";

        Console.Write("Yakin ingin mengapus? (y/n): ");
        string jawaban = Console.ReadLine().ToLower() ?? "";

        if(jawaban != "y")
        {
            Console.WriteLine("Penghapus dibatalkan.");
            return;
        }

        string query = @"DELETE FROM barang WHERE Kode = @kode";

        try
        {
            using SqlConnection koneksi = new SqlConnection(connectionString);
            koneksi.Open();
            using SqlCommand perintah = new SqlCommand(query, koneksi);

            perintah.Parameters.Add("@kode", SqlDbType.NVarChar, 20).Value = kode;

            int jumlahbaris = perintah.ExecuteNonQuery();

            if (jumlahbaris == 0)
            {
                Console.WriteLine("Barang tidak ditemukan.");
            } else
            {
                Console.WriteLine("Barang berhasil dihapus.");
            }
        } catch (Exception error)
        {
            Console.WriteLine("Gagal menghapus data.");
            Console.WriteLine(error.Message);
        }

    }
}