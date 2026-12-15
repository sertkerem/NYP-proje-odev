# Final Kontrolü Çıktıları

Teslimden önce denenmesi istenen işlemleri programı çalıştırarak tek tek denedim. Aşağıdaki çıktılar konsoldan olduğu gibi alındı, `Seçim:`, `Kimlik:` gibi soruların yanındaki değerler benim girdiklerim. Menü her işlemden sonra tekrar yazıldığı için sadece açılışta bir kez gösterdim.

## Program açılışı

```
Bildirim: Salon Lambası eklendi.
Bildirim: Klima eklendi.
Bildirim: Alarm eklendi.

1 - Cihazlari Listele
2 - Cihaz Ekle
3 - Cihaz Ac
4 - Cihaz Kapat
5 - Cihaz Ayarla
6 - Senaryo Calistir
7 - Islem Gecmisini Goster
0 - Cikis
Seçim:
```

## 1. Lambayı açınız ve parlaklığı %70 yapınız

```
Seçim: 3
Kimlik: 1
Bildirim: Salon Lambası açıldı.
Seçim: 5
Kimlik: 1
Parlaklık (1-100): 70
Bildirim: Salon Lambası: Parlaklık 70 olarak ayarlandı.
```

## 2. Klimayı açınız ve sıcaklığı 22 °C yapınız

```
Seçim: 3
Kimlik: 2
Bildirim: Klima açıldı.
Seçim: 5
Kimlik: 2
Hedef sıcaklık (16-30 derece): 22
Bildirim: Klima: Hedef sıcaklık 22 olarak ayarlandı.
```

## 3. Klimaya 35 °C girmeyi deneyiniz ve önceki değerin değişmediğini kontrol ediniz

```
Seçim: 5
Kimlik: 2
Hedef sıcaklık (16-30 derece): 35
Geçersiz değer. Hedef sıcaklık değiştirilmedi.
Seçim: 1
1 - Salon Lambası - Lamba - Açık - Parlaklık: %70
2 - Klima - Klima - Açık - Hedef sıcaklık: 22 derece
3 - Alarm - GuvenlikSistemi - Kapalı
```

## 4. Lambayı kapatıp tekrar açınız ve parlaklığın %70 kaldığını kontrol ediniz

```
Seçim: 4
Kimlik: 1
Bildirim: Salon Lambası kapandı.
Seçim: 3
Kimlik: 1
Bildirim: Salon Lambası açıldı.
Seçim: 1
1 - Salon Lambası - Lamba - Açık - Parlaklık: %70
2 - Klima - Klima - Açık - Hedef sıcaklık: 22 derece
3 - Alarm - GuvenlikSistemi - Kapalı
```

## 5. Evden Çıkış senaryosunu çalıştırınız

```
Seçim: 6
1 - Evden Çıkış
2 - Gece
Senaryo: 1
Bildirim: Salon Lambası kapandı.
Bildirim: Klima kapandı.
Bildirim: Alarm açıldı.
Bildirim: Evden Çıkış senaryosu çalıştırıldı.
```

## 6. Lambaların ve klimaların kapandığını, güvenlik sisteminin açıldığını kontrol ediniz

```
Seçim: 1
1 - Salon Lambası - Lamba - Kapalı - Parlaklık: %70
2 - Klima - Klima - Kapalı - Hedef sıcaklık: 22 derece
3 - Alarm - GuvenlikSistemi - Açık
```

## 7. İşlem geçmişini görüntüleyiniz

```
Seçim: 7
15.12.2026 21:19:14 - Salon Lambası eklendi.
15.12.2026 21:19:14 - Klima eklendi.
15.12.2026 21:19:14 - Alarm eklendi.
15.12.2026 21:19:27 - Salon Lambası açıldı.
15.12.2026 21:19:36 - Salon Lambası: Parlaklık 70 olarak ayarlandı.
15.12.2026 21:19:49 - Klima açıldı.
15.12.2026 21:19:59 - Klima: Hedef sıcaklık 22 olarak ayarlandı.
15.12.2026 21:20:39 - Salon Lambası kapandı.
15.12.2026 21:20:46 - Salon Lambası açıldı.
15.12.2026 21:21:00 - Salon Lambası kapandı.
15.12.2026 21:21:00 - Klima kapandı.
15.12.2026 21:21:00 - Alarm açıldı.
15.12.2026 21:21:00 - Evden Çıkış senaryosu çalıştırıldı.
```

## 8. Programı kapatıp tekrar açınız ve önceki kayıtların dosyada bulunduğunu kontrol ediniz

Programdan 0 ile çıktım:

```
Seçim: 0
```

Programı tekrar açıp işlem geçmişine baktım. Önceki çalıştırmadaki kayıtlar silinmemiş, yeni açılıştaki kayıtlar da sonuna eklenmiş:

```
Bildirim: Salon Lambası eklendi.
Bildirim: Klima eklendi.
Bildirim: Alarm eklendi.
Seçim: 7
15.12.2026 21:19:14 - Salon Lambası eklendi.
15.12.2026 21:19:14 - Klima eklendi.
15.12.2026 21:19:14 - Alarm eklendi.
15.12.2026 21:19:27 - Salon Lambası açıldı.
15.12.2026 21:19:36 - Salon Lambası: Parlaklık 70 olarak ayarlandı.
15.12.2026 21:19:49 - Klima açıldı.
15.12.2026 21:19:59 - Klima: Hedef sıcaklık 22 olarak ayarlandı.
15.12.2026 21:20:39 - Salon Lambası kapandı.
15.12.2026 21:20:46 - Salon Lambası açıldı.
15.12.2026 21:21:00 - Salon Lambası kapandı.
15.12.2026 21:21:00 - Klima kapandı.
15.12.2026 21:21:00 - Alarm açıldı.
15.12.2026 21:21:00 - Evden Çıkış senaryosu çalıştırıldı.
15.12.2026 21:22:04 - Salon Lambası eklendi.
15.12.2026 21:22:04 - Klima eklendi.
15.12.2026 21:22:04 - Alarm eklendi.
```

## Hatalı durumlar (14. madde)

Aşağıdaki hatalı durumların hepsinde program kapanmadan çalışmaya devam ediyor.

### Olmayan cihaz kimliği

```
Seçim: 3
Kimlik: 99
Cihaz bulunamadı.
```

### Aynı kimliğin tekrar eklenmesi

```
Seçim: 2
Kimlik: 1
Bu kimlik zaten var.
```

### Geçersiz parlaklık

```
Seçim: 3
Kimlik: 1
Bildirim: Salon Lambası açıldı.
Seçim: 5
Kimlik: 1
Parlaklık (1-100): 150
Geçersiz değer. Parlaklık değiştirilmedi.
```

### Geçersiz sıcaklık

```
Seçim: 3
Kimlik: 2
Bildirim: Klima açıldı.
Seçim: 5
Kimlik: 2
Hedef sıcaklık (16-30 derece): 35
Geçersiz değer. Hedef sıcaklık değiştirilmedi.
```

### Kapalı cihazı ayarlama

```
Seçim: 4
Kimlik: 1
Bildirim: Salon Lambası kapandı.
Seçim: 5
Kimlik: 1
Salon Lambası kapalı. Önce cihazı açın.
```

### Ayarlanamayan cihazı ayarlama

```
Seçim: 5
Kimlik: 3
Alarm ayarlanabilir bir cihaz değil.
```

### Geçersiz menü seçimi

```
Seçim: 9
Geçersiz seçim.
```

### Geçersiz senaryo seçimi

```
Seçim: 6
1 - Evden Çıkış
2 - Gece
Senaryo: 5
Geçersiz senaryo seçimi.
```

### Sayı beklenen yere farklı değer girilmesi

```
Seçim: 3
Kimlik: abc
Sayı girin: 1
Bildirim: Salon Lambası açıldı.
```

Son olarak programdan çıktım:

```
Seçim: 0
```
