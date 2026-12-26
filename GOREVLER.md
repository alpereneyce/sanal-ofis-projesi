# Görevler

## İlk iş — Bana özel bir ortam

Seçim 5 — Hepsi bir arada. Öneri: Windows üzerinde yerel çalışan Türkçe bir uygulama. Her faz ayrı onay bekler. Yalnızca aktif fazın ayrıntılarını yaz ve test sonucunu kısa tut. İşlem izinleri ayrıca alınır.

| Numara | Görev | Sorumlu | Durum | Bitiş ölçütü |
|---|---|---|---|---|
| 1 | Ana ekran ve gezinme | Geliştirici | bitti | Testçi uygulamayı açar, dört bölüm arasında geçiş yapar. |
| 2 | Profil, tema ve yerel kayıt | Geliştirici | bekliyor | Yeniden açıldığında ad ve tema korunur. |
| 3 | Notlar ve görevler | Geliştirici | bekliyor | Testçi not düzenler, görevi tamamlar ve kayıtları yeniden açar. |
| 4 | Takvim ve günlük özet | Geliştirici | bekliyor | Seçilen günün etkinlikleri ve görevleri doğru listelenir. |
| 5 | Kişisel masaüstü | Geliştirici | bekliyor | Testçi seçtiği dosya ve uygulamayı kısayoldan açar. |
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
