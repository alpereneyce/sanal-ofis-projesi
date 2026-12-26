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
| 6 | Sanal ofis ve görev atama | Geliştirici | bitti | Dört rol görünür, atanan görev doğru rolün listesine düşer. |
| 7 | Canlı iş takibi | Geliştirici | bitti | GOREVLER.md üzerindeki gerçek durum değişikliği yenilemeden görünür. |
| 8 | Yapay zekâ asistanı | Geliştirici | bitti | Seçilen model Türkçe soruyu yanıtlar ve örnek notu özetler. |
| 9 | Asistanla işlem ve hava durumu | Geliştirici | bitti | Asistan onayla görev ekler. İzinle hava verisi alınır, çevrimdışıyken durum açıklanır. |
| 10 | Yedekleme, son test ve kullanım kılavuzu | Geliştirici | bitti | Testçi örnek yedeği ayrı konuma geri yükler ve kılavuzla dört bölümü dener. |

## Faz 11 — Piksel ofis (onaylandı)

Referans fotoğraftaki dizüstü ekranının içi esas alınacak. Sanal Ofis bölümünde mevcut dört rol ve görev kayıtları korunacak. Altı karakter önerisi bir müdür, iki geliştirici, iki testçi ve bir hata ayıklayıcı. Görevler rol bazında kalacak. Animasyonlar temsili olacak.

| Numara | Görev | Sorumlu | Durum | Bitiş ölçütü |
|---|---|---|---|---|
| 11.1 | Üstten görünümlü piksel ofisi çiz | Geliştirici | bitti | Ahşap zemin, müdür odası, bilgisayarlı masalar, toplantı ve dinlenme köşeleri görünür. |
| 11.2 | Altı isimli karakter, hareket ve durum balonları ekle | Geliştirici | bitti | Karakterler masalarında çalışır veya mola verir. Temsili hareketler gerçek ajan faaliyeti olarak sunulmaz. |
| 11.3 | Karakterleri rol listelerine bağla | Geliştirici | bitti | Testçi altı karakteri seçerek doğru rolün görevlerini açar. Görev atamayı, canlı takip görünümünü ve dar ekranı doğrular. |

## Faz 12 — Patron Masası (onaylandı)

| Numara | Görev | Sorumlu | Durum | Bitiş ölçütü |
|---|---|---|---|---|
| 12.1 | Ofisten emir ve plan onayı | Geliştirici | bitti | Emir iletilir, plan görünür, onay öncesi uygulama başlamaz. |
| 12.2 | Gerçek Codex ajanları ve durum | Geliştirici | bitti | Müdür, geliştirici ve testçi ayrı çalışır, karakterler gerçek aşamayı gösterir. |
| 12.3 | Test sonucu ve teslim | Testçi | bitti | Sonuç ve dosyalar doğrulanır, başarısız iş tamamlandı gösterilmez. |

Kullanıcı Faz 12 planını onayladı. Yalnızca örnek emir ve deneme klasöründeki ilgili içeriğin oturumu açık Codex’e gönderilmesine, kota kullanabilen planlama, geliştirme ve teste açık izin verdi.

### Görev 12.1–12.3 — Deneme 1

- Geliştirici index.html içine Patron Masası, onay, iptal ve gerçek aşama göstergelerini ekledi. Patron.ps1 ve Ofisi-Baslat.cmd ayrı Codex işlemlerini yönetiyor. Kullanim.md güncellendi.
- Testçi Windows PowerShell 5.1 ile başlatmayı denedi. Yerel betik yürütme kısıtı nedeniyle köprü açılmadı. Sistemin güvenlik ayarları değiştirilmeden kurulu PowerShell 7 kullanılacak.

### Görev 12.1–12.3 — Deneme 2

- Kurulu PowerShell 7 ile başlatma geçti. Chrome ve yerel dosya adaptörü ile bekleme, onay, iptal, tek teslim, karakter aşamaları ve hatalı testin reddi doğrulandı.
- Canlı Müdür plan verdi. Onay sonrası Geliştirici salt okunur çalışma ortamı bildirdi. Dosya oluşmadığı için köprü başarısız sonucu gösterdi. Bu, başlatma hatasından farklı bir sorun.

### Görev 12.1–12.3 — Deneme 3, çalışma durduruldu

- Geliştirici içerik üretimi ve yerel kaydı ayırdı. Chrome ve PowerShell 7 bağlantısı yerel testte geçti. Gerçek Müdür planladı. Onay öncesi dizin boştu. Gerçek Geliştirici sonrasında sonuc.txt üretildi. Bağımsız kontrolde 7 bayt ve tam Kiyi 42 eşleşmesi doğrulandı.
- Codex Testçi dosyayı okumak için komut çalıştıramadı. Otomatik onay denetimi reddetti, TEST_HATA geldi ve iş başarısız gösterildi. Köprü durduruldu. Üç deneme sınırı nedeniyle kullanıcı kararı bekleniyor. Canlı test kaydı ../../kiyi-faz12-ornek-son/KiyiBaglanti/status.json.

### Faz 12 — Onaylanan yeni doğrulama yöntemi, deneme 1

- Kullanıcı çalışmayı sürdürmeyi ve yerel başlatıcının teslim dosyalarını diskten okuyup içeriklerini Testçiye sunmasını onayladı. Canlı deneme aynı örnek emir ve deneme dosyasıyla sınırlı. Sistem izinleri değiştirilmeyecek.
- Geliştirici Patron.ps1 içindeki kontrolü, arayüz ve kılavuz açıklamalarını güncelleyecek. Testçi onay akışını, hatalı teslimin reddini ve gerçek örneğin sonucunu doğrulayacak.

- Testçi onayı 12.1–12.3: Chrome dosya adaptörüyle bekleme, onay, iptal, tekrar engeli, üç karakterin aşaması ve hatalı teslim reddi geçti. Gerçek Codex denemesinde boş klasör onaya kadar korundu. Müdür planladı, Geliştirici üretti, Testçi diskten alınan içerikle TEST_OK verdi. Tek sonuc.txt dosyasında Kiyi 42 tam 7 bayt olarak bağımsız doğrulandı. Durum done. Windows klasör seçicisi elle denenmedi. Program çalıştırma bu içerik kontrolünün kapsamı dışındadır.
- Ofisi-Baslat.cmd gerçek kullanıcı ortamında başlatıldı ve ready durumu doğrulandı.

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

### Görev 6 — Deneme 1

- Kullanıcı Faz 6 için Sanal Ofis ve görev atamayı onayladı.
- Geliştirici, `outputs/index.html` içinde dört rolün sorumluluklarını ve listelerini, yeni veya mevcut göreve rol atamayı, değiştirmeyi ve atamayı kaldırmayı ekledi. Sanal Ofis ve Panel aynı yerel kayıtları kullanır. Bu işlem ajan çalıştırmaz.
- Testçi onayı: Chrome'da dört rol, yeni görev, sorumlu değiştirme ve kaldırma doğrulandı. Panel'deki tamamlanma takvime ve ofise yansıdı. Yeniden açılışta iki görev, atamalar ve durumlar korundu.

### Görev 7 — Deneme 1

- Kullanıcı Faz 7 için GOREVLER.md dosyasının canlı takibini onayladı.
- Geliştirici, `outputs/index.html` içindeki Sanal Ofis’e dosya seçimi, iki saniyelik salt okunur kontrol, durum tablosu, son başarılı kontrol zamanı, hata bildirimi ve durdurma ekledi. Dosya kayıtları Panel görevlerinden ayrı tutulur.
- Testçi onayı: Chrome’da dosya seçici yerine test adaptörüyle diskten okunan kopyada 7. görev testte → bitti olarak yenilemesiz güncellendi. Durdurma sonrası yeni değişiklik ekrana yansımadı. Bu test yerel dosya seçiciyi kapsamadı.

### Görev 8 — Deneme 1

- Kullanıcı Faz 8 için Türkçe soru yanıtlama ve Panel notu özetlemeyi onayladı.
- Geliştirici `outputs/index.html` içinde örneklerden Türkçe soruları sınıflandıran yerel TF-IDF ve kosinüs benzerliği modeli, Panel verileriyle sınırlı yanıtlar, örnek soru düğmeleri ve notlardan önemli cümleleri seçen özetleme ekledi. Genel sohbet modeli kullanılmadı.
- Testçi onayı: Çevrimdışı Chrome'da açık görev, bugünkü etkinlik ve not sayısı doğru yanıtlandı. Kapsam dışı soru tanındı. 805 karakterlik not 243 karaktere inerken tarih, yer ve kapasite korundu. Yerel kayıtlar değişmedi.

### Görev 9 — Deneme 1

- Kullanıcı Faz 9 için görev önerisi ve her hava durumu isteğinde ayrı izin akışını onayladı. Testçi dışarıya veri göndermeden deneyecek.
- Kullanıcı ayrıca Müdürün Ankara merkezi (39.9334, 32.8597) için Open-Meteo üzerinden sıcaklık, rüzgâr hızı ve hava kodu alacağı canlı teste izin verdi.
- Geliştirici, outputs/index.html içinde görev önerisi, onay ve iptal adımları ile Sivas varsayılanlı hava durumu seçimini ekledi. Her istek için koordinatlar gösterilir ve yeniden izin istenir.
- Testçi çevrimdışı kontrolleri onayladı. Önizleme ve iptal kayıt oluşturmadı. Çift onay sonrası yeniden açılışta tek görev kaldı. Sivas seçili geldi. İzinsiz istek gözlenmedi. Örnek hava yanıtı ve çevrimdışı durum doğrulandı.
- Ankara bağlantısı kurulamadı. Kullanıcı şehrini Sivas olarak düzelttiği için otomatik izin denetimi Ankara sorgusunu reddetti. Ankara için önceki izni kullanma.
- Kullanıcı Sivas canlı hava durumu testini “Evet” diyerek onayladı. Bu testte yalnızca Sivas merkez koordinatlarıyla Open-Meteo bağlantısı ve Chrome üzerinden uygulama sorgusu sınanacak. İlk istek HTTP 200 döndürdü. Kod 66 genel yağmur olarak gösterildiği için donan yağmur ayrımı düzeltmeye gönderildi.

### Görev 9 — Deneme 2

- Geliştirici donan yağmur ve donan çisenti etiketlerini ayırdı. Testçi onayladı. Chrome'da canlı Sivas sorgusu HTTP 200 döndü. Kaydedilmiş yanıtla aynı değerler gösterildi. Görev, iptal, izin, çevrimdışı hata ve kalıcılık testleri geçti.

### Görev 10 — Deneme 1

- Kullanıcı Faz 10 için yedekleme, son test ve kullanım kılavuzunu onayladı.
- Geliştirici, `outputs/index.html` içindeki Panel'e JSON indirme, dosya ve içerik doğrulama, özet gösterme, vazgeçme ve açık onayla geri yükleme ekledi. Kapsam dışındaki `kisayollar.txt` ve `GOREVLER.md` dosyaları ayrıca belirtiliyor.
- Kullanim.md dört bölümün kullanımını, yedekleri ve izinleri açıklar.
- Testçi onayı: Chrome indirme sonrasında zaman aşımına uğradı ancak inen JSON ayrı profilde geri yüklendi. Tekrar açılışta profil, tema, not, etkinlik, tarihli görev ve rol korundu. Bozuk dosya ve iptal kayıtları değiştirmedi. Dört bölüm ve Windows kısayolları kontrol edildi. Windows dosya seçici elle denenmedi.

### Görev 11.1–11.3 — Deneme 1

- Kullanıcı piksel ofis, altı karakter ve rol listelerine bağlantıyı onayladı. Ahmet müdür, Elif ve Mert geliştirici, Zeynep ve Selin testçi, Deniz hata ayıklayıcı.
- Geliştirici, `outputs/index.html` dosyasına özgün piksel oda çizimini gömdü. Karakterlerin çalışma, yürüme ve kahve molası animasyonlarını, durdurma ve azaltılmış hareket desteğini ekledi. Karakterler ve ekip düğmeleri klavye veya dokunmayla ilgili rol listesine gider.
- Testçi onayı: Chrome’da oda, altı karakterin rol bağlantıları, yürüyüş, mola, duraklatma, azaltılmış hareket ve görev kaydı doğrulandı. 375 ve 390 pikselde yalnız sahne yatay kayıyor. Canlı tablo yerel test adaptörüyle denendi.
