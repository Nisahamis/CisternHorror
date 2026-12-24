# OrtamTest görsel seti

Bu klasördeki bileşenler yalnızca çizimi yönetir. Temas, rota seçimi, engel davranışı veya karakter kontrolü içermez.

## Sahne

- `Assets/Scenes/OrtamTest.unity` içinde `Işık/Global Light 2D` üzerindeki **Sarnic Atmosfer** bileşeninden Eski, Unutulmus veya Lanetli temasını seçin. Sis, yosun, dalga, yansıma, bariyer, parlaklık, gölge, titreşim ve hız ayrı ayarlanır. Her efekt prefab’ında yerel yoğunluk da vardır. Hareket Play Mode’da başlar.
- Ana sahnede bir adet global ışık kullanın. Modüller kendi global ışığını eklemez. Hız ve yoğunluk ayarları görseldir.
- **Modul Ornekleri** kapalı başlar. Scene görünümünde grubu açıp F ile odaklanın. Ana kadrajın sağında dönüş örneklerini ve beş rengin üç durumunu görebilirsiniz. Deneme bitince grubu kapatın.
- 288×512 referans, 32 PPU ve Point örnekleme kullanılır. 1080×1920 hedefte ölçek 3,75 kat olur. Başka oranlarda tam kadraj korunur ve kenarlarda boşluk olabilir. Bu seçim cihaz yönünü veya proje ayarlarını değiştirmez.

## Modüller

`Assets/Prefabs/Sarnic` içinde DuzKoridor 9×8, SagDonus ve SolDonus 9×9 karodur. Su genişliği 7 karodur. Kose tek karoluk taş uçtur. SarnicModul.giris ve cikis açık kenarların merkezlerini gösterir. Yeni modülün girişini önceki çıkışla aynı konuma ve rotasyona getirin. Yerel +Y ileri yöndür. Kuru platformlar, kapı ve yansıma ayrı yerleştirilir. Çıkış kapısı suyun üst ucundadır.

Tuşlar 40×40 piksellik bir alan kullanır. Örnek satırlarda merkezler 1,75 birim aralıklıdır. MekanikTusGorseli.durum alanı ya da Goster(Durum) yalnızca kareyi değiştirir. Otomatik tetikleme yoktur.

KarakterYuvasi altındaki Vekil çizimini ekip sprite’ıyla değiştirin. Ayak ve ElIsigi boş bağlantı noktalarıdır. Yeni gövde ölçülerine göre gölgeyi kontrol edin.

## Sanat teslimi

GotikTaslak klasöründeki tüm çizimler geçicidir. Tek sprite, 32 PPU, Point, mipmap kapalı ve saydam PNG kullanın. Karo 32×32 pikseldir. Daha büyük parçaların ölçülerini ve merkez pivotlarını koruyun. Aynı dosya adını kullanırken .meta dosyasını koruyun. Farklı dosyalarda prefab SpriteRenderer alanını, animasyon karelerini ve tuşların üç sprite alanını güncelleyin. Yeni klasör kullanırsanız atlas içeriğini de güncelleyin.

