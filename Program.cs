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

int HitungDiskon(int nilai)
{
    if(nilai >= 50000)
    {
        return nilai * 10 / 100;
    } else
    {
        return 0;
    }
}

void tampilkanstruk(string nama, int harga, int jumlah, int total, int diskon, int bayar)
{
    Console.Write("");
    Console.WriteLine("======= STUK BELANJA =======");
    Console.WriteLine("Nama Barang: " + nama);
    Console.WriteLine("Harga Barang: " + harga);
    Console.WriteLine("Jumlah beli: " + jumlah);
    Console.WriteLine("Total Harga: " + total);
    Console.WriteLine("Total Diskon: " + diskon);
    Console.WriteLine("Total Bayar: " + bayar);
}

if(hargavalid(hargabarang) && jumlahbarangvalid(jumlahbarang))
{
    int totalharga = hitungtotal(hargabarang, jumlahbarang);
    int diskon = HitungDiskon(totalharga);
    int totalbayar = totalharga - diskon;
    tampilkanstruk(namabarang, hargabarang, jumlahbarang, totalharga, diskon, totalbayar);

} else
{
    Console.WriteLine("harga dan jumlah beli harus lebih dari 0");
}

Console.WriteLine("===============================================");
