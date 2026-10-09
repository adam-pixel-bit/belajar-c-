class Barang
{
    public string Kode {get; set;} = "";
    public string Nama {get; set;} = "";
    public int Harga {get; set;}
    public int Stock {get; set;}
}

class Program
{
    static bool HargaValid(int Harga)
    {
        return Harga >= 0 ;
    }

    static bool StockValid(int Stock)
    {
        return Stock >= 0 ;
    }

    static void Main()
    {
        Barang barang = new Barang();

        Console.WriteLine("===== TAMBAH BARANG =====");
        
        Console.Write("Masukkan kode barang:");
        barang.Kode = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(barang.Kode))
        {
            Console.WriteLine("Kode barang tidak boleh kosong.");
            return;
        }
        
        Console.Write("Masukkan nama barang:");
        barang.Nama = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(barang.Nama))
        {
            Console.WriteLine("Nama barang tidak boleh kosong.");
            return;
        }

        Console.Write("Masukkan harga barang:");
        if(!int.TryParse(Console.ReadLine(), out int harga))
        {
            Console.WriteLine("Harga harus berupa angka.");
            return;
        }
        if (!HargaValid(harga))
        {
            Console.WriteLine("Harga tidak boleh negatif.");
            return;
        }

        Console.Write("Masukkan Stock barang:");
        if(!int.TryParse(Console.ReadLine(), out int stock))
        {
            Console.WriteLine("Stock harus berupa angka.");
            return;
        }
        if (!StockValid(stock))
        {
            Console.WriteLine("Stock tidak boleh negatif.");
            return;
        }
        
        barang.Harga = harga;
        barang.Stock = stock;

        Console.WriteLine();
        Console.WriteLine("===== DATA BARANG BERHASIL DITAMBAHKAN =====");
        Console.WriteLine("Kode  : " + barang.Kode);
        Console.WriteLine("Nama  : " + barang.Nama);
        Console.WriteLine("Harga : " + barang.Harga);
        Console.WriteLine("Stock : " + barang.Stock);
    }
}