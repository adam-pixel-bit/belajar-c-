List<Barang> daftarBarang = new List<Barang>();

bool programBerjalan = true;

while (programBerjalan)
{
    Console.WriteLine();
    Console.WriteLine("===== MENU DATA BARANG =====");
    Console.WriteLine("1. Tambah Barang");
    Console.WriteLine("2. Lihat Daftar Barang");
    Console.WriteLine("0. Keluar");

    Console.Write("Pilih menu: ");
    string pilihan = Console.ReadLine() ?? "";

    switch (pilihan)
    {
        case "1":
            TambahBarang(daftarBarang);
            break;

        case "2":
            TampilkanDaftarBarang(daftarBarang);
            break;

        case "0":
            programBerjalan = false;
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

    Console.Write("Masukkan stok barang: ");
    int stok = Convert.ToInt32(Console.ReadLine());

    Barang barangBaru = new Barang();

    barangBaru.Kode = kode;
    barangBaru.Nama = nama;
    barangBaru.Harga = harga;
    barangBaru.Stok = stok;

    daftarBarang.Add(barangBaru);

    Console.WriteLine("Barang berhasil ditambahkan.");
}

void TampilkanDaftarBarang(List<Barang> daftarBarang)
{
    Console.WriteLine();
    Console.WriteLine("===== DAFTAR BARANG =====");

    if (daftarBarang.Count == 0)
    {
        Console.WriteLine("Belum ada data barang.");
    }
    else
    {
        foreach (Barang barang in daftarBarang)
        {
            Console.WriteLine(
                barang.Kode + " | " +
                barang.Nama + " | " +
                barang.Harga + " | " +
                barang.Stok
            );
        }
    }
}

class Barang
{
    public string Kode { get; set; } = "";
    public string Nama { get; set; } = "";
    public int Harga { get; set; }
    public int Stok { get; set; }
}