void HapusBarang(List<Barang> daftarBarang)
{
    Console.WriteLine();
    Console.WriteLine("===== HAPUS BARANG =====");

    Console.Write("Masukkan kode barang yang ingin dihapus: ");
    string kodeCari = Console.ReadLine() ?? "";

    bool ditemukan = false;

    for (int i = 0; i < daftarBarang.Count; i++)
    {
        if (daftarBarang[i].Kode.ToLower() == kodeCari.ToLower())
        {
            Console.WriteLine("Data yang akan dihapus:");
            Console.WriteLine(
                daftarBarang[i].Kode + " | " +
                daftarBarang[i].Nama + " | " +
                daftarBarang[i].Harga + " | " +
                daftarBarang[i].Stok
            );

            Console.Write("Yakin ingin menghapus? (y/n): ");
            string konfirmasi = Console.ReadLine() ?? "";

            if (konfirmasi.ToLower() == "y")
            {
                daftarBarang.RemoveAt(i);
                Console.WriteLine("Barang berhasil dihapus.");
            }
            else
            {
                Console.WriteLine("Hapus barang dibatalkan.");
            }

            ditemukan = true;
            break;
        }
    }

    if (ditemukan == false)
    {
        Console.WriteLine("Kode barang tidak ditemukan.");
    }
}