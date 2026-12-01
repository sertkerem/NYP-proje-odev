Hafta 2

- Cihaz sınıfını abstract yaptım. Kimlik, Ad, AcikMi gibi her cihazda olan şeyler orada kaldı, zaten tek başına "cihaz" diye bir şey olmuyor.
- Lamba, Klima ve GuvenlikSistemi'ni ayrı sınıflara ayırdım, hepsi Cihaz'dan türüyor. Çünkü artık her birinin kendine ait özellikleri var: lambada parlaklık (başta 50, 1-100 arası), klimada hedef sıcaklık (başta 24 derece, 16-30 arası).
- IAyarlanabilir interface'ini sadece lamba ve klimaya ekledim çünkü güvenlik sisteminde ayarlanacak bir şey yok, sadece açılıp kapanıyor.
- Menüye 5. seçenek olarak Cihaz Ayarla'yı ekledim. Kapalı cihaz ayarlanamıyor, güvenlik sistemi seçilirse ayarlanamaz diyor, yanlış değer girilirse eski değer kalıyor.
- Listelerken lambanın parlaklığı, klimanın sıcaklığı da görünüyor. Cihazı kapatıp açınca ayarlar sıfırlanmıyor.
- CihazTuru enum'unu sildim, artık gerek kalmadı çünkü cihazın türü zaten kendi sınıfından belli oluyor.
