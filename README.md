# Akıllı Ev Simülatörü

## Projenin Amacı

Bir evdeki lamba, klima ve güvenlik sistemi gibi cihazları konsol üzerinden yöneten bir akıllı ev simülatörü. Proje 4 hafta boyunca adım adım geliştirildi, her haftanın kodu kendi klasöründe duruyor. Final sürüm Hafta4 klasöründe.

## Temel Özellikler

- Cihaz ekleme, listeleme, açma ve kapatma
- Lambanın parlaklığını (1-100) ve klimanın hedef sıcaklığını (16-30 derece) ayarlama
- Her başarılı işlemden sonra bildirim gösterme
- Hazır otomasyon senaryoları: Evden Çıkış ve Gece
- Yapılan işlemleri islem_gecmisi.txt dosyasına kaydetme ve işlem geçmişini görüntüleme
- Hatalı girişlerde (olmayan kimlik, aynı kimlik, geçersiz değer, kapalı ya da ayarlanamayan cihaz, geçersiz menü veya senaryo seçimi, sayı yerine yazı) programın kapanmadan devam etmesi

## Kullanılan OOP Kavramları

- Encapsulation: Cihaz özelliklerinin setter'ları private, değerler sadece Ac, Kapat ve Ayarla gibi metotlarla değişiyor.
- Inheritance: Lamba, Klima ve GuvenlikSistemi, abstract Cihaz sınıfından türüyor.
- Abstraction: Cihaz abstract sınıf. IBildirimServisi, IKayitServisi, IAyarlanabilir ve ISenaryo interface'leri ne yapılacağını tanımlıyor, nasıl yapılacağını sınıflara bırakıyor.
- Polymorphism: Tur özelliği ve EkBilgi metodu her cihazda override ediliyor. Senaryolar ISenaryo üzerinden aynı şekilde çalıştırılıyor.

## Kullanılan SOLID Prensipleri

- Single Responsibility: Program menüyü, CihazYoneticisi cihaz işlemlerini, KonsolBildirimServisi bildirimi, DosyaKayitServisi dosya işlemlerini yönetiyor.
- Open/Closed: Yeni bir senaryo, cihaz türü, bildirim ya da kayıt yöntemi mevcut kodu değiştirmeden yeni bir sınıfla eklenebiliyor.
- Liskov Substitution: Lamba, Klima ve GuvenlikSistemi, Cihaz'ın beklendiği her yerde sorunsuz çalışıyor.
- Interface Segregation: IAyarlanabilir'i sadece ayarı olan lamba ve klima uyguluyor, güvenlik sistemi kullanmayacağı metotları yazmak zorunda kalmıyor.
- Dependency Inversion: CihazYoneticisi somut sınıflara değil, IBildirimServisi ve IKayitServisi soyutlamalarına bağlı. Bunlar constructor'dan veriliyor.

## Programın Çalıştırılması

1. .NET SDK kurulu olmalı.
2. Yeni bir konsol projesi oluşturun: `dotnet new console -n AkilliEv`
3. Hafta4/Program.cs dosyasını projedeki Program.cs'in yerine koyun.
4. Proje klasöründe `dotnet run` komutunu çalıştırın. Visual Studio'da da konsol projesi açıp aynı dosyayı kullanabilirsiniz.

İşlem geçmişi, programın çalıştığı klasördeki islem_gecmisi.txt dosyasına yazılır.

## Klasörler

- Hafta1: İlk sürüm, tek Cihaz sınıfı ve CihazTuru enum
- Hafta2: Abstract Cihaz, kalıtım ve IAyarlanabilir
- Hafta3: CihazYoneticisi ve bildirim servisi
- Hafta4: Otomasyon senaryoları ve dosya kaydı (final sürüm)
