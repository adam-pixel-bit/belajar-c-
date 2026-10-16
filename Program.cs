List<Barang> daftarbarang = new List<Barang>();

Barang laptop = new Barang();
laptop.Nama = "laptop";
laptop.Harga = 15000000;
daftarbarang.Add(laptop);

Barang mouse = new Barang();
mouse.Nama = "mouse";
mouse.Harga = 200000;
daftarbarang.Add(mouse);

Barang keyboard = new Barang();
keyboard.Nama = "keyboard";
keyboard.Harga = 50000;
daftarbarang.Add(keyboard);

foreach(Barang barang in daftarbarang)
{
    Console.WriteLine("===============");
    Console.WriteLine(barang.Nama);
    Console.WriteLine(barang.Harga);
}

class Barang
{
    public string Nama = "";
    public int Harga;
}
