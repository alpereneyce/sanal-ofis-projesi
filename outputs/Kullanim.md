# Kıyı kullanım kılavuzu

**Daha önce Kıyı kullandıysan** önce eski konumundaki `index.html` dosyasını aynı tarayıcı profilinde aç ve **Panel → Yedekleme → Yedek indir** ile kayıtlarını sakla. Yeni konumda eski kayıtlar kendiliğinden görünmeyebilir.

Windows’ta ZIP dosyasına sağ tıkla, **Tümünü ayıkla** ile ayrı bir klasöre çıkar. Klasördeki `index.html` dosyasını Chrome veya Edge’de aç. Günlük kullanım için aynı dosyayı ve aynı tarayıcı profilini kullan. Gizli pencereyi kapatmak veya tarayıcı verilerini temizlemek kayıt kaybına yol açabilir.

## Dört bölümü dene

1. **Panel** — **Profil** içinde adını ve temayı seçip **Kaydet**. Birkaç cümle yazıp **Not ekle** düğmesine bas. “Raporu incele” yaz, bugünün tarihini seç ve **Görev ekle** düğmesine bas. **Takvim ve günlük özet → Bugün** altında görevini kontrol et.
2. **Masaüstü** — **Yerel klasörü görüntüle** yalnızca dosyaları listeler. Windows Dosya Gezgini’nde aynı klasörden `Kiyi.exe` dosyasını aç. **Dosya ekle** ile bir belge, **Uygulama ekle** ile güvendiğin bir yerel program seç. Kısayolu seçip tam yolu kontrol et ve **Aç** düğmesine bas.
3. **Sanal Ofis** — **Görev seç** listesinden “Raporu incele” görevini, **Sorumlu** listesinden **Testçi** rolünü seç. **Görev ata** düğmesine bas. Görev hem Testçi kartında hem Panel’de görünür. Atama, bir ajanın otomatik olarak çalışmasını başlatmaz.
4. **Asistan** — “Kaç görevim kaldı?” yazıp **Yanıtla** düğmesine bas. Panel’deki notunu seçip **Notu özetle** düğmesine bas. Yerel asistan Panel verileriyle ilgili sorulara yanıt verir. Yeni bir görev için **Görevi önizle** adımından sonra metni kontrol et. Yalnızca **Onayla ve ekle** ile kaydedilir.

**Hava durumu** için şehir seçip **İstek ayrıntılarını göster** düğmesine bas. Şehir merkezinin koordinatlarını Open-Meteo’ya göndermek istiyorsan **İzin ver ve getir** seçeneğini kullan. Her istek ayrı izin gerektirir. **İptal** ile istek göndermeden çıkabilirsin.

## Patron Masası ile gerçek iş ver

1. Windows’ta Codex oturumunu aç. Çıkarılmış klasörde **Ofisi-Baslat.cmd** dosyasına çift tıkla. Açılan komut penceresini iş bitene kadar açık tut.
2. **Sanal Ofis → Patron Masası → Klasörü bağla** ile sadece başlatıcının yanında oluşturulan **KiyiBaglanti** klasörünü seç. Chrome veya Edge’in okuma ve yazma isteğini onayla. Bu klasöre başka uygulamaların istek yazmasına izin verme.
3. Emrini yaz. Örneğin “Haftalık çalışma planı için beş iş günü içeren bir plan.csv hazırla ve satır sayısını doğrula.” Her emir yeni, boş bir iş klasörü kullanır. Önceki projeler otomatik aktarılmaz.
4. Emrin planlama için Codex’e gönderilir. Planı ayrıca onaylarsan emrin ve planın geliştirme için, yeni teslim dosyalarının diskten okunan içeriği de denetim için Codex’e gönderilir. Bu işlemler hesap kotanı kullanabilir. Gizli bilgi yazma. Kabul ediyorsan izin kutusunu işaretle ve **Emri gönder ve plan al** düğmesine bas.
5. Müdürün planını oku. **Planı iptal et** ile vazgeçebilir veya **Planı onayla ve başlat** ile geliştirme ve testi başlatabilirsin. Sonuçları Patron Masası’nda incele. Teslim klasörünün yolunu Windows Dosya Gezgini’ne yapıştır. Dosyalar **Belgeler → KiyiIsler** altında kalır.

Bağlantı açıkken tek seferde bir iş gönder. Tarayıcıyı yeniden açarsan klasörü tekrar bağla. Başlatıcı kapalıyken kayıtlı rol atamaları kendi başına bir iş başlatmaz.

Geliştirici dosyaların içeriğini üretir. Başlatıcı yeni iş klasörüne en çok 40 metin veya kaynak dosyası kaydeder. Toplam sınır 2 MB’tır. Alt klasör ve mevcut projeyi değiştirme desteği yoktur.

Başlatıcı yalnızca bu iş için kaydettiği yeni teslimleri bilgisayarından tekrar okur. Testçi bu içerikleri Codex üzerinden plana göre değerlendirir. Üretilen programları çalıştırmaz. Bir uygulamanın çalıştığını doğrulamak için ayrıca çalıştırma testi gerekir.

## Piksel ofiste ekibini bul

**Sanal Ofis** bölümünde bir karakteri seçerek rolüne atanmış görevleri gör. Ahmet müdür, Elif ve Mert geliştirici, Zeynep ve Selin testçi, Deniz hata ayıklayıcıdır. Aynı roldeki kişiler aynı görev listesini paylaşır.

Yürüyüşler ve molalar temsili animasyonlardır. Codex işinin aşamasını Patron Masası’ndan, bu projenin görev çizelgesini aşağıdaki dosya takibinden izle.

## Canlı iş takibi

**Sanal Ofis → GOREVLER.md seç** ile okumaya izin verdiğin görev dosyasını aç. ZIP’ten çıkan klasörde bu dosya `index.html` ile aynı dizindedir. Geliştirme projesinde `outputs` klasörünün bir üstündedir. Güncel durumu izlemek için ekibin düzenlediği dosyayı seç. Arşiv kopyası kendiliğinden güncellenmez.

Dosya iki saniyede bir okunur. Panel’deki kişisel görevler bu dosyaya yazılmaz. **Takibi durdur** son tabloyu ekranda bırakır. Sayfayı yeniden açtığında dosyayı tekrar seç.

## Yedekleme ve geri yükleme

JSON yedeği şifresizdir. Kişisel notlarını korumak için dosyayı yalnızca senin erişebildiğin bir yerde sakla. Geri yükleme sınırı 32 MB.

1. **Panel → Yedekleme → Yedek indir** ile JSON dosyasını güvenli bir konumda sakla. Bu dosya profil, tema, notlar, görevler, atamalar ve etkinlikleri içerir.
2. Önce ayrı bir tarayıcı profilinde dene. **Yedek seç** ile JSON dosyasını aç. Gösterilen profil bilgilerini ve kayıt sayılarını kontrol et. Yanlış dosya seçtiysen **Vazgeç** düğmesine bas.
3. **Onayla ve geri yükle** mevcut kayıtların yerine yedeği koyar. Önce mevcut kayıtlarının da yedeğini al. İşlemden sonra sayfayı yeniden açıp notunu, görev tarihini ve sorumlu rolü doğrula.
4. `GOREVLER.md` ve varsa `Kiyi.exe` yanındaki `kisayollar.txt` JSON’a dahil değildir. İkisini ayrıca yedekle. Kısayolları taşırken `kisayollar.txt` dosyasını yeni `Kiyi.exe` yanına kopyala. Bu dosya yalnızca yolları saklar. Hedef dosya veya programın yeri değiştiyse kısayolu yeniden ekle.
