# Kıyı — Sanal Ofis

Windows için Türkçe kişisel çalışma ortamı ve Codex destekli sanal ofis. Günlük planlama, görev yönetimi ve onay kontrollü yapay zekâ iş akışlarını bir araya getirir.

## Özellikler

- **Panel:** Profil, açık/koyu tema, notlar, görevler, takvim ve günlük özet.
- **Masaüstü:** Yerel dosya ve uygulama kısayolları.
- **Sanal Ofis:** Altı karakterli piksel ofis, rol bazlı görev atama ve canlı görev takibi.
- **Asistan:** Türkçe panel soruları, not özetleme, onaylı görev ekleme ve izinli hava durumu sorguları.
- **Patron Masası:** Codex ile planlama, kullanıcı onayı, geliştirme ve teslim içeriğinin denetlenmesi.
- **Yedekleme:** JSON dışa aktarma ve geri yükleme.

## Sanal ofis ekibi

| Rol | Karakterler | Sorumluluk |
| --- | --- | --- |
| Müdür | Ahmet | Planlama ve görev dağıtımı |
| Geliştirici | Elif, Mert | Uygulama |
| Testçi | Zeynep, Selin | Doğrulama |
| Hata ayıklayıcı | Deniz | Kök neden analizi |

Karakter animasyonları temsilidir. Rol atamak tek başına ajan çalıştırmaz.

## Kurulum ve kullanım

1. Depoyu Code → Download ZIP ile indir ve ayıkla.
2. `outputs/index.html` dosyasını Chrome veya Edge ile aç.
3. Windows kısayolları için `outputs/Kiyi.exe` dosyasını kullan.
4. Codex oturumunu aç ve PowerShell 7 bulunan Windows ortamında `outputs/Ofisi-Baslat.cmd` dosyasını çalıştır.
5. Sanal Ofis → Patron Masası üzerinden `KiyiBaglanti` klasörünü bağla, emrini gönder ve planı onayla.

Ayrıntılar: [Kullanım kılavuzu](outputs/Kullanim.md).

## Proje yapısı

| Dosya | Açıklama |
| --- | --- |
| `outputs/index.html` | Ana arayüz |
| `outputs/Kiyi.cs` | Windows kısayol aracının kaynak kodu |
| `outputs/Kiyi.exe` | Windows kısayol aracı |
| `outputs/Patron.ps1` | Codex köprüsü |
| `outputs/Ofisi-Baslat.cmd` | Yerel başlatıcı |
| `outputs/Kullanim.md` | Kullanım kılavuzu |
| `AGENTS.md` | Ajan rolleri ve çalışma kuralları |
| `GOREVLER.md` | Görevler ve test kayıtları |

## Gizlilik ve sınırlamalar

- Panel kayıtları tarayıcıda yerel olarak saklanır. JSON yedekleri şifresizdir.
- Codex ve hava durumu işlemleri izin gerektirir. Codex hesap kotasını kullanabilir.
- Patron Masası her emir için yeni bir iş klasörü kullanır; en fazla 40 metin veya kaynak dosyası ve toplam 2 MB destekler. Alt klasör ve mevcut proje düzenleme desteği yoktur.
- Codex Testçisi teslim içeriğini değerlendirir, üretilen programları çalıştırmaz. Çalıştırma testi ayrıca yapılmalıdır.

## Geliştirme durumu

Görev kayıtlarına göre Faz 1–12 tamamlanmıştır. Test kapsamı ve bilinen sınırlamalar için [GOREVLER.md](GOREVLER.md), çalışma kuralları için [AGENTS.md](AGENTS.md) dosyasına bakılabilir.
