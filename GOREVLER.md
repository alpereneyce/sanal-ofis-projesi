# Görevler

## İlk iş — Bana özel bir ortam

Seçim 5 — Hepsi bir arada. Öneri: Windows üzerinde yerel çalışan Türkçe bir uygulama. Her faz ayrı onay bekler. Yalnızca aktif fazın ayrıntılarını yaz ve test sonucunu kısa tut. İşlem izinleri ayrıca alınır.

| Numara | Görev | Sorumlu | Durum | Bitiş ölçütü |
|---|---|---|---|---|
| 1 | Ana ekran ve gezinme | Geliştirici | bitti | Testçi uygulamayı açar, dört bölüm arasında geçiş yapar. |
| 2 | Profil, tema ve yerel kayıt | Geliştirici | bitti | Yeniden açıldığında ad ve tema korunur. |
| 3 | Notlar ve görevler | Geliştirici | bitti | Testçi not düzenler, görevi tamamlar ve kayıtları yeniden açar. |
| 4 | Takvim ve günlük özet | Geliştirici | bitti | Seçilen günün etkinlikleri ve görevleri doğru listelenir. |
| 5 | Kişisel masaüstü | Geliştirici | bitti | Testçi seçtiği dosya ve uygulamayı kısayoldan açar. |
| 6 | Sanal ofis ve görev atama | Geliştirici | bekliyor | Dört rol görünür, atanan görev doğru rolün listesine düşer. |
| 7 | Canlı iş takibi | Geliştirici | bekliyor | GOREVLER.md üzerindeki gerçek durum değişikliği yenilemeden görünür. |
| 8 | Yapay zekâ asistanı | Geliştirici | bekliyor | Seçilen model Türkçe soruyu yanıtlar ve örnek notu özetler. |
| 9 | Asistanla işlem ve hava durumu | Geliştirici | bekliyor | Asistan onayla görev ekler. İzinle hava verisi alınır, çevrimdışıyken durum açıklanır. |
| 10 | Yedekleme, son test ve kullanım kılavuzu | Geliştirici | bekliyor | Testçi örnek yedeği ayrı konuma geri yükler ve kılavuzla dört bölümü dener. |

## Değişiklik ve test kayıtları

Her denemede görev numarası, deneme sayısı, değişiklik, test adımları, beklenen ve gerçekleşen sonuç, testçi kararı ve varsa hata analizi kaydedilir.

### Görev 1 — Deneme 1

- Kullanıcı yalnızca Faz 1 için ana ekran ve gezinmeyi onayladı.
- Kullanıcı yerel commit istedi. Git komutu bulunamadığı için Geliştirici `work/commit.py` ile üç proje dosyasını kaydedecek aracı hazırladı. Yazmasız ön kontrol geçti.
- Geliştirici, `outputs/index.html` dosyasına yerel tarih ve saat gösteren Panel ile Masaüstü, Sanal Ofis ve Asistan sayfalarını ekledi. Gelecek özellikler önizleme olarak belirtildi.
- Testçi onayı: Yerel Chrome'da Masaüstü → Sanal Ofis → Asistan → Panel geçişlerinde adres, seçili menü ve içerik beklenen bölümle eşleşti. İlk deneme geçti.

### Görev 2 — Deneme 1

- Kullanıcı Faz 2 için profil adı, tema ve yerel kaydı onayladı.
- Geliştirici, `outputs/index.html` içinde Profil penceresi, adla karşılama, açık ve koyu tema, tarayıcıda yerel kayıt ve kayıt hatası uyarısını ekledi.
- Testçi onayı: Chrome aynı test profiliyle üç kez açıldı. Gökçe adı ve önce koyu, ardından açık tema korundu. Dört menü her açılışta geçti.

### Görev 3 — Deneme 1

- Kullanıcı Faz 3 için notları ve görevleri onayladı.
- Geliştirici, `outputs/index.html` içindeki Panel'e not ekleme ve düzenleme, görev ekleme, tamamlama ve geri alma işlevleri ekledi. Yerel kayıtta hata veya başka pencerede değişiklik varsa kullanıcı uyarılır.
- Testçi onayı: Chrome ikinci açılışta düzenlenen notu ve tamamlanan görevi, üçüncü açılışta geri alınan görevi açık gösterdi. Profil, koyu tema ve dört menü de geçti.

### Görev 4 — Deneme 1

- Kullanıcı Faz 4 için takvim ve günlük özeti onayladı.
- Geliştirici, `outputs/index.html` içinde gün seçimi, etkinlik kaydı, yeni ve mevcut görevler için isteğe bağlı tarih ve günlük tamamlanma özeti ekledi. Eski görevler tarih atanana kadar tarihsiz listede gösterilir.
- Testçi onayı: Chrome'da 29 Şubat ve 1 Mart 2028 kayıtları ayrı listelendi, tamamlanma yalnız doğru güne yansıdı. 2 Mart boştu. Yeniden açılışta yeni ve eski kayıtlar, profil ve tema korundu. Dört menü geçti.

### Görev 5 — Deneme 1

- Kullanıcı Faz 5 için kişisel masaüstü ve yerel kısayolları onayladı.
- Geliştirici, `outputs/Kiyi.cs` dosyasından Windows için `outputs/Kiyi.exe` derledi. Kısayollar uygulamanın yanındaki kişisel `kisayollar.txt` dosyasında saklanır. `outputs/index.html` içindeki Masaüstü bölümüne yerel klasör bağlantısı ve kullanım adımları eklendi.
- Testçi onayı: Shortcuts.Add ile eklenen iki kayıt pencerede göründü. Aç düğmesi örnek belgeyi Not Defteri'nde açtı, Shortcuts.Open uygulamayı çalıştırdı. Chrome'da dört menü geçti. Dosya seçici ve çift tıklama denenmedi.
- Geliştirici `work/commit_2_5.py` ile ilk commit ve Git dizinini doğruladı. Yeni sürüm yalnızca önceki üç dosyayı, `outputs/Kiyi.cs` ve `outputs/Kiyi.exe` dosyalarını kapsayacak. Kişisel kısayol verileri dahil edilmeyecek.
