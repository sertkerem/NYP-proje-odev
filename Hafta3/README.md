Hafta 3

- Cihazlarla ilgili işleri (ekleme, bulma, listeleme, açma, kapatma, ayarlama) Program'dan alıp CihazYoneticisi sınıfına taşıdım. Hafta 2'de Program hem bunları hem de menüyü yönetiyordu, artık Program sadece menüyle uğraşıyor.
- CihazYoneticisi, KonsolBildirimServisi'ni değil IBildirimServisi interface'ini kullanıyor. Böylece ileride SMS gibi başka bir bildirim yöntemi eklenirse CihazYoneticisi'ni değiştirmek gerekmiyor, yeni sınıfın IBildirimServisi'ni uygulaması yeterli.
- Bildirim servisi constructor'dan veriliyor çünkü CihazYoneticisi onu kendi içinde new ile oluştursaydı yine belirli bir sınıfa bağlı kalırdı. Hangi servisin kullanılacağına Main'de karar veriliyor.
- Lamba, Klima ve GuvenlikSistemi artık ekrana bir şey yazmıyor, sadece kendi durumlarını tutuyor. Başarılı ekleme, açma, kapatma ve ayarlamadan sonra bildirimi CihazYoneticisi gönderiyor. Hatalı durumlarda kullanıcıya mesaj gösteriliyor ve program devam ediyor.

Kullandığım SOLID prensipleri:

- Single Responsibility: Her sınıfın tek işi var. Program menüyü, CihazYoneticisi cihaz işlemlerini, KonsolBildirimServisi bildirimi, cihaz sınıfları da kendi durumlarını yönetiyor.
- Open/Closed: Yeni bir bildirim yöntemi ya da yeni bir cihaz türü, mevcut kodu değiştirmeden yeni bir sınıf yazarak eklenebiliyor.
- Liskov Substitution: Lamba, Klima ve GuvenlikSistemi, Cihaz'ın kullanıldığı her yerde sorunsuz çalışıyor.
- Interface Segregation: IAyarlanabilir'i sadece ayarı olan lamba ve klima kullanıyor, güvenlik sistemi kullanmayacağı bir metodu yazmak zorunda kalmıyor.
- Dependency Inversion: CihazYoneticisi somut bir sınıfa değil, IBildirimServisi soyutlamasına bağlı.
