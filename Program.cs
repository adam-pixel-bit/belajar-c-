List<Barang> daftarbarang = new List<Barang>();

Console.Write("Mau Memasukkan Berapa Barang? ");
int jumlahbarang = Convert.ToInt32(Console.ReadLine());

for (int i = 1 ; i <= jumlahbarang; i++)
{
    Console.WriteLine();
    Console.WriteLine($"====== INPUT KE-{i} ======");

    Console.Write("Masukkan kode barang: ");
    string kode = Console.ReadLine() ?? "";

    Console.Write("Masukkan Nama barang: ");
    string nama = Console.ReadLine() ?? "";

    Console.Write("Masukkan Kategori barang: ");
    string Kategori = Console.ReadLine() ?? "";

    Console.Write("Masukkan Harga barang: ");
    int harga = Convert.ToInt32(Console.ReadLine());

    Console.Write("Masukkan Stock barang: ");
    int stock = Convert.ToInt32(Console.ReadLine());

    Barang barangBaru = new Barang();
    barangBaru.Kode = kode;
    barangBaru.Nama = nama;
    barangBaru.Kategori = Kategori;
    barangBaru.Harga = harga;
    barangBaru.Stock = stock;

    daftarbarang.Add(barangBaru);

    Console.WriteLine("");
    Console.WriteLine("Barang berhasil ditambahkan.");
}

Console.WriteLine();
Console.WriteLine("===== DAFTAR BARANG =====");

foreach (Barang barang in daftarbarang)
{
    Console.WriteLine("Kode: " + barang.Kode);
    Console.WriteLine("Nama: " + barang.Nama);
    Console.WriteLine("Nama: " + barang.Kategori);
    Console.WriteLine("Harga: " + barang.Harga);
    Console.WriteLine("Stock: " + barang.Stock);
    Console.WriteLine("==========================");
}
class Barang
{
    public string Kode {get; set;} = "";
    public string Nama {get; set;} = "";
    public string Kategori {get; set;} = "";
    public int Harga{get; set;}
    public int Stock{get; set;}
}