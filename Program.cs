Barang barang = new Barang();

Console.WriteLine("===== TAMBAH BARANG =====");

Console.Write("kode     :");
barang.Kode = Console.ReadLine() ?? "";

if( barang.Kode == "")
{
    Console.WriteLine("Kode tidak boleh kosong.");
}
else
{
    Console.Write("Nama     :");
    barang.Nama = Console.ReadLine() ?? "";

    if(barang.Nama == "")
    {
        Console.WriteLine("Nama tidak boleh kosong.");
    }else
    {
        Console.Write("Harga     :");
        if(int.TryParse(Console.ReadLine(), out int harga))
        {
            if( harga < 0)
            {
                Console.WriteLine("Harga tidak boleh negatif.");
            } else
            {
                barang.Harga = harga;
                Console.Write("Stock     :");
                if(int.TryParse(Console.ReadLine(),out int stock))
                {
                    if(stock < 0)
                    {
                      Console.WriteLine("Stock tidak boleh negatif.");  
                    } else
                    {
                        barang.Stock = stock;
                        Console.WriteLine();
                        Console.WriteLine("===== DATA BARANG =====");
                        Console.WriteLine("Kode  : " + barang.Kode);
                        Console.WriteLine("Nama  : " + barang.Nama);
                        Console.WriteLine("Harga : " + barang.Harga);
                        Console.WriteLine("Stock : " + barang.Stock);                        
                    }
                } else
                {
                    Console.WriteLine("Stock harus berupa angka");
                }
            }
        } else
        {
            Console.WriteLine("Harga harus berupa angka");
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