List<Barang> daftarbarang = new List<Barang>();

bool programberlajan = true ;

while (programberlajan)
{
    Console.WriteLine();
    Console.WriteLine("===== MENU DAFTAR BARANG =====");
    Console.WriteLine("1. Tambah Barang ");
    Console.WriteLine("2. Lihat daftar Barang ");
    Console.WriteLine("3. Cari Barang ");
    Console.WriteLine("4. Edit Barang ");
    Console.WriteLine("5. Hapus Barang ");
    Console.WriteLine("0. Keluar ");

    Console.WriteLine();
    Console.Write("Pilih Menu: ");
    string pilihan = Console.ReadLine();

    switch(pilihan)
    {
        case "1":
        TambahBarang(daftarbarang);
        break;

        case "2":
        TampilkanBarang(daftarbarang);
        break;

        case "3":
        cariproduk(daftarbarang);
        break;

        case "4":
        editbarang(daftarbarang);
        break;

        case "5":
        hapusbarang(daftarbarang);
        break;

        case "0":
        programberlajan = false;
        Console.WriteLine();
        Console.WriteLine("Program selesai.");
        break;

        default: 
        Console.WriteLine("Menu tidak tersedia.");
        break;
    }

}

void hapusbarang(List<Barang> daftarbarang)
{
    Console.WriteLine();
    Console.WriteLine("===== HAPUS BARANG =====");

    Console.Write("Masukkan kode barang yang ingin dihapus: ");
    string kodecari = Console.ReadLine() ?? "";

    bool ditemukan = false;

    for(int i = 0; i < daftarbarang.Count; i++)
    {
        if(daftarbarang[i].Kode.ToLower() == kodecari.ToLower())
        {
            Console.WriteLine("Data yang akan dihapus: ");
            Console.WriteLine(daftarbarang[i].Kode + " | " + daftarbarang[i].Nama + " | " + daftarbarang[i].Harga + " | " + daftarbarang[i].Stock);

            Console.Write("Yakin ingin menghapus? (y/n):");
            string konfirmasi = Console.ReadLine() ?? "";

            if(konfirmasi.ToLower() == "y")
            {
                daftarbarang.RemoveAt(i);
                Console.WriteLine("Barang berhasil dihapus. ");
            } else
            {
                Console.WriteLine("Hapus barang dibatalkan. ");
            }

            ditemukan = true;
            break;
        }

        if(ditemukan == false)
        {
            Console.WriteLine("Barang tidak ditemukan.");
        }
    }
}

void editbarang (List<Barang> daftarbarang)
{
    Console.WriteLine();
    Console.WriteLine("===== EDIT BARANG =====");

    Console.Write("Masukkan kode barang yg ingin di edit: ");
    string kodecari = Console.ReadLine() ?? "";

    bool ditemukan = false ;

    foreach( Barang barang in daftarbarang)
    {
        if(barang.Kode.ToLower() == kodecari.ToLower()){
            Console.WriteLine("Data barang ditemukan.");
            Console.WriteLine(
                barang.Kode + " | " + barang.Nama + " | " + barang.Harga + " | " + barang.Stock
            );

            Console.Write("Masukkan nama barang baru: ");
            string namabaru = Console.ReadLine() ?? "";

            Console.Write("Masukkan harga barang baru: ");
            int hargabaru = Convert.ToInt32(Console.ReadLine());

            Console.Write("Masukkan stock barang baru: ");
            int stockbaru = Convert.ToInt32(Console.ReadLine());

            barang.Nama = namabaru;
            barang.Harga = hargabaru;
            barang.Stock = stockbaru;

            Console.WriteLine("Data barang berhasil diubah.");

            ditemukan = true;
            break;
        }
    }

    if (ditemukan == false)
    {
        Console.WriteLine("Kode barang tidak ditemukan.");
    }
}

void cariproduk(List<Barang> daftarBarang)
{
    Console.WriteLine();
    Console.WriteLine("===== CARI BARANG =====");

    Console.Write("Masukkan kode atau nama barang: ");
    string katakunci = Console.ReadLine() ?? "";

    bool ditemukan = false;

    foreach (Barang barang in daftarbarang)
    {
        bool kodesesuai = barang.Kode.ToLower().Contains(katakunci.ToLower());
        bool namasesuai = barang.Nama.ToLower().Contains(katakunci.ToLower());

        if( kodesesuai || namasesuai)
        {
            Console.WriteLine(
                barang.Kode + " | " + barang.Nama + " | " + barang.Harga + " | " + barang.Stock
            );
            ditemukan = true;
        }
    }

    if(ditemukan == false)
    {
        Console.WriteLine("Barang tidak ditemukan. ");
    }
}

void TambahBarang(List<Barang> daftarBarang)
{
    Console.WriteLine();
    Console.WriteLine("===== TAMBAH BARANG =====");

    Console.Write("Masukkan kode barang:");
    string kode = Console.ReadLine() ?? "";

    Console.Write("Masukkan nama barang:");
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

    Console.WriteLine("Barang berhasil ditambahkan.");
}

void TampilkanBarang(List<Barang> daftarbarang)
{
    Console.WriteLine();
    Console.WriteLine("===== DAFTAR BARANG =====");

    if( daftarbarang.Count == 0)
    {
        Console.WriteLine();
        Console.WriteLine("Belum ada barang.");
    } else
    {
        foreach( Barang barang in daftarbarang)
        {
            Console.WriteLine(
                barang.Kode + " | " + barang.Nama + " | " + barang.Harga + " | " + barang.Stock
            );
        }
    }
}

class Barang
{
    public string Kode {get; set;} = "";
    public string Nama {get; set;} = "";
    public int Harga {get; set;}
    public int Stock {get; set;}
}