class Barang
{
    public string Kode {get; private set;}
    public string Nama {get; private set;}

    private int harga;
    private int stock;

    public int Harga
    {
        get
        {
            return harga;
        }
        set
        {
            if(value >= 0)
            {
                harga = value;
            }
        }
    }
    public int Stock
    {
        get
        {
            return stock;
        }
        set
        {
            if(value >= 0)
            {
                stock = value;
            }
        }
    }

    public Barang(string kode, string nama, int harga, int stock)
    {
        Kode = kode;
        Nama = nama;
        Harga = harga;
        Stock = stock;
    }

    public void TampilkanData()
    {
        Console.WriteLine($"Kode    :{Kode}");
        Console.WriteLine($"Nama    :{Nama}");
        Console.WriteLine($"Harga    :{Harga}");
        Console.WriteLine($"Stock    :{Stock}");
    }
}

class program
{
    static void Main()
    {
        Barang barang = new Barang("BRG001", "Laptop", 750000, 10);

        barang.TampilkanData();

        barang.Harga = 8000000;

        Console.WriteLine("Setelah mencoba mengubah harga:");
        barang.TampilkanData();
    }
}