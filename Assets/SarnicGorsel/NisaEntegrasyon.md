# Sarnıç görsel teslimi

## Parkur ve kamera

- **OrtamTest** onaylı sarnıcın, üç atmosferin ve mevcut kamera turunun referans sahnesidir. **NisaParkurTest** sekiz modülden oluşur. Uzun düz akıştan sağa döner, yatay ilerler ve sola dönerek çıkışa ulaşır. **Görsel Prova** ilk tuş sırasını, bazı efektleri ve kamera turunu otomatik oynatır.
- Yeliz bölümün temasını `SarnicAtmosfer.TemaSec(Eski / Unutulmus / Lanetli)` ile seçebilir. Sahne başına bir global atmosfer ışığı kullanılır. Modülün giriş ve çıkışının yerel +Y yönü ileriye bakar. `yeniModul.Bagla(oncekiModul)` giriş pozunu önceki çıkışa hizalar ve su genişliği eşleşmesini denetler. Rotasyon ve konumu değiştirir, modül ölçeğini korur.
- `IkiTusYuvasi` ve `UcTusYuvasi` sırasıyla iki ve üç boş çocuk Transform içerir. Yeliz seçtiği mevcut renkli tuş prefab’larını bu yuvalara yerleştirebilir. Merkezler arası uzaklık 1,75 dünya birimidir.
- `SarnicCikisKadraj` görsel kökünü kapıya yerleştirin. Inspector’daki **Cikis Gorselleri** dizisine kapının ve yansımasının görsel nesnelerini, **Takip Hedefi** alanına oyuncuyu veya görsel kamera hedefini verin. Çalışma anında hedefi `HedefAta` ile bağlayabilirsiniz. Eşik 4,5 dünya birimidir. Kapı etkileşimini, çarpıştırıcıyı ve tamamlanma mantığını görsel listenin dışında tutun.
- `GozYuvalari` içinde iki su bağlantısı ve bir sütun arkası bağlantısı vardır. Zozan’ın göz görünümünü ilgili Transform’a bağlayın. Mevcut Default sorting düzeninde su katmanı 0, dalga ve su gözü 1, tuş 3, sütun arkasındaki göz 5, sütun 6 sırasını kullanır. Su gözünün konumunu ön plandaki bir dalgayla çakışmayacak biçimde yerleştirin.
- `SarnicGozYuvasi` bu yuvaların ortam türünü, görünüm ölçeğini ve çizim sırasını taşır. `Sec(kamera, oncekiYuva)` aktif kameranın kadrajındaki yuvaları seçer ve varsa önceki yuvadan farklı bir konum kullanır.

## Karakter

- `Assets/Prefabs/NisaGorsel/Fenerci.prefab` oynanış köküne çocuk yapılabilir. Kökün konumu ayak temas noktasıdır. Çizim tuvali 32×40 piksel ve 32 PPU, tuş çizim alanı 40×40 pikseldir. Çizim sırası 5, fenerin 2D ışığı gölgesizdir.
- Yeliz görsel durumu `SarnicKarakterGorseli.Goster(Poz)` ile bildirir. `Bekle`, `Kuzey`, `Guney`, `Dogu` ve `Bati` döngüdür. `Zipla`, `Inis` ve `Olum` son karede kalır. Aynı pozu açıkça başlatmak için ikinci parametreye `true` verin. Yön değişiminde hareket pozunu, temas anında inişi, olay sonunda sıradaki pozu iletin.
- `Ayak` ve `ElIsigi` Transform’ları görsel bağlantılardır. Takım çizimleri hazır olduğunda `Fenerci` animasyonlarının `Cizim` sprite karelerini değiştirin. Ayak pivotunu ve **ElIsigi** eğrilerini yeni çizime göre kontrol edin.

## Görsel efekt çağrıları

- `GorselGecis` prefab’ını sahneye yerleştirin. `OrtamAta(atmosfer, suYuzeyi)` çağrısına atmosferi ve yükselme için ayrılmış görsel kökü verin. Yükselme kökünde mevcut su yüzeyi/dalga sprite’ları kullanılabilir. Normal su, zemin ve fizik nesneleri kendi köklerinde kalır.
- Bölüm başındaki sıralı tuş listesini `RotaGoster(sira)` ile iletin. Gösterim süresince global ışığın seviyesi yumuşak geçiş yapar. `RotaGosteriliyor` ile gösterimin bitişini izleyebilir, `RotayiDurdur()` ile iptal edebilirsiniz.
- `RotaOdagiDegisti` parlayan tuşun Transform’unu ve odak sona erdiğinde `null` iletir. Test kamerası bu olayı izler. Oynanış kamerası odak gösterimini kendi takip denetiminde tüketebilir.
- `MekanikTusGorseli.Bas()` onaylı basılı tuş karesine ve kısa bir renk tepkisine geçer. `Batir()` basılı kareden batma karesine geçer ve opaklığı kademeli düşürür. `Goster(Durum.Normal)` yeniden kullanılacak tuşu başlangıç durumuna alır. `Goster(Durum)` Inspector ve anlık gösterim için de kullanılabilir.
- Oynanışın ilk yanlış seçim olayından `IlkYanlis()`, su seviyesi değişiminden `SuSeviyesi(0–1)` çağrılır. Bölüm başına bir sis tetiklemesi kabul edilir. `BolumGorselleriniSifirla()` gösterim, sis ve su durumunu sıfırlar.
- Sahne veya bölüm değişiminden önce `Karart(true)` çağırın. `KararmaTamamlandi` sonrasında bölümünüzü yükleyip `Karart(false)` çağırın. Sahne değişiminde devam eden bir kararma için aynı prefab örneğinin ömrünü entegrasyon sahibi yönetir. Kararma ve sis kendi Canvas katmanlarında giriş olaylarını engellemez.

## Arayüz

`Assets/Prefabs/NisaGorsel` altında ayrı Canvas prefab’ları bulunur. Açılış `Acilis`, ana menü `AnaMenu`, ayarlar `Ayarlar`, oyun içi HUD `OyunHUD`, duraklatma `Duraklatma`, ölüm ve tekrar `OlumTekrar`, tamamlanma ve rekor `BolumTamamlamaRekor` adını taşır.

- Zozan mevcut tek EventSystem üzerinden görsel prefab’ları açabilir. Inspector’dan `Button.onClick` ve `Slider.onValueChanged` bağlanır. HUD ve rekor prefab’larında `BolumDegeri`, `SureDegeri`, `RotaDegeri` ve `RekorDegeri` adlı Text alanları bulunur. Gösterilen değerler taslak metindir. Test sahnesinde 1–7 ile ekranlar arasında geçilir.
- UI referansı 1080×1920, genişleyen Canvas ölçeği ve `Screen.safeArea` bağlantısı kullanır. Mevcut Pixel Perfect Camera 288×512 ve 32 PPU ile ayrı çalışır.
- `NisaVekil.spriteatlas` karakter kareleri, panolar, arka planlar ve sis yer tutucusunu ayırır. Kareler 32 PPU, Point filtreli ve mipmap’sizdir. Mevcut sarnıç atlası başka görselleri taşımaya devam eder. Ekran metinleri Unity’nin yerleşik düzenlenebilir yazı bileşeniyle oluşturulur.
- **Yarışma teslimi için değiştirilecekler.** `Assets/Sprites/NisaVekil` içindeki Fenerci kareleri, ekran arka planları, çerçeve, arma ve ilk yanlış sis çizimi değiştirilebilir taslaklardır. Takımın kendi çizimlerini aynı sprite bağlantılarına yerleştirin. Zozan’ın göz görseli için boş bağlantı noktaları hazırdır.

## Yeniden doğrulama

Unity menüsünden **Sarnic → Nisa Gorsel Play Mode Dogrulamasi** çalıştırılır. Sahneler sırayla Play Mode’a girer. Konsol `[NISA]` etiketli kontrolleri gösterir. Render örnekleri `Logs/NisaGorsel` klasörüne kaydedilir.

## Teslim doğrulaması

| Alan | Unity 6000.6.6f1 Play Mode sonucu |
| --- | --- |
| OrtamTest | Üç tema, mevcut 32 PPU Pixel Perfect Camera ve üç takip kadrajı doğrulandı. |
| NisaParkurTest | Sekiz modülün yedi birleşimi denetlendi. 462 su karosunda aynı merkezi paylaşan karo bulunmadı. Açık kesitlerin her iki yanında yedi su karosu doğrulandı. Düz rota, sağ dönüş, sol dönüş ve çıkış kadrajları render edildi. Dönüşte kullanılan mevcut dalga kareleri dünya ekseninde hizalandı. Kapı ve yansıma son yaklaşımda birlikte açıldı. |
| Karakter ve efektler | Sekiz Animator durumu ve bağlı sprite kareleri doğrulandı. İkili ve üçlü sıradaki beş tuş, rota parlaması ve ışık geçişi, basma, batma, su yükselmesi, ilk yanlış sisi ve tam ekran kararma denetlendi. |
| NisaEkranTest | Yedi prefab 1080×1920, Galaxy S8 portre oranı 1440×2960 ve 1200×1600 oranlarında render edilir. |
| SampleScene | Boş mavi kamera varsayılanı yerine onaylı OrtamTest çıkış kadrajı açılışın arka planı olarak kullanılır. |

Görsel doğrulama Unity Editor’da yapıldı. Fiziksel Android cihazda çentik, dokunma ve performans profili ölçülmedi. Takım çizimlerinin yer tutuculara yerleştirilmesi ve görsel çağrıların Yeliz ile Zozan’ın sistemlerinden bağlanması teslim sonrası entegrasyondur.
