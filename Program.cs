List<Barang> daftarbarang = new List<Barang>();

bool programberjalan = true; 

while (programberjalan)
{
    Console.WriteLine("");
    Console.WriteLine("===== MENU DATA BARANG =====");
    Console.WriteLine("1. Tambahkan Barang");
    Console.WriteLine("2. Lihat Daftar Barang");
    Console.WriteLine("0. Keluar");

    Console.Write("Pilih Menu: ");
    string pilihan = Console.ReadLine() ?? "";

    switch (pilihan)
    {
        case "1":
            TambahkanBarang(daftarbarang);
            break;

        case "2":
            lihatdaftarbarang(daftarbarang);
            break;

        case "0":
            programberjalan = false;
            Console.WriteLine("Program selesai.");
            break;

        default:
            Console.WriteLine("Menu tidak tersedia. Pilih 1, 2, atau 0.");
            break;
    }

}

void TambahkanBarang(List<Barang> daftarbarang)
{
    Console.WriteLine("");
    Console.WriteLine("===== TAMBAH BARANG =====");

    Console.Write("Masukkan kode barang: ");
    string kode = Console.ReadLine();

    Console.Write("Masukkan nama barang: ");
    string nama = Console.ReadLine();

    Console.Write("Masukkan harga barang: ");
    int harga = Convert.ToInt32(Console.ReadLine());

    Console.Write("Masukkan stock barang: ");
    int stock = Convert.ToInt32(Console.ReadLine());

    Barang barangbaru = new Barang();

    barangbaru.Kode = kode;
    barangbaru.Nama = nama;
    barangbaru.Harga = harga;
    barangbaru.Stock = stock;

    daftarbarang.Add(barangbaru);

    Console.WriteLine("Barang berhasil ditambahkan");
}

void lihatdaftarbarang (List<Barang> daftarbarang)
{
    Console.WriteLine();
    Console.WriteLine("===== DAFTAR BARANG =====");

    if(daftarbarang.Count == 0)
    {
        Console.WriteLine("Belum ada data barang.");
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
class Barang
{
    public string Kode { get; set;} = "" ;
    public string Nama { get; set;} = "" ;
    public int Harga { get; set;}
    public int Stock { get; set;}
}