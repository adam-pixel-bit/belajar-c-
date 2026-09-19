List <Barang> daftarbarang = new List<Barang>();

Barang barang1 = new Barang();
barang1.kode = "YW612";
barang1.nama = "Buku";
barang1.harga = 65000;
barang1.stock = 4;

Barang barang2 = new Barang();
barang2.kode = "WE213";
barang2.nama = "Pulpen";
barang2.harga = 5000;
barang2.stock = 10;

Barang barang3 = new Barang();
barang3.kode = "OE821";
barang3.nama = "Tipe-X";
barang3.harga = 17000;
barang3.stock = 7;

Barang barang4 = new Barang();
barang4.kode = "QW456";
barang4.nama = "Note book";
barang4.harga = 25000;
barang4.stock = 3;

daftarbarang.Add(barang1);
daftarbarang.Add(barang2);
daftarbarang.Add(barang3);
daftarbarang.Add(barang4);

foreach (Barang barang in daftarbarang)
{
    Console.WriteLine("");
    Console.WriteLine("Kode: " + barang.kode);
    Console.WriteLine("Nama: " + barang.nama);
    Console.WriteLine("Harga: " + barang.harga);
    Console.WriteLine("Stock: " + barang.stock);
}

class Barang
{
    public string kode {get; set;} = "";
    public string nama {get; set;} = "";
    public int harga {get; set;}
    public int stock {get; set;}
}