//Winata Pandhu Sinatriyo_2096_D_UTSPBO_D
using System;
using System.Data.SqlTypes;
using System.Threading.Channels;

abstract class PesananMakanan
{
    private string namaPemesan {  get; set; }
    private string nomorMeja {  get; set; }
    private string menuUtama {  get; set; }
    public RiwayatPesanan RiwayatPesanan;

    public PesananMakanan(string namaPe, string nomorMe, string menuUta, RiwayatPesanan riwayatPesanan)
    {
        namaPemesan = namaPe;
        nomorMeja = nomorMe;
        menuUtama = menuUta;
        RiwayatPesanan = riwayatPesanan;
    }

    public void tampilInfo()
    {
        Console.WriteLine($"Pemesan : {namaPemesan} | Meja : {nomorMeja} | Menu : {menuUtama}");
    }

    public abstract void hitungTotalBill();
}

class PaketHemat : PesananMakanan
{
    public int hargaPerPorsi;

    public PaketHemat(int harga, string namaPe, string nomorMe, string menuUta, RiwayatPesanan riwayatPesanan) : base (namaPe, nomorMe, menuUta, riwayatPesanan)
    {
        hargaPerPorsi = harga;
    }

    public override void hitungTotalBill()
    {
        int totalpaket = RiwayatPesanan.jumlahPorsi * hargaPerPorsi;
        Console.WriteLine($"Total Bill : {totalpaket}");
    }
}

class PaketPrasmanan : PesananMakanan
{
    public int hargaPerPorsi;
    public int biayaService;

    public PaketPrasmanan(int harga, int biaya, string namaPe, string nomorMe, string menuUta, RiwayatPesanan riwayatPesanan) : base(namaPe, nomorMe, menuUta, riwayatPesanan)
    {
        hargaPerPorsi = harga;
        biayaService = biaya;
    }

    public override void hitungTotalBill()
    {
        int total = (RiwayatPesanan.jumlahPorsi * hargaPerPorsi) + biayaService;
        Console.WriteLine($"Total Bill : {total}");
    }
}

class RiwayatPesanan
{
    public string kategoriPaket {  get; set; }
    public int jumlahPorsi { get; set; }
    public DateOnly tanggalPesan {  get; set; }

    public RiwayatPesanan(string kategori, int jumlah, DateOnly tanggal)
    {
        kategoriPaket = kategori;
        jumlahPorsi = jumlah;
        tanggalPesan = tanggal;
    }

    public void tambahPesanan()
    {

    }

    public void cetakRiwayat()
    {

    }
}

class program
{
    public void Main(string[] args)
    {
        PesananMakanan makanan = new PesananMakanan("adit", "fe", "Ayam", 5);
        PaketHemat pkt1 = new PaketHemat(5000, makanan, makanan, makanan, makanan);
        PaketPrasmanan pkt2 = new PaketPrasmanan(10000, 2000, makanan, makanan, makanan, makanan);

        makanan.tampilInfo();
        pkt1.hitungTotalBill();
        pkt2.hitungTotalBill();

    }
}