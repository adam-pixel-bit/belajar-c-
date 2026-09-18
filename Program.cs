Console.Write("Masukkan nilai: ");
int nilai = Convert.ToInt32(Console.ReadLine());

if ( nilai >= 75) {
    Console.WriteLine("Kamu Lulus.");
} else {
    Console.WriteLine("Kamu Belum Lulus.");
}

Console.Write("===============================================");

int totalBelanja = 0;

Console.Write("Mau Memasukkan Berapa Barang? ");
int jumlahbarang = Convert.ToInt32(Console.ReadLine());

for ( int i = 1 ; i <= jumlahbarang ; i++)
{
    Console.WriteLine("");
    Console.WriteLine("Barang ke " + i);
    
    Console.Write("Masukkan Nama Barang: ");
    string namabarang  = Console.ReadLine();

    Console.Write("Masukkan Harga Barang: ");
    int hargabarang = Convert.ToInt32(Console.ReadLine());

    Console.Write("Masukkan jumlah Barang: ");
    int jumlahbelibarang = Convert.ToInt32(Console.ReadLine());

    int totalharga = hargabarang * jumlahbelibarang;
    totalBelanja = totalBelanja + totalharga;

    Console.WriteLine("Total" + namabarang + ":" + totalharga);
}

Console.WriteLine("");
Console.WriteLine("====== TOTAL BELANJA ======");
Console.WriteLine("Total harga: " + totalBelanja);