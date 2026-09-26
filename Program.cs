List<Barang> daftarbarang = new List<Barang>();

bool programBerjalan = true;

while (programBerjalan)
{
    Console.WriteLine();
    Console.WriteLine("===== MENU DAFTAR BARANG =====");
    Console.WriteLine("1. Tambah barang");
    Console.WriteLine("2. Lihat daftar barang");
    Console.WriteLine("3. Cari barang");
    Console.WriteLine("0. Keluar");

    Console.Write("Pilih menu: ");
    string pilihan = Console.ReadLine() ?? "";

    switch (pilihan)
    {
        case "1":
        TambahBarang(daftarbarang);
        break;

        case "2":
        TampilkanDaftarBarang(daftarbarang);
        break;

        case "3":
        caribarang(daftarbarang);
        break;
        
        case "0":
        programBerjalan = false;
        Console.WriteLine("Program selesai.");
        break;

        default:
        Console.WriteLine("Menu tidak tersedia.");
        break;
    }
}

void caribarang(List<Barang> daftarBarang){
    Console.WriteLine("");
    Console.WriteLine("===== CARI BARANG =====");

    Console.Write("Masukkan kode atau nama barang: ");
    string katakunci = Console.ReadLine() ?? "";

    bool ditemukan = false;

    foreach( Barang barang in daftarBarang){
        
        bool kodesesuai = barang.Kode.ToLower().Contains(katakunci.ToLower());
        bool namasesuai = barang.Nama.ToLower().Contains(katakunci.ToLower());

        if(kodesesuai || namasesuai)
        {
            Console.WriteLine(
                barang.Kode + " | " +
                barang.Nama + " | " +
                barang.Harga + " | " +
                barang.Stock
            );
            ditemukan = true;
        }
    }

    if(ditemukan == false)
    {
        Console.WriteLine("barang tidak ditemukan.");
    }
}

void TambahBarang(List<Barang> daftarBarang)
{
    Console.WriteLine();
    Console.WriteLine("===== TAMBAH BARANG =====");

    Console.Write("Masukkan kode barang: ");
    string kode = Console.ReadLine() ?? "";

    Console.Write("Masukkan nama barang: ");
    string nama = Console.ReadLine() ?? "";

    Console.Write("Masukkan harga barang: ");
    int harga = Convert.ToInt32(Console.ReadLine());

    Console.Write("Masukkan stock barang: ");
    int stock = Convert.ToInt32(Console.ReadLine());

    Barang barang = new Barang();

    barang.Kode = kode;
    barang.Nama = nama;
    barang.Harga = harga;
    barang.Stock = stock;

    daftarbarang.Add(barang);
}

void TampilkanDaftarBarang(List<Barang> daftarBarang)
{
    Console.WriteLine();
    Console.WriteLine("===== DAFTAR BARANG =====");

    if ( daftarBarang.Count == 0)
    {
        Console.WriteLine("Belum ada data barang.");
    } else
    {
        foreach(Barang barang in daftarBarang)
        {
            Console.WriteLine(
                barang.Kode + " | " + barang.Nama + " | " + barang.Harga + " | " + barang.Stock
            );
        }
    }
}
class Barang
{
    public string Kode {get; set;}= "";
    public string Nama {get; set;}= "";
    public int Harga {get; set;}
    public int Stock {get; set;}
}