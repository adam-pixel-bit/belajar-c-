List<Barang> daftarbarang = new List<Barang>();

bool Program = true;

while (Program)
{
    Console.WriteLine("");
    Console.WriteLine("===== MENU DAFTAR BARANG =====");
    Console.WriteLine("1. Tambah barang");
    Console.WriteLine("2. Lihat barang");
    Console.WriteLine("3. Edit barang");
    Console.WriteLine("4. Cari barang");
    Console.WriteLine("5. Hapus barang");
    Console.WriteLine("0. Keluar");

    Console.Write("Pilih menu:");
    string pilihan = Console.ReadLine() ?? "";

    switch (pilihan)
    {
        case "1":
        TambahBarang(daftarbarang);
        break;

        case "2":
        LihatBarang(daftarbarang);
        break;

        case "3":
        EditBarang(daftarbarang);
        break;

        case "4":
        CariBarang(daftarbarang);
        break;

        case "5":
        HapusBarang(daftarbarang);
        break;

        case "0":
        Program = false;
        Console.WriteLine("Program Selesai.");
        break;

        default:
        Console.WriteLine();
        Console.WriteLine("Pilihan menu tidak tersedia.");
        break;
    }
}

void TambahBarang(List<Barang> daftarbarang)
{
    Console.WriteLine("");
    Console.WriteLine("===== TAMBAH BARANG =====");

    Console.Write("Masukkan kode barang:");
    string kode = Console.ReadLine() ?? "";

    Console.Write("Masukkan nama barang:");
    string nama = Console.ReadLine() ?? "";

    Console.Write("Masukkan harga barang:");
    int harga = Convert.ToInt32(Console.ReadLine());

    Console.Write("Masukkan stock barag:");
    int stock = Convert.ToInt32(Console.ReadLine());

    Barang barang = new Barang();
    barang.Kode = kode;
    barang.Nama = nama;
    barang.Harga = harga;
    barang.Stock = stock;
    daftarbarang.Add(barang);

    Console.WriteLine();
    Console.WriteLine("Barang berhasil ditambahkan.");
}

void LihatBarang(List<Barang> daftarbarang)
{
    Console.WriteLine("");
    Console.WriteLine("===== LIHAT BARANG =====");

    if(daftarbarang.Count == 0)
    {
        Console.WriteLine("Daftar barang tidak tersedia.");
    } else
    {
        foreach(Barang barang in daftarbarang)
        {
            Console.WriteLine(
                barang.Kode + " | " + barang.Nama + " | " + barang.Harga + " | " + barang.Stock
            );
        }
    }
}

void EditBarang(List<Barang> daftarbarang)
{
    Console.WriteLine("");
    Console.WriteLine("===== EDIT BARANG =====");

    Console.Write("Masukkan kode barang:");
    string katakunci = Console.ReadLine() ?? "";

    bool ditemukan = false ;

    foreach(Barang barang in daftarbarang)
    {
        if(barang.Kode.ToLower() == katakunci.ToLower())
        {
            Console.WriteLine("Barang ditemukan.");

            Console.Write("Masukkan nama barang baru:");
            string namabaru = Console.ReadLine() ?? "";

            Console.Write("Masukkan harga barang baru:");
            int hargabaru = Convert.ToInt32(Console.ReadLine());

            Console.Write("Masukkan stock barang baru:");
            int stockbaru = Convert.ToInt32(Console.ReadLine());

            barang.Nama = namabaru;
            barang.Harga = hargabaru;
            barang.Stock = stockbaru;

            Console.WriteLine("Data barang berhasil diubah.");

            ditemukan = true;
        }
    }

    if(ditemukan == false)
    {
        Console.WriteLine("Data Tidak ditemukan.");
    }
}

void CariBarang(List<Barang> daftarbarang)
{
    Console.WriteLine("");
    Console.WriteLine("===== CARI BARANG =====");

    Console.Write("Masukkan kode atau nama barang:");
    string katakunci = Console.ReadLine() ?? "";

    bool ditemukan = false;

    foreach(Barang barang in daftarbarang)
    {
        bool kodesesuai = barang.Kode.ToLower().Contains(katakunci.ToLower());
        bool namasesuai = barang.Nama.ToLower().Contains(katakunci.ToLower());

        if(kodesesuai || namasesuai)
        {
            Console.WriteLine(
                barang.Kode + " | " + barang.Nama + " | " + barang.Harga + " | " + barang.Stock
            ); 
            ditemukan = true;
        }
    }

    if(ditemukan == false)
    {
        Console.WriteLine("Barang tidak ditemukan.");
    }
}

void HapusBarang(List<Barang> daftarbarang)
{
    Console.WriteLine("");
    Console.WriteLine("===== HAPUS BARANG =====");

    Console.Write("Masukkan kode barang:");
    string katakunci = Console.ReadLine() ?? "";

    bool ditemukan = false;

    for(int i = 0; i < daftarbarang.Count; i++)
    {
        if(daftarbarang[i].Kode.ToLower() == katakunci.ToLower())
        {
            Console.WriteLine("Data yang akan dihapus:");
            Console.WriteLine(daftarbarang[i].Kode + " | " + daftarbarang[i].Nama + " | " + daftarbarang[i].Harga + " | " + daftarbarang[i].Stock + " | " );

            Console.Write("Yakin ingin menghapus? (y/n)");
            string konfirmasi = Console.ReadLine() ?? "";

            if(konfirmasi.ToLower() == "y")
            {
                daftarbarang.RemoveAt(i);
                Console.WriteLine("Data barang behasil dihapus.");
            } else
            {
                Console.WriteLine("Hapus barang dibatalkan.");  
            }

            ditemukan = true;
            break;
        }
    }

    if(ditemukan == false)
    {
        Console.WriteLine("Kode barang tidak ditemukan.");
    }
}
class Barang
{
    public string Kode {get; set;} = "" ;
    public string Nama {get; set;} = "" ;
    public int Harga {get; set;}
    public int Stock {get; set;}
}