class Barang
{
    public string Kode {get; set;} = "";
    public string Nama {get; set;} = "";
    public int Harga {get; set;}
    public int Stock {get; set;}
}

class program
{
    static bool HargaValid(int harga)
    {
        return harga >= 0;
    }

    static bool StockValid(int stock)
    {
        return stock >= 0;
    }
    static void TambahBarang(List<Barang> daftarbarang)
    {
        Barang barang = new Barang();

        Console.Write("Masukkan kode barang:");
        barang.Kode = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(barang.Kode))
        {
            Console.WriteLine("Kode barang tidak boleh kosong.");
            return;
        }
    }
}