# YMH219 - Key Event Logger (Eğitsel)

Nesne Tabanlı Programlama (YMH 219) dersi için C# ve Windows Forms ile geliştirilmiş eğitsel bir klavye olayı kaydedicidir. Uygulama, **yalnızca kendi penceresi aktifken** basılan tuşların adını ve zamanını listeler; kullanıcı isterse kayıtları yerel bir `.txt` dosyasına kaydeder.

> **Güvenlik sınırı:** Bu uygulama gerçek bir keylogger değildir. Global keyboard hook kullanmaz, arka planda veya gizli çalışmaz, Windows açılışında otomatik başlamaz, başka uygulamalardan veri toplamaz ve kayıtları ağ üzerinden göndermez. Pencere odaktan çıktığında hiçbir tuş yakalanmaz ve bu durum arayüzde gösterilir.

## Kullanılan Teknolojiler
- C# / .NET 10
- Windows Forms
- Visual Studio
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/nisaeltekin/YMH219-KeyEventLogger.git`
2. `YMH219-KeyEventLogger.slnx` dosyasını Visual Studio ile açın.
3. **Derle > Çözümü Derle** seçin.
4. **F5** tuşuyla (veya yeşil ▶ düğmesiyle) uygulamayı başlatın.

## Kullanım
1. **Başlat** düğmesine basın; üstte kırmızı "KAYIT YAPILIYOR" göstergesi yanıp söner.
2. Uygulama penceresi aktifken tuşlara basın; her tuş zaman bilgisiyle listeye eklenir.
3. **Durdur** ile kaydı bitirin.
4. İsterseniz zaman aralığı seçip **Filtrele** ile kayıtları süzün, **Tümünü Göster** ile geri dönün.
5. **Kaydet (.txt)** ile ekrandaki kayıtları dosyaya kaydedin, **Temizle** ile listeyi silin.

## Temel Özellikler
- KeyDown ve (isteğe bağlı) KeyUp olaylarının tuş adı ve milisaniyeli zaman bilgisiyle ListBox'ta gösterilmesi
- Başlat / Durdur / Temizle / Kaydet düğmeleri
- Yanıp sönen kayıt göstergesi ve pencere odak durumu göstergesi
- Ctrl, Alt, Shift kombinasyonlarının (ör. `Ctrl + C`) ve Türkçe karakter tuşlarının (Ş, Ğ, Ü, Ö, Ç, İ) doğru adlandırılması
- Basılı tutulan tuşun tekrar tekrar sayılmaması
- Tab ve ok tuşlarının da yakalanması (`ProcessDialogKey` ile)
- **İstatistik:** Toplam tuş basımı ve en sık kullanılan 5 tuş
- **Filtre:** Kayıtları tarih/saat aralığına göre listeleme
- Kayıtların StreamWriter ile UTF-8 `.txt` dosyasına yazılması (istatistik özetiyle birlikte)
- Dosya yazma hatalarında uygulamanın çökmeden kullanıcıya mesaj göstermesi
- Kaydedilmemiş kayıtlar varken Temizle ve Çıkış işlemlerinde onay sorulması

## Sınıf Yapısı
| Sınıf | Görevi |
|---|---|
| `KeyRecord` | Tek bir tuş olayının zamanı, adı ve türü (Basıldı/Bırakıldı) |
| `KeyLogger` | Kayıt durumu, kayıt listesi, istatistik ve zaman filtresi (kapsülleme ile) |
| `KeyNameHelper` | Tuş kodlarını okunabilir isimlere çeviren yardımcı sınıf |
| `LogFileWriter` | Kayıtları StreamWriter ile .txt dosyasına yazan sınıf |
| `Form1` | Arayüz ve olaylar (KeyDown, KeyUp, Click, Activated, Deactivate, FormClosing) |

## Ekran Görüntüleri

### Kayıt Sırasında
![Kayıt](screenshots/kayit.png)

### Zaman Filtresi ve İstatistik
![Filtre](screenshots/filtre.png)

### Pencere Odakta Değilken (Tuşlar Yakalanmıyor)
Not Defteri'nde yazı yazılırken uygulama hiçbir tuşu kaydetmez ve durumu turuncu uyarıyla gösterir.
![Odak Dışı](screenshots/odak-disi.png)

### Kaydedilen .txt Dosyası
![TXT Dosyası](screenshots/txt-dosyasi.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Uygulama tasarım gereği yalnızca kendi penceresi odaktayken çalışır.
- Kayıt sırasında tuşlar uygulamanın kendi kontrollerine iletilmez (örneğin SPACE bir düğmeye basmaz); Alt+F4 ile çıkış yine mümkündür.
- Win tuşu gibi bazı sistem tuşları Windows tarafından işlendiği için her zaman yakalanamayabilir.
- Kayıtlar yalnızca bellekte tutulur; kaydedilmeden kapatılırsa kaybolur (kullanıcı uyarılır).

## Öğrenci Bilgileri
- **Ad Soyad:** Nisanur Eltekin
- **Öğrenci No:** 250541100