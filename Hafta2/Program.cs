using System;
using System.Collections.Generic;
using System.Text;

enum CihazTuru
{
    Lamba = 1,
    Klima,
    GuvenlikSistemi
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
    public CihazTuru Tur { get; private set; }
    public bool AcikMi { get; private set; }

    protected Cihaz(int kimlik, string ad, CihazTuru tur)
    {
        Kimlik = kimlik;
        Ad = ad;
        Tur = tur;
        AcikMi = false;
    }

    public void Ac()
    {
        AcikMi = true;
        Console.WriteLine(Ad + " açıldı.");
    }

    public void Kapat()
    {
        AcikMi = false;
        Console.WriteLine(Ad + " kapandı.");
    }

    public void BilgileriGoster()
    {
        string durum = AcikMi ? "Açık" : "Kapalı";
        Console.WriteLine($"{Kimlik} - {Ad} - {Tur} - {durum}");
    }
}

class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; private set; }
    public string AyarAdi => "Parlaklık";
    public string AyarAraligi => "1-100";

    public Lamba(int kimlik, string ad) : base(kimlik, ad, CihazTuru.Lamba)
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
}

class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik { get; private set; }
    public string AyarAdi => "Hedef sıcaklık";
    public string AyarAraligi => "16-30 °C";

    public Klima(int kimlik, string ad) : base(kimlik, ad, CihazTuru.Klima)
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
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad, CihazTuru.GuvenlikSistemi)
    {
    }
}

class Program
{
    static List<Cihaz> cihazlar = new List<Cihaz>();

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        cihazlar.Add(new Lamba(1, "Salon Lambası"));
        cihazlar.Add(new Klima(2, "Klima"));
        cihazlar.Add(new GuvenlikSistemi(3, "Alarm"));

        while (true)
        {
            Console.WriteLine("\n1-Listele 2-Ekle 3-Aç 4-Kapat 0-Çıkış");
            Console.Write("Seçim: ");
            string secim = Console.ReadLine();

            if (secim == "0")
                break;
            else if (secim == "1")
                Listele();
            else if (secim == "2")
                Ekle();
            else if (secim == "3" || secim == "4")
                AcKapat(secim == "3");
            else
                Console.WriteLine("Geçersiz seçim.");
        }
    }

    static void Listele()
    {
        foreach (Cihaz c in cihazlar)
            c.BilgileriGoster();
    }

    static void Ekle()
    {
        int kimlik = SayiOku("Kimlik: ");
        if (CihazBul(kimlik) != null)
        {
            Console.WriteLine("Bu kimlik zaten var.");
            return;
        }

        Console.Write("Ad: ");
        string ad = Console.ReadLine();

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

        cihazlar.Add(yeni);
        Console.WriteLine("Eklendi.");
    }

    static void AcKapat(bool ac)
    {
        Cihaz c = CihazBul(SayiOku("Kimlik: "));
        if (c == null)
        {
            Console.WriteLine("Cihaz bulunamadı.");
            return;
        }

        if (ac)
            c.Ac();
        else
            c.Kapat();
    }

    static Cihaz CihazBul(int kimlik)
    {
        foreach (Cihaz c in cihazlar)
        {
            if (c.Kimlik == kimlik)
                return c;
        }
        return null;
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

// SADECE İLK 7 MADDE YAPILMIŞTIR, GERİSİ EKLENECEK
