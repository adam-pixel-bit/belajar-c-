List<Barang> daftarbarang = new List<Barang>();

bool program =  true;

while (Program)
{
    Console.WriteLine("===== MENU DAFTAR BARANG =====");
    Console.WriteLine("1. Tambah barang");
    Console.WriteLine("2. Lihat daftar barang");
    Console.WriteLine("3. Cari barang");
    Console.WriteLine("4. Edit barang");
    Console.WriteLine("5. Hapus barang");
    Console.WriteLine("0. Keluar");

    Console.Write("Pilih Menu: ");
    string pilihan = Console.ReadLine() ?? "";

    switch(pilihan)
    {
        case "1":
        break;

        case "2":
        break;

        case "3":
        break;

        case "4":
        break;

        case "5":
        break;

        case "0":
        Console.WriteLine("Program selesai.");
        program = false;
        break;

        default: 
        Console.WriteLine("Pilihan tidak tersedia.");
    }
}

class Barang
{
    public string Kode {get; set;} = "";
    public string Nama {get; set;} = "";
    public int Harga {get; set;}
    public int Stock {get; set;}
}