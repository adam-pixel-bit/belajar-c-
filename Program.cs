Console.Write("Masukkan Nama Barang: ");
string nama_barang = Console.ReadLine();

Console.Write("Masukkan Harga Barang: ");
int harga_barang = Convert.ToInt32(Console.ReadLine());

Console.Write("Masukkan jumlah Produk: ");
int jumlah_beli = Convert.ToInt32(Console.ReadLine());

int total_harga = harga_barang * jumlah_beli;

Console.WriteLine("");
Console.WriteLine("===== STRUK BELANJA =====");
Console.WriteLine("Nama Barang: " + nama_barang);
Console.WriteLine("Harga Barang: " + harga_barang);
Console.WriteLine("Jumlah Beli: " + jumlah_beli);
Console.WriteLine("Total Harga: " + total_harga);



Console.Write("Masukkan Panjang: ");
int panjang = Convert.ToInt32(Console.ReadLine());

Console.Write("Masukkan Lebar: ");
int lebar = Convert.ToInt32(Console.ReadLine());

int hasil = panjang * lebar; 

Console.Write("Luas persegi panjang adalah: "  + hasil);