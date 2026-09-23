/*string nama = "adam";
string kelas = "11";
string target = "bisa membuat CRUD";

Console.WriteLine($"Nama: {nama}");
Console.WriteLine($"kelas: {kelas}");
Console.WriteLine($"Target: {target}");
Console.Write("====================================");

Console.Write("Masukkan nama barang:");
string NamaBarang = Console.ReadLine();

Console.Write("Masukkan harga:");
int HargaBarang = Convert.ToInt32(Console.ReadLine());

Console.Write("Masukkan jumlah beli:");
int JumlahBarang = Convert.ToInt32(Console.ReadLine());

int total = HargaBarang * JumlahBarang;

Console.WriteLine("");
Console.WriteLine($"Nama Barang: {NamaBarang}");
Console.WriteLine($"Total Harga: {total}");
Console.Write("===================================="); 

Console.Write("Masukkan nama barang:");
string NamaBarang = Console.ReadLine();

Console.Write("Masukkan harga:");
int HargaBarang = Convert.ToInt32(Console.ReadLine());

Console.Write("Masukkan jumlah beli:");
int JumlahBarang = Convert.ToInt32(Console.ReadLine());


if( HargaBarang <= 0)
{
    Console.Write("Harga harus lebih dari 0.");
} else if ( JumlahBarang <= 0)
{
    Console.Write("Jumlah beli harus lebih dari 0.");
} else
{
    int totalharga = HargaBarang * JumlahBarang;
    Console.WriteLine($"Nama Barang: {NamaBarang}");
    Console.WriteLine($"Total Harga: {totalharga}");
}
Console.Write("====================================");

Console.Write("Masukkan Nama Barang: ");
string NamaBarang = Console.ReadLine() ?? "";

Console.Write("Masukkan harga Barang: ");
int HargaBarang = Convert.ToInt32(Console.ReadLine());

Console.Write("Masukkan jumlah Barang: ");
int JumlahBarang = Convert.ToInt32(Console.ReadLine());

if( HargaBarang <= 0)
{
    Console.Write("Harga harus lebih dari 0.");
} else if ( JumlahBarang <=0 )
{
    Console.Write("Jumlah beli harus lebih dari 0.");
} else
{
    int jumlahharga = JumlahBarang * HargaBarang;
    int diskon = 0;
    if (jumlahharga >= 50000)
    {
        diskon = jumlahharga * 10/100 ;
    }
    int totalbayar = jumlahharga - diskon ;

    Console.WriteLine("");
    Console.WriteLine($"Nama Barang: {NamaBarang}");
    Console.WriteLine($"harga Barang: {jumlahharga}");
    Console.WriteLine($"Diskon: {diskon}");
    Console.WriteLine($"Total bayar: {totalbayar}");
}
Console.Write("===================================="); 

Console.Write("Masukkan nama barang: ");
string NamaBarang = Console.ReadLine() ?? "";

Console.Write("Masukkan harga barang: ");
int hargabarang = Convert.ToInt32(Console.ReadLine());

Console.Write("Masukkan stock barang: ");
int jumlahbarang = Convert.ToInt32(Console.ReadLine());

if(hargavalid(hargabarang) && jumlahvalid(jumlahbarang))
{
    int totalharga = hitungtotal(hargabarang, jumlahbarang);
    int totaldiskon = hitungdiskon(totalharga);
    int totalbayar = totalharga - totaldiskon;

    tampilkanstruk(NamaBarang, hargabarang, jumlahbarang, totalharga, totaldiskon, totalbayar);
} else
{
    Console.WriteLine("Harga dan jumlah beli harus lebih dari 0.");
}

bool hargavalid (int harga)
{
    return harga > 0;
}

bool jumlahvalid (int stock)
{
    return stock > 0;
}

int hitungtotal(int a, int b)
{
    return a * b;
}

int hitungdiskon(int a)
{
    if( a >= 50000)
    {
        return a * 10/100;
    }

    return 0;
}

void tampilkanstruk (string nama, int harga,int jumlah, int totalharga, int diskon, int totalbayar)
{
    Console.WriteLine();
    Console.WriteLine("====== STRUK BELANJA ======");
    Console.WriteLine($"Nama barang: {nama}");
    Console.WriteLine($"Harga barang: {harga}");
    Console.WriteLine($"Jumlah barang: {jumlah}");
    Console.WriteLine($"Total harga: {totalharga}");
    Console.WriteLine($"Diskon: {diskon}");
    Console.WriteLine($"Total bayar: {totalbayar}");
}
Console.Write("===================================="); */

List<Barang> daftarbarang = new List<Barang>();

Console.Write("Masukkan Jumlah Barang: ");
int jumlahbarang = Convert.ToInt32(Console.ReadLine());

for(int i = 1; i <= jumlahbarang ; i++)
{
    Console.WriteLine();
    Console.WriteLine($"====== INPUTAN BARANG KE-{i} ======");
    
    Console.Write("Masukkan Kode Barang: ");
    string kodebarang = Console.ReadLine();

    Console.Write("Masukkan Nama Barang: ");
    string namabarang = Console.ReadLine();

    Console.Write("Masukkan Harga Barang: ");
    int hargabarang = Convert.ToInt32(Console.ReadLine());

    Console.Write("Masukkan Stock Barang: ");
    int stockbarang = Convert.ToInt32(Console.ReadLine());

    Barang barangbaru = new Barang();

    barangbaru.Kode = kodebarang;
    barangbaru.Nama = namabarang;
    barangbaru.Harga = hargabarang;
    barangbaru.Stock = stockbarang;

    daftarbarang.Add(barangbaru);

    Console.WriteLine("Barang Berhasil Ditambahkan");
}

Console.WriteLine();
Console.WriteLine("===== DAFTAR BARANG =====");

foreach (Barang barang in daftarbarang)
{
    Console.WriteLine(
        barang.Kode + " | " + barang.Nama + " | " + barang.Harga + " | " + barang.Harga
    );
}
class Barang
{
    public string Kode {get; set;} = "";
    public string Nama {get; set;} = "";
    public int Harga {get; set;}
    public int Stock {get; set;}
}