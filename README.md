# SARNIÇ

**Hatırla. Sessiz kal. Hayatta kal.**

SARNIÇ, yükselen suyun ortasında güvenli yolu hatırlamaya dayalı, tek oyunculu bir 2D atmosferik korku ve hafıza bulmacasıdır. Fenerciyi gotik sarnıcın renkli platformlarından geçir ve ışıklı çıkışa ulaştır.

**Sürüm 1.0.0** · Android 8.0+ (ARM64) · Proje sahibi Nisa Hamiş, fiziksel Android telefonda oynanışı ve son APK’nın özel başlatıcı ikonunu doğruladı.

## Oynanış

- Bölüm başında kamera parkuru dolaşır ve her sıradaki güvenli platform bir kez parlar. Gösterim bitince ışık azalır, hareket açılır ve su yükselmeye başlar.
- Sonraki sırada hatırladığın platforma atla. Doğru seçimde aynı sıradaki diğer platformlar batar. İlk yanlış suyu yükseltir ve seni son güvenli noktaya döndürür. İkinci yanlış veya suyun yetişmesi denemeyi bitirir.
- Çıkışa ulaşınca sonuç ve rekor ekranı açılır. **Sonraki Bölüm** ile iki veya üç platformlu sıralar ve dönüşlü koridorlar içeren, ilerledikçe zorlaşan yeni parkurlara geçersin.
- **Tekrar Dene** aynı parkuru baştan açar. Ana menüde **Başla** kayıtlı bölümün başına döner. Tamamlanan en yüksek bölüm rekor olarak cihazda tutulur.

## Kontroller

| Eylem | Android | Unity Editor |
| --- | --- | --- |
| Açılıştan ana menüye geç | Ekrana dokun | Ekrana tıkla |
| Sonraki platforma veya erişilebilir çıkışa atla | Hedefe dokun | Hedefe sol tıkla |
| Duraklat | Sağ üstteki duraklatma düğmesi | Aynı düğme veya Esc |

**Ayarlar** menüsünden sesi açıp kapatabilirsin.

## Unity’de çalıştırma

1. Unity Hub üzerinden **Unity 6000.6.6f1** sürümünü kur. Android için **Android Build Support**, **Android SDK & NDK Tools** ve **OpenJDK** bileşenlerini ekle.
2. Projeyi al ve Unity Hub’da proje kökünü aç.

   ```sh
   git clone --branch main https://github.com/Nisahamis/CisternHorror.git
   ```

3. Unity’nin **Universal 2D URP** paketlerini yüklemesini bekle. [SampleScene](Assets/Scenes/SampleScene.unity) sahnesini aç, **Play**’e bas, açılışa dokun ve menüden **Başla**’yı seç.
4. Mobil görünüm için Game penceresinden Device Simulator’ı ve **Samsung Galaxy S8** profilini seçebilir veya **1080×1920** portre çözünürlüğü kullanabilirsin.
5. APK oluşturmak için **File → Build Profiles** ekranından **Android™** profilini seç ve **Build**’e bas. Profilin tek etkin sahnesi `SampleScene` ve çıktı türü APK’dır.

## Teslim ve kaynaklar

- [APK kurulumu, SHA-256 ve teslim paketleri](TESLIM_NOTLARI.txt)
- [Commit’lerle doğrulanan ekip görevleri](EKIP_GOREVLERI.txt)
- [İçerik kaynakları ve yarışma uygunluğu kontrolü](CREDITS.txt)
- [Türkçe ve İngilizce itch.io tanıtımı](ITCH_IO_ACIKLAMA.md)
- [Unity entegrasyon ve test ayrıntıları](Docs/Ekip_Oyun_Entegrasyonu.md)
