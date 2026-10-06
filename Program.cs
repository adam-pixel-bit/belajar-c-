Console.WriteLine("===== INPUT UMUT =====");

try
{
    Console.Write("Masukkan umur:");
    int umur = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine($"Umur kamu: {umur}");
} catch
{
    Console.WriteLine("input harus berupa angka.");
}

Console.WriteLine("========================================");
Barang barang = new Barang();

Console.Write("Masukkan kode barang:");
barang.Kode = Console.ReadLine() ?? "";

Console.Write("Mauskkan nama barang:");
barang.Nama = Console.ReadLine() ?? "";

try {
    Console.Write("Masukkan harga barang:");
    barang.Harga = Convert.ToInt32(Console.ReadLine());

    Console.Write("Masukkan stock barang:");
    barang.Stock = Convert.ToInt32(Console.ReadLine());
} catch
{
    Console.WriteLine("Harga dan stock harus berupa angka.");
}

Console.WriteLine($"Kode    :{barang.Kode}");
Console.WriteLine($"Nama    :{barang.Nama}");
Console.WriteLine($"Harga   :{barang.Harga}");
Console.WriteLine($"Stock   :{barang.Stock}");

Console.WriteLine("========================================");

Console.WriteLine("===== DATA BARANG =====");
try
{
    Console.Write("Masukkan Harga barang:");
    int harga2 = Convert.ToInt32(Console.ReadLine());

    if( harga2 < 0)
    {
        Console.WriteLine("Harga tidak boleh negatif");
    } else
    {
        Console.Write("Masukkan Stock barang:");
        int stock2 = Convert.ToInt32(Console.ReadLine());

        if( stock2 < 0)
        {
            Console.WriteLine("Harga tidak boleh negatif");
        } else
        {
            Console.WriteLine("===== DATA BERHASIL =====");
            Console.WriteLine($"Harga: {harga2}");
            Console.WriteLine($"Stock: {stock2}");
        }
    }
} catch (FormatException)
{
    Console.WriteLine("Harga dan stock harus berupa angka");
}

class Barang
{
    public string Kode {get; set;} = "";
    public string Nama {get; set;} = "";
    public int Harga {get; set;}
    public int Stock {get; set;}
}

