using System;
using System.Collections.Generic;
using System.Text;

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
        Console.WriteLine(Ad + " açıldı.");
    }

    public void Kapat()
    {
        AcikMi = false;
        Console.WriteLine(Ad + " kapandı.");
    }

    protected virtual string EkBilgi()
    {
        return "";
    }

    public void BilgileriGoster()
    {
        string durum = AcikMi ? "Açık" : "Kapalı";
        string ek = EkBilgi();
        if (ek == "")
            Console.WriteLine($"{Kimlik} - {Ad} - {Tur} - {durum}");
        else
            Console.WriteLine($"{Kimlik} - {Ad} - {Tur} - {durum} - {ek}");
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
            Console.WriteLine("\n1-Listele 2-Ekle 3-Aç 4-Kapat 5-Cihaz Ayarla 0-Çıkış");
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
            else if (secim == "5")
                Ayarla();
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

    static void Ayarla()
    {
        Cihaz c = CihazBul(SayiOku("Kimlik: "));
        if (c == null)
        {
            Console.WriteLine("Cihaz bulunamadı.");
            return;
        }

        IAyarlanabilir ayarlanabilir = c as IAyarlanabilir;
        if (ayarlanabilir == null)
        {
            Console.WriteLine(c.Ad + " ayarlanabilir bir cihaz değil.");
            return;
        }

        if (!c.AcikMi)
        {
            Console.WriteLine(c.Ad + " kapalı. Önce cihazı açın.");
            return;
        }

        int deger = SayiOku($"{ayarlanabilir.AyarAdi} ({ayarlanabilir.AyarAraligi}): ");
        if (ayarlanabilir.Ayarla(deger))
            Console.WriteLine($"{c.Ad}: {ayarlanabilir.AyarAdi} {deger} olarak ayarlandı.");
        else
            Console.WriteLine($"Geçersiz değer. {ayarlanabilir.AyarAdi} değiştirilmedi.");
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
