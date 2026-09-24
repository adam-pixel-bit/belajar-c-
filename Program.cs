List<Barang> daftarBarang = new List<Barang>();

bool programberlajan = true;

while(programberlajan)
{
    Console.WriteLine();
    Console.WriteLine("===== MENU DATA BARANG =====");
    Console.WriteLine("1. Tambah barang");
    Console.WriteLine("2. Lihat daftar baranng");
    Console.WriteLine("0. Keluar");

    Console.Write("Pilih menu: ");
    string pilih = Console.ReadLine() ?? "";

    switch (pilih)
    {
        case "1":
            TambahBarang(daftarBarang);
            break;

        case "2":
            TampilkanDaftarBarang(daftarBarang);
            break;

        case "0":
            programberlajan = false;
            Console.WriteLine("Program selesai.");
            break;

        default:
            Console.WriteLine("Menu tidak tersedia. Pilih 1, 2, atau 0.");
            break;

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

        daftarBarang.Add(barang);

        Console.Write("");
        Console.WriteLine("Barang berhasil ditambahkan.");
    }

void TampilkanDaftarBarang(List<Barang> daftarBarang)
{
    if (daftarBarang.Count == 0)
    {
        Console.Write("Belum ada data barang");
    } else
    {
        foreach (Barang barang in daftarBarang)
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