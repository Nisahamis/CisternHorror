# Sarnıç · Sinematik görsel revizyon

İnceleme dalı `gorsel/sinematik-revizyon`. Başlangıç noktası GitHub’daki ekip entegrasyonu `7d9488c`. Zozan’ın `korku-arayuz` dalı `cf3706b`, Yeliz’in yayımlanmış `oynanis` dalı `22dd411`. GitHub’daki `main` ucu `09b213a`, Zozan’ın PR #1 merge commit’i. Aynı ekip commitleri entegrasyon tabanında mevcut.

## Sanat yönetimi

- Taşlar koyu arduvaz, aşınmış harç ve kırık köşe ayrıntılarıyla yeniden çizildi. Sütunlarda çatlak, oluk ve yıpranmış metal kuşaklar var. Modüllere duvar boyunca, geçiş açıklığının dışında kabartma, zincir, köklü parmaklık ve kırık heykel nişleri yerleştirildi.
- **Eski** kehribar ışığı bronz adak ve zincirlerle birleştiriyor. **Unutulmuş** yeşil ışık, köklerle kaplanmış parmaklık ve yoğun bitki kullanıyor. **Lanetli** soğuk ışık, sis, çatlamış heykel ve karanlık niş kullanıyor. Varyasyonlar ortak yürüme ve kamera geometri düzenine bağlı.
- Mineral platformların beşi de özgün işarete sahip. Kırmızı üçgeni, mavi baklavayı, yeşil çatallı kökü, sarı artıyı ve mor açık kemeri kullanır. Taş tabla, bronz çerçeve ve paslı alt kızaklar normal, basılı ve batmış karelerde çizildi.
- Fenerci’nin sekiz Animator durumu yeni kumaş, yıpranmış pelerin, kapüşon ve bronz fener karelerini kullanıyor. Bekleme nefes hareketi, fenerin poz eğrileri, yanlış seçimde kısa piksel titreşimi ve ölümde sönen ışık ayrı görsel tepkiler. Ayak, el ışığı ve oynanış bağlantıları aynı prefab üzerinden kullanılabilir.
- Koyu su karoları, seyrek dalga parlaması ve yeniden kullanılan su halkaları farklı derinlik katmanları oluşturuyor. Damla, tuş, ilk yanlış ve ölüm olayları halka havuzunu kullanıyor. Kapı ve yansımasının son yaklaşım kadrajı korunuyor.

## Ekranlar ve kullanım

- Açılışta özel SARNIÇ piksel logosu, kemer perspektifi, Fenerci, kayan sis, su yankısı, kısa göz parlaması ve yavaş kadraj hareketi var. Başla açılışı karartarak ekip menüsüne geçer.
- Menü, ayarlar, HUD, duraklatma, ölüm ve sonuç ekranları bronz çerçeve ve fildişi yazı düzenini paylaşır. Yeni **Nasıl oynanır** kartı ekip menüsünden açılır. Animasyonlu dokunma tepkileri ve kısa panel belirmeleri ölçek ve opaklıkla çalışır.
- **OrtamTest** üç tema ve referans sarnıç. **NisaParkurTest** dönüşler, ışık bölgeleri, tuşlar, karakter ve çıkış. **NisaEkranTest** 1–8 ile ayrı ekranlar. **NisaEkipTest** ekip menüsü, HUD, yanlış seçim, su, göz ve ölüm bağlantısı. **SampleScene** açılış ve ana menü geçişi.

## Teknik kararlar

- Dünya karoları 32×32, renkli platformlar 40×40 ve karakter kareleri 32×40 kaldı. Mevcut sprite GUID’leri, animasyon referansları ve 32 PPU Pixel Perfect Camera düzeni kullanılıyor.
- Revizyon logoları, motifler ve efekt sprite’ları Nisa atlasına eklendi. Su halkaları sekiz SpriteRenderer’lık sabit havuzu ve mevcut dalga materyalini kullanır. Boş havuz elemanlarının çizimi kapalıdır. Dekor varyasyonları gerçek zamanlı ek ışık üretmez. İki ek mum ışığı yalnızca parkur prova sahnelerindedir.
- Modül çarpıştırıcıları ve ekip oynanış, canavar veya ses script’leri değiştirilmedi. Normal oyun ile test ayrımı önceki entegrasyonun sahne işaretleyicileriyle sürüyor.

## Yarışma ve entegrasyon teslimi

Bu dal inceleme amaçlı sanat taslakları içerir. Harici hazır görsel veya font paketi kullanılmadı. Ekip üretimiyle yenilenmesi gerekenler: taş ve sütun karoları, bronz adak/zincir, köklü parmaklık ve kırık heykel nişleri, beş platformun durum kareleri, Fenerci ve fener animasyon kareleri, su yüzeyi ve halka efektleri, açılış resmi, SARNIÇ logosu, sis ve göz katmanları, menü/sonuç zeminleri ve UI çerçevesi. Taslak kaynağı `Tools/sarnic_gorsel_taslak.py`. Ekip üretimi PNG’ler aynı dosya adları, pivotlar ve ölçülerle yerleştirilirse prefab bağlantıları korunur.

Yeliz’in bölüm üretimi yayımlandığında rota odağı, platform batması ve hareket kaynaklı su halkaları mevcut görsel olaylarla beslenebilir. Süre ve sonraki bölüm UI alanları gerçek oynanış verisi bekliyor. Zozan’ın canavar ve ses yer tutucuları mevcut `HorrorConfig` üzerinden ekip tarafından değiştirilir.

## Doğrulama ve görsel karşılaştırma

Unity 6000.6.6f1 ve URP 2D üzerinde beş sahne sıfır Play Mode Console hatasıyla tamamlandı. Eksik prefab veya script taramasında hata bulunmadı. Sekiz animasyon durumu, yedi parkur birleşimi, 462 su karosu, çıkış görünürlüğü, göz yuvaları, ortak tuş/su/ölüm olayları, sonuç ekranı ve prova kayıt yalıtımı doğrulandı.

Sekiz ekran 1080×1920, 1080×2400 ve Galaxy S8 1440×2960 portre oranlarında Unity renderıyla incelendi. Device Simulator’da Galaxy S8 profiliyle açılıştan ana menüye ve Nasıl oynanır kartına dokunarak geçildi. Fiziksel Android cihazda FPS, bellek ve gecikme ölçülmedi.

`Logs/NisaRevizyon` altında önceki renderlar `Once`, yeni renderlar `Sonra` klasöründe. İki arayüz karşılaştırması, parkur önce/sonra panosu, üç atmosfer panosu ve Galaxy S8 ekran seçkisi aynı klasörde. Açılıştaki hareketli göz katmanı ayrıca ayrı bir kareye alındı. Ayrıntılı Play Mode kaydı `Unity-Teslim.log`.
