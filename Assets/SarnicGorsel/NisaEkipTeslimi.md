# Nisa görsel teslimi ve ekip entegrasyonu

Görsel teslim dalı `gorsel-tasarim`, ekip provası dalı `entegrasyon/nisa-gorsel`. Ekip provası, Zozan’ın `07c2833` ve `cf3706b` commitlerini özgün geçmişleriyle içerir. GitHub’da `korku-arayuz → main` yönünde [PR #1](https://github.com/Nisahamis/CisternHorror/pull/1) açık. `oynanis` dalı inceleme sırasında ortak başlangıç commit’i `22dd411` üzerindeydi. Yeliz’in devam eden yerel çalışmalarının durumu depodan doğrulanamıyor.

## Unity sahneleri

| Sahne | Play Mode’da görülenler |
| --- | --- |
| `SampleScene` | Sarnıç çıkışından alınan açılış görseli, açılıştan Zozan’ın gotik olarak biçimlendirilmiş ana menüsüne geçiş ve ses ayarı. Hazır bölüm üreticisi bağlanana kadar oynama düğmesi devre dışı. |
| `OrtamTest` | Onaylı sarnıç, üç atmosfer, su, yansıma, sis, renkli tuşlar ve referans kamera turu. |
| `NisaParkurTest` | Uzun parkur, iki dönüş, yedi birleşim, büyütülmüş Fenerci, sıralı parlama ve kamera odağı, su/bariyer/kararma efekti ve sona yaklaşınca açılan kapı. |
| `NisaEkranTest` | 1–7 ile açılış, menü, ayarlar, HUD, duraklatma, ölüm/tekrar ve tamamlanma/rekor prefab’larının görsel provası. |
| `NisaEkipTest` | Zozan’ın menü ve korku akışıyla Nisa görsellerinin birlikte provası. **Başla** ile prova açılır. 1 doğru tuş, 2 yanlış tuş, 3 suyu yükseltme, 4 sonuç, 5 boğulma, Esc duraklatma. Bu tuşlar yalnızca bu sahneye bağlıdır. |

## Bağlanan sistemler

- Zozan’ın mevcut `MonsterDirector` rutini görünür su ve sütun arkası bağlantılarını kullanıyor. Canavar saldırısı, korku seviyesi, titreşim, kamera sarsıntısı ve geçici sesler kendi sistemlerinde çalışıyor.
- Zozan’ın mevcut `HorrorUI` denetleyicisi başlama, duraklatma, devam, tekrar, menü ve ses aç/kapat işlevlerini sağlıyor. Nisa’nın çerçeveleri, arka planları, açılış, ayarlar ve rekor görünümleri bu işlevlere bağlandı. Bu sürümde rekor en yüksek bölüm üzerinden gösteriliyor.
- `SarnicEkipSahnesi` ortak `GameEvents` olaylarından tuş, ilk yanlış sisi, su seviyesi, karakterin ölümü ve bölüm sıfırlama görsellerini tetikliyor. Prova kodları normal başlangıç sahnesinde oluşturulmuyor.
- Görsel tuşlar boşta her kare sprite/renk güncellemiyor. Sabit ve döngülü sarnıç sprite efektleri, ışık titreşimine ihtiyaç duymadıklarında trigonometrik hesap yapmıyor. Sprite atlasları, Point örnekleme, 32 PPU kamera ve onaylı çerçeveleme kullanılıyor.
- Ekip provasında rekor ve ses değişiklikleri bellekte kalır. Gerçek oyun tercihleri bölüm ve ses provası tarafından değiştirilmez.

## Cihaz görünümü

Unity Device Simulator’da **Samsung Galaxy S8** portre profiliyle Başla, HUD, duraklatma ve ayarlar akışı dokunma simülasyonuyla kontrol edildi. Yedi bağımsız arayüz ayrıca 1080×1920, Galaxy S8 portre oranı ve 3:4 oranında URP renderıyla denetlendi. Fiziksel Android cihazda FPS, bellek ve dokunma gecikmesi ölçülmedi.

Son Unity 6000.6.6f1 Play Mode turunda beş sahnenin tamamı sıfır Console hatasıyla geçti. Eksik prefab ve script taraması, kamera/kapı kadrajı, sekiz karakter animasyonu, göz yerleşimleri, tuş/su/sis etkileri, menü ve rekor akışı ile prova kayıtlarının yalıtımı doğrulandı. Test komutu Unity menüsünde **Sarnic → Nisa Gorsel Play Mode Dogrulamasi** olarak bulunur.

## Kalan ekip bağlantıları

- Yeliz bölüm üretici ve oynanışını birleştirdiğinde `SarnicEkipSahnesi.GorselleriAta` ile sahnenin tuş, karakter ve geçiş referanslarını verir. Olaylar için [ortak olay sözleşmesi](../Scripts/Shared/OLAYLAR.md), rota odağı ve görsel çağrılar için [görsel entegrasyon notları](NisaEntegrasyon.md) kullanılır. Menüde başlama, bölüm verisi hazır olduğunda `SarnicEkipArayuzu` üzerinden açılır.
- Sonraki bölüm, süre rekoru ve ayrı ses kanalı ayarları ilgili oyun verileri hazır olduğunda görünür hâle getirilebilir. Mevcut ses aç/kapat ile en iyi bölüm kaydı çalışır.
- Fenerci kareleri ve geçici arayüz/efekt çizimleri yarışma için ekip çizimleriyle değiştirilebilir. Zozan’ın geçici canavar çizimi ve sesleri kendi `HorrorConfig` alanlarından değiştirilir. Açılış arka planı mevcut sarnıç sahnesinin renderıdır.
