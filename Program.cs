Barang barang1 = new Barang();
barang1.kode = "YU78";
barang1.nama = "Buku";
barang1.harga = 65000;
barang1.stock = 12;

Barang barang2 = new Barang();
barang2.kode = "SD12";
barang2.nama = "MOUSE";
barang2.harga = 140000;
barang2.stock = 7;

Barang barang3 = new Barang();
barang3.kode = "AW12";
barang3.nama = "KEYBOARD";
barang3.harga = 500000;
barang3.stock = 2;

Barang barang4 = new Barang();
barang4.kode = "KJ71";
barang4.nama = "PORT";
barang4.harga = 75000;
barang4.stock = 5;

void tampilkanproduk(Barang barang){
    Console.WriteLine("");
    Console.WriteLine("Kode: " + barang.kode);
    Console.WriteLine("Nama: " + barang.nama);
    Console.WriteLine("Harga: " +  barang.harga);
    Console.WriteLine("Stock: " + barang.stock);
}

tampilkanproduk(barang1);
tampilkanproduk(barang2);
tampilkanproduk(barang3);
tampilkanproduk(barang4);

class Barang
{
    public string kode {get; set;} = "";
    public string nama {get; set;} = "";
    public int harga {get; set;} 
    public int stock {get; set;}
}
