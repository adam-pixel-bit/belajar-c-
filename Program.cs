using System.Linq;

List<Barang> daftarbarang = new List<Barang>
{
    new Barang {Kode = "BRG001", Nama = "Buku", Harga = 8500},
    new Barang {Kode = "BRG002", Nama = "Pulpen", Harga = 5000},
    new Barang {Kode = "BRG003", Nama = "Tipe-X", Harga = 12000}
};

//FirstOrDefault
Barang? barangdicari = daftarbarang.FirstOrDefault(b => b.Kode == "BRG002");
if (barangdicari != null)
{
    Console.WriteLine(barangdicari.Nama);
} else
{
    Console.WriteLine("Barang tidak ditemukan");
}

//Where
var hasil = daftarbarang.Where(b => b.Harga > 5000);
foreach(var barang in hasil)
{
    Console.WriteLine(barang.Nama);
}

//Any
Console.Write("Masukkan kode: ");
string kodebaru = Console.ReadLine() ?? "";
bool cekkode = daftarbarang.Any(b => b.Kode.ToLower() == kodebaru.ToLower());
if (cekkode)
{
    Console.WriteLine("Kode sudah digunakan");
} else
{
    Console.WriteLine("Kode belum digunakan");
}

//OrderBy
var barangberurut = daftarbarang.OrderBy(b => b.Harga);
foreach (var barang in barangberurut)
{
    Console.WriteLine(barang.Nama + " - " + barang.Harga);
}

//OrderByDescending
var barangberbalik = daftarbarang.OrderByDescending(b => b.Harga);
foreach (var barang in barangberbalik)
{
    Console.WriteLine(barang.Nama + " - " + barang.Harga);
}

class Barang
{
    public string Kode {get; set;} = "";
    public string Nama {get; set;} = "";
    public int Harga {get; set;}
}