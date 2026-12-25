# Sarnıç · Gerçek oyun entegrasyonu

**Başlangıç sahnesi** `Assets/Scenes/SampleScene.unity`. Unity 6000.6.6f1’de bu sahneyi açıp Play’e basın. Açılış ekranına dokunun, ana menüde **Başla** ve bölüm sonunda **Sonraki Bölüm** düğmesini kullanın. Bu sahnede klavye provası, DebugHUD ve oynanış testine ait örnek canavar bileşeni etkinleşmez. Galaxy S8 için Game sekmesinden Simulator ve Samsung Galaxy S8 profili seçilebilir. Güncel kullanıcı adımları [README’de](../README.md), APK teslim bilgileri [teslim notlarında](../TESLIM_NOTLARI.txt) bulunur.

## Ekip kaynakları

- Yeliz’in [PR #2](https://github.com/Nisahamis/CisternHorror/pull/2) dalı `Sarnic/yeliz` üzerinde `565abe5` ve `4a3a83c`. Bölüm üreticisi, üç zorluk kademesi, ikili/üçlü satırlar, sağ/sol dönüşler, kamera ve rota gösterimi, dokunma ve zıplama, su zamanlayıcısı, iki yanlış ve aynı seed ile tekrar deneme bu çalışmadan geliyor.
- Nisa’nın onaylı görselleri `6b1a783`, entegrasyonun önceki tabanı `e0bf9e9`. Mevcut dokular, karakter, ekran tasarımları ve 32 PPU portre kamera düzeni kullanılıyor.
- Zozan’ın korku, ses, gözler, saldırı, ana menü/HUD ve kayıt akışı `cf3706b` üzerinden korunuyor. GitHub’da PR #2 incelemeden önce `main` üzerinde `4c36df1` ile birleştirilmişti. Oynanış teslimi GitHub’daki `entegrasyon/nisa-gorsel` dalında.

## Bağlantılar ve davranış

- Yeliz’in `LevelBuilder` ürettiği satırlar oynanışın konum kaynağı. Görsel katman bu rotayı onaylı su ve taş karolarıyla kaplar. Var olan sütun, mum, sis, kapı ve yansıma prefab’larını kullanır. Atmosfer bölümle Eski, Unutulmuş ve Lanetli olarak ilerler.
- Oynanış olayları mevcut köprüyle menü, ses, canavar ve HUD’a gider. Rota gösterimi kamera ve doğru platform parlamalarını, girişler platform ve karakter animasyonlarını, ilk hata suyu ve önceden onaylı sis bariyerini tetikler. Göz konumları üreticinin su ve sütun noktalarından gelir.
- Ölüm ekranındaki tekrar aynı bölüm verisini ve tuş nesnelerini sıfırlar. Sonuç ekranındaki sonraki bölüm düğmesi üreticiyi yeniden çalıştırır. Rekor tamamlanan en yüksek bölümdür. Ayarlar Zozan’ın mevcut ses aç/kapat işlevini kullanır.
- `Sarnic/Test Sahnesini Kur` bağımsız Yeliz provası oluşturabilir. Bu prova üretim derleme listesine eklenmez. Görsel prova sahneleri önceki işlevleriyle durur.

## Doğrulama

- `Sarnic > Gercek Oyun Play Mode Dogrulamasi` gerçek başlangıç sahnesini açar ve menüden yedi bölüm oynar. İlk yanlışta su yükselmesi, geri dönüş ve sis; ikinci yanlışta arkadan saldırı; süre bitiminde sudan saldırı ve her iki ölümde aynı parkura dönüş sınanır. Koşu aynı zamanda tuşların parlamasını, dokunmayı, parkur dekorunu, üç atmosferi, göz yuvalarını, çıkışı, sonuç ekranını ve rekoru denetler. Üretici ayrıca 640 bölüm/seed örneğinde güvenli satır dizilimi için kontrol edilir.
- Samsung Galaxy S8 Simulator’da açılış, ana menü, rota, platforma dokunma, duraklatma ve ayarlar elle denendi. Son otomatik koşu hem Galaxy S8 Simulator hem Game View 1080×1920 portre profilinde yedi bölümü geçti. İki koşuda da Play Mode Console hata sayısı sıfırdı ve kontrol edilen sahne nesnelerinde eksik prefab veya script bulunmadı. Test koşusu mevcut rekor ve ses ayarını sonunda geri yükler.
- Başlangıçtaki arka plan otomasyonunda Unity’nin derleme sonrası alanı yeniden yüklemesi ve odaksız giriş yönlendirmesi testleri kesiyordu. Otomatik koşu test süresince giriş odağı davranışını ayarlar ve Unity’nin etkileşimli Game View’ında da yeniden çalıştırılabilir.
- Fiziksel Android cihaz çalıştırması, donanım titreşimi ve cihaz performansı bu doğrulamanın dışında kaldı. İki Zozan prova dosyası Unity 6.6’da mevcut `DEVELOPMENT_BUILD` kullanımına ilişkin derleme uyarısı veriyor.
