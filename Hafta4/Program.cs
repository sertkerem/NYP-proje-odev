using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine("Bildirim: " + mesaj);
    }
}

interface IKayitServisi
{
    void KayitEkle(string mesaj);
    IReadOnlyList<string> KayitlariOku();
}

class DosyaKayitServisi : IKayitServisi
{
    private readonly string dosyaYolu;

    public DosyaKayitServisi(string dosyaYolu)
    {
        this.dosyaYolu = dosyaYolu;
    }

    public void KayitEkle(string mesaj)
    {
        string satir = $"{DateTime.Now:dd.MM.yyyy HH:mm:ss} - {mesaj}";
        try
        {
            File.AppendAllText(dosyaYolu, satir + Environment.NewLine, Encoding.UTF8);
        }
        catch (Exception)
        {
            Console.WriteLine("Kayıt dosyaya yazılamadı.");
        }
    }

    public IReadOnlyList<string> KayitlariOku()
    {
        if (!File.Exists(dosyaYolu))
            return new List<string>();

        try
        {
            return File.ReadAllLines(dosyaYolu, Encoding.UTF8);
        }
        catch (Exception)
        {
            Console.WriteLine("Kayıt dosyası okunamadı.");
            return new List<string>();
        }
    }
}

interface IAyarlanabilir
{
    string AyarAdi { get; }
    string AyarAraligi { get; }
    bool Ayarla(int deger);
}

abstract class Cihaz
{
    public int Kimlik { get; private set; }
    public string Ad { get; private set; }
    public bool AcikMi { get; private set; }

    public abstract string Tur { get; }

    protected Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public void Ac()
    {
        AcikMi = true;
    }

    public void Kapat()
    {
        AcikMi = false;
    }

    protected virtual string EkBilgi()
    {
        return "";
    }

    public string Bilgi()
    {
        string durum = AcikMi ? "Açık" : "Kapalı";
        string ek = EkBilgi();
        if (ek == "")
            return $"{Kimlik} - {Ad} - {Tur} - {durum}";
        return $"{Kimlik} - {Ad} - {Tur} - {durum} - {ek}";
    }
}

class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; private set; }

    public override string Tur => "Lamba";
    public string AyarAdi => "Parlaklık";
    public string AyarAraligi => "1-100";

    public Lamba(int kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik = 50;
    }

    public bool Ayarla(int deger)
    {
        if (deger < 1 || deger > 100)
            return false;

        Parlaklik = deger;
        return true;
    }

    protected override string EkBilgi()
    {
        return $"Parlaklık: %{Parlaklik}";
    }
}

class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik { get; private set; }

    public override string Tur => "Klima";
    public string AyarAdi => "Hedef sıcaklık";
    public string AyarAraligi => "16-30 derece";

    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public bool Ayarla(int deger)
    {
        if (deger < 16 || deger > 30)
            return false;

        HedefSicaklik = deger;
        return true;
    }

    protected override string EkBilgi()
    {
        return $"Hedef sıcaklık: {HedefSicaklik} derece";
    }
}

class GuvenlikSistemi : Cihaz
{
    public override string Tur => "GuvenlikSistemi";

    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
    {
    }
}

class CihazYoneticisi
{
    private readonly List<Cihaz> cihazlar = new List<Cihaz>();
    private readonly IBildirimServisi bildirimServisi;
    private readonly IKayitServisi kayitServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi, IKayitServisi kayitServisi)
    {
        this.bildirimServisi = bildirimServisi;
        this.kayitServisi = kayitServisi;
    }

    private void IslemYapildi(string mesaj)
    {
        bildirimServisi.BildirimGonder(mesaj);
        kayitServisi.KayitEkle(mesaj);
    }

    public bool CihazEkle(Cihaz cihaz, out string hata)
    {
        if (CihazBul(cihaz.Kimlik) != null)
        {
            hata = "Bu kimlik zaten var.";
            return false;
        }

        cihazlar.Add(cihaz);
        hata = null;
        IslemYapildi(cihaz.Ad + " eklendi.");
        return true;
    }

    public Cihaz CihazBul(int kimlik)
    {
        foreach (Cihaz c in cihazlar)
        {
            if (c.Kimlik == kimlik)
                return c;
        }
        return null;
    }

    public IReadOnlyList<Cihaz> CihazlariListele()
    {
        return cihazlar.AsReadOnly();
    }

    public bool CihazAc(int kimlik, out string hata)
    {
        Cihaz c = CihazBul(kimlik);
        if (c == null)
        {
            hata = "Cihaz bulunamadı.";
            return false;
        }
        if (c.AcikMi)
        {
            hata = c.Ad + " zaten açık, tekrar açılamaz.";
            return false;
        }

        c.Ac();
        hata = null;
        IslemYapildi(c.Ad + " açıldı.");
        return true;
    }

    public bool CihazKapat(int kimlik, out string hata)
    {
        Cihaz c = CihazBul(kimlik);
        if (c == null)
        {
            hata = "Cihaz bulunamadı.";
            return false;
        }
        if (!c.AcikMi)
        {
            hata = c.Ad + " zaten kapalı.";
            return false;
        }

        c.Kapat();
        hata = null;
        IslemYapildi(c.Ad + " kapandı.");
        return true;
    }

    public bool AyarlanabilirCihazGetir(int kimlik, out IAyarlanabilir ayarlanabilir, out string hata)
    {
        ayarlanabilir = null;

        Cihaz c = CihazBul(kimlik);
        if (c == null)
        {
            hata = "Cihaz bulunamadı.";
            return false;
        }

        ayarlanabilir = c as IAyarlanabilir;
        if (ayarlanabilir == null)
        {
            hata = c.Ad + " ayarlanabilir bir cihaz değil.";
            return false;
        }

        if (!c.AcikMi)
        {
            ayarlanabilir = null;
            hata = c.Ad + " kapalı. Önce cihazı açın.";
            return false;
        }

        hata = null;
        return true;
    }

    public bool CihazAyarla(int kimlik, int deger, out string hata)
    {
        IAyarlanabilir ayarlanabilir;
        if (!AyarlanabilirCihazGetir(kimlik, out ayarlanabilir, out hata))
            return false;

        if (!ayarlanabilir.Ayarla(deger))
        {
            hata = $"Geçersiz değer. {ayarlanabilir.AyarAdi} değiştirilmedi.";
            return false;
        }

        Cihaz c = CihazBul(kimlik);
        IslemYapildi($"{c.Ad}: {ayarlanabilir.AyarAdi} {deger} olarak ayarlandı.");
        return true;
    }

    public void SenaryoCalistir(ISenaryo senaryo)
    {
        senaryo.Calistir(this);
        IslemYapildi(senaryo.Ad + " senaryosu çalıştırıldı.");
    }
}

interface ISenaryo
{
    string Ad { get; }
    void Calistir(CihazYoneticisi yonetici);
}

class EvdenCikisSenaryosu : ISenaryo
{
    public string Ad => "Evden Çıkış";

    public void Calistir(CihazYoneticisi yonetici)
    {
        string hata;
        foreach (Cihaz c in yonetici.CihazlariListele())
        {
            if ((c is Lamba || c is Klima) && c.AcikMi)
                yonetici.CihazKapat(c.Kimlik, out hata);
            else if (c is GuvenlikSistemi && !c.AcikMi)
                yonetici.CihazAc(c.Kimlik, out hata);
        }
    }
}

class GeceSenaryosu : ISenaryo
{
    private const int GeceSicakligi = 24;

    public string Ad => "Gece";

    public void Calistir(CihazYoneticisi yonetici)
    {
        string hata;
        foreach (Cihaz c in yonetici.CihazlariListele())
        {
            if (c is Lamba && c.AcikMi)
            {
                yonetici.CihazKapat(c.Kimlik, out hata);
            }
            else if (c is Klima klima)
            {
                if (!klima.AcikMi)
                    yonetici.CihazAc(klima.Kimlik, out hata);
                if (klima.HedefSicaklik != GeceSicakligi)
                    yonetici.CihazAyarla(klima.Kimlik, GeceSicakligi, out hata);
            }
            else if (c is GuvenlikSistemi && !c.AcikMi)
            {
                yonetici.CihazAc(c.Kimlik, out hata);
            }
        }
    }
}

class Program
{
    static CihazYoneticisi yonetici;
    static IKayitServisi kayitServisi;
    static List<ISenaryo> senaryolar;

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        kayitServisi = new DosyaKayitServisi("islem_gecmisi.txt");
        yonetici = new CihazYoneticisi(bildirimServisi, kayitServisi);

        senaryolar = new List<ISenaryo>
        {
            new EvdenCikisSenaryosu(),
            new GeceSenaryosu()
        };

        string hata;
        yonetici.CihazEkle(new Lamba(1, "Salon Lambası"), out hata);
        yonetici.CihazEkle(new Klima(2, "Klima"), out hata);
        yonetici.CihazEkle(new GuvenlikSistemi(3, "Alarm"), out hata);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Cihazlari Listele");
            Console.WriteLine("2 - Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Ac");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("6 - Senaryo Calistir");
            Console.WriteLine("7 - Islem Gecmisini Goster");
            Console.WriteLine("0 - Cikis");
            Console.Write("Seçim: ");
            string secim = Console.ReadLine();

            if (secim == null || secim == "0")
                break;
            else if (secim == "1")
                Listele();
            else if (secim == "2")
                Ekle();
            else if (secim == "3")
                Ac();
            else if (secim == "4")
                Kapat();
            else if (secim == "5")
                Ayarla();
            else if (secim == "6")
                SenaryoSec();
            else if (secim == "7")
                GecmisiGoster();
            else
                Console.WriteLine("Geçersiz seçim.");
        }
    }

    static void Listele()
    {
        if (yonetici.CihazlariListele().Count == 0)
        {
            Console.WriteLine("Kayıtlı cihaz yok.");
            return;
        }

        foreach (Cihaz c in yonetici.CihazlariListele())
            Console.WriteLine(c.Bilgi());
    }

    static void Ekle()
    {
        int kimlik = SayiOku("Kimlik: ");
        if (yonetici.CihazBul(kimlik) != null)
        {
            Console.WriteLine("Bu kimlik zaten var.");
            return;
        }

        Console.Write("Ad: ");
        string ad = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(ad))
        {
            Console.WriteLine("Ad boş bırakılamaz.");
            return;
        }

        int tur = SayiOku("Tür (1-Lamba 2-Klima 3-GuvenlikSistemi): ");

        Cihaz yeni;
        if (tur == 1)
            yeni = new Lamba(kimlik, ad);
        else if (tur == 2)
            yeni = new Klima(kimlik, ad);
        else if (tur == 3)
            yeni = new GuvenlikSistemi(kimlik, ad);
        else
        {
            Console.WriteLine("Geçersiz tür.");
            return;
        }

        string hata;
        if (!yonetici.CihazEkle(yeni, out hata))
            Console.WriteLine(hata);
    }

    static void Ac()
    {
        string hata;
        if (!yonetici.CihazAc(SayiOku("Kimlik: "), out hata))
            Console.WriteLine(hata);
    }

    static void Kapat()
    {
        string hata;
        if (!yonetici.CihazKapat(SayiOku("Kimlik: "), out hata))
            Console.WriteLine(hata);
    }

    static void Ayarla()
    {
        int kimlik = SayiOku("Kimlik: ");

        IAyarlanabilir ayarlanabilir;
        string hata;
        if (!yonetici.AyarlanabilirCihazGetir(kimlik, out ayarlanabilir, out hata))
        {
            Console.WriteLine(hata);
            return;
        }

        int deger = SayiOku($"{ayarlanabilir.AyarAdi} ({ayarlanabilir.AyarAraligi}): ");
        if (!yonetici.CihazAyarla(kimlik, deger, out hata))
            Console.WriteLine(hata);
    }

    static void SenaryoSec()
    {
        for (int i = 0; i < senaryolar.Count; i++)
            Console.WriteLine($"{i + 1} - {senaryolar[i].Ad}");

        int secim = SayiOku("Senaryo: ");
        if (secim < 1 || secim > senaryolar.Count)
        {
            Console.WriteLine("Geçersiz senaryo seçimi.");
            return;
        }

        yonetici.SenaryoCalistir(senaryolar[secim - 1]);
    }

    static void GecmisiGoster()
    {
        IReadOnlyList<string> kayitlar = kayitServisi.KayitlariOku();
        if (kayitlar.Count == 0)
        {
            Console.WriteLine("Henüz kayıt bulunmuyor.");
            return;
        }

        foreach (string kayit in kayitlar)
            Console.WriteLine(kayit);
    }

    static int SayiOku(string mesaj)
    {
        int sayi;
        Console.Write(mesaj);
        while (!int.TryParse(Console.ReadLine(), out sayi))
            Console.Write("Sayı girin: ");
        return sayi;
    }
}
