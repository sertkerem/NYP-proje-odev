Hafta 4

- ISenaryo interface'ini ekledim. Her senaryonun bir adı ve Calistir metodu var. Program senaryoları bir ISenaryo listesinde tutuyor ve seçileni çalıştırıyor, hangi senaryo olduğunu bilmesine gerek yok.
- EvdenCikisSenaryosu: açık lambaları ve klimaları kapatıyor, güvenlik sistemini açıyor.
- GeceSenaryosu: Evden Çıkış'tan farklı olsun diye klimayı kapatmak yerine açık bırakıp 24 dereceye ayarlıyor. Lambaları kapatıyor, güvenlik sistemini açıyor.
- Senaryolar cihazları doğrudan değiştirmiyor, CihazYoneticisi'nin metotlarını kullanıyor. Bu yüzden senaryo içindeki her açma, kapatma ve ayarlama da bildirim olarak gösteriliyor ve dosyaya kaydediliyor. Zaten istenen durumda olan cihaza dokunmuyor, böylece "zaten kapalı" gibi hatalar çıkmıyor.
- IKayitServisi interface'ini ve onu uygulayan DosyaKayitServisi sınıfını ekledim. Cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemleri tarih ve saatle birlikte islem_gecmisi.txt dosyasının sonuna yazılıyor, program yeniden açılınca eski kayıtlar silinmiyor.
- Dosya işlemleri cihaz sınıflarında değil, sadece DosyaKayitServisi'nde yapılıyor. CihazYoneticisi kayıt servisini de bildirim servisi gibi constructor'dan alıyor.
- Menüye 6 - Senaryo Calistir ve 7 - Islem Gecmisini Goster seçeneklerini ekledim. Dosya yoksa program çökmüyor, "Henüz kayıt bulunmuyor." yazıyor. Geçersiz senaryo seçiminde de hata mesajı verip devam ediyor.
