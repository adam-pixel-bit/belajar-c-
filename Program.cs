void Sapa()
{
    Console.WriteLine("Halo, selamat belajar C#!");
}

Sapa();
Sapa();
Sapa();
Sapa();

Console.WriteLine("===============================================");

Console.Write("Masukkan Nama Barang: ");
string namabarang = Console.ReadLine();

Console.Write("Masukkan Harga Barang: ");
int hargabarang = Convert.ToInt32(Console.ReadLine());

Console.Write("Masukkan Jumlah Barang: ");
int jumlahbarang = Convert.ToInt32(Console.ReadLine());

bool hargavalid(int harga)
{
    return harga > 0;
}

bool jumlahbarangvalid(int harga)
{
   return harga > 0;
}

int hitungtotal(int a, int b)
{
    return a * b;
}

void tampilkanstruk(string nama, int harga, int jumlah, int total)
{
    Console.Write("");
    Console.WriteLine("======= STUK BELANJA =======");
    Console.WriteLine("Nama Barang: " + nama);
    Console.WriteLine("Harga Barang: " + harga);
    Console.WriteLine("Jumlah beli: " + jumlah);
    Console.WriteLine("Total Harga: " + total);
}

if(hargavalid(hargabarang) && jumlahbarangvalid(jumlahbarang))
{
    int totalharga = hitungtotal(hargabarang, jumlahbarang);
    tampilkanstruk(namabarang, hargabarang, jumlahbarang, totalharga);

} else
{
    Console.WriteLine("harga dan jumlah beli harus lebih dari 0");
}

Console.WriteLine("===============================================");
