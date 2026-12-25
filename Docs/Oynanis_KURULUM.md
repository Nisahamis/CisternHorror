# Oynanış scriptleri: kurulum ve kullanım (sürüm 2)

Tüm kodlar `Assets/Scripts/Gameplay/` içinde, `Sarnic` namespace'inde. Unity 2022.3 ve Unity 6 ile çalışır.
Sürüm 2'de yeni: rota gösterimi, karanlıkta hafıza, dönüşlü koridorlar, yeni zorluk kademeleri, yaratık noktaları.

## 1. Projeye ekleme

1. Unity Hub > New Project > **2D (URP)** ya da **2D** şablonu.
2. `Assets/Scripts/Gameplay` klasörünü projenin `Assets` klasörüne kopyala (eski sürüm varsa üstüne yaz).
3. File > Build Settings > **Android** (ya da iOS) > Switch Platform.
4. Player Settings > Resolution and Presentation > Default Orientation: **Portrait**.
5. Game penceresinde dikey bir telefon çözünürlüğü seç (ör. 1080x1920).

## 2. Hemen test

1. Yeni boş bir sahne aç (Main Camera kalsın).
2. Create Empty > adı `Game`.
3. `Game` objesine **GameManager**, **DebugHUD** ve (yaratık testi için) **MonsterPresencePlaceholder** ekle.
4. Play'e bas. Tıklamak = dokunmak.

Eksik olan her şey otomatik oluşur: kare tuşlar, gri sütunlar, platform, sarı çıkış, su, karanlık katmanı, ekran karartma, kamera takibi, yuvarlak karakter.
Scene penceresinde yaratık noktaları renkli dairelerle görünür (mavi su, gri sütun arkası, kırmızı köşe).

## 3. Bir bölümün akışı

1. **Rota gösterimi:** karakter başlangıçta bekler, sarnıç nispeten aydınlıktır. Kamera satır satır ilerler (dönüşleri de takip eder), her satırda sadece doğru tuş kısa süre parlar.
2. Çıkışa varınca ekran kararır, kamera başlangıca döner, ekran açılır.
3. **Işıklar söner** (titreyerek). Sadece karakterin etrafında küçük bir ışık kalır; bir sonraki satırın renkleri okunur.
4. Su yükselmeye başlar, kontrol açılır.
5. Oyuncu ölürse rota **tekrar gösterilmez**, aynı dizilim karanlıkta baştan denenir. **3 ölümden sonra** rota bir kez daha gösterilir.
6. Çıkışa ulaşınca ışık gelir, yeni ve daha zor bölüm üretilir.

| Olay | Ne oluyor |
|---|---|
| Sonraki satırdaki tuşa dokunma | Karakter zıplar. Sadece bir sonraki satır seçilebilir. |
| Doğru tuş | Aynı satırdaki diğer tuşlar suya düşer. |
| 1. yanlış | Su aniden yükselir, yanlış tuş batar, karakter son güvenli yere geri zıplar. Korku yoğunluğu artar. |
| 2. yanlış | Ölüm (`DeathType.Monster`). |
| Su %100 | Ölüm (`DeathType.Water`). |

## 4. Zorluk (GameManager > Difficulty)

Satır sayısı her bölümde 1 artar (3'ten başlar, en fazla 12). Kademe satır sayısına göre belirlenir:

| | Kolay (3-4 sıra) | Orta (5-7 sıra) | Zor (8+ sıra) |
|---|---|---|---|
| Sıra başına tuş | 2 | 2 | 2-3 (%35 ihtimalle 3) |
| Kamera ilerleme (sn/sıra) | 1.0 | 0.75 | 0.55 |
| Doğru tuşun parlaması (sn) | 0.9 | 0.6 | 0.35 |
| Koridor | Düz | Tek dönüş | 2-3 dönüş |
| Su (sn/sıra) | 3.0 | 2.4 | 1.8 |
| Karanlık bölge | Yok | Yok | %35 ihtimal (parlama yarı süre) |
| Korku yoğunluğu | 0.3 | 0.6 | 1.0 |

12 sıraya ulaşınca her yeni bölümde su biraz daha hızlanır (en az 1.4 sn/sıra). Hepsi Inspector'dan oyun testinde değiştirilebilir. Test için `Random Seed` kapatılırsa her bölüm hep aynı gelir.

## 5. Ekip arkadaşları için

### Zozan (yaratıklar, korku, ses, arayüz)

Yaratık sistemi senin. Oynanış tarafı sana **nerede** ve **ne zaman uygun** olduğunu veriyor:

- `GameManager.Instance.builder.SpawnPoints`: yaratıkların belirebileceği noktalar. Her birinde `position`, `type` (`Water` suyun içi, `Column` sütun arkası, `Corner` dönüş köşesi), `nearRow`, `facing` (koridora bakan yön), `darkZone`. Hiçbiri tuşun ya da platformun üstünde değil.
- `builder.SpawnPointsAhead(gm.CurrentRow, 4)`: oyuncunun önündeki 4 satıra yakın noktalar.
- `gm.PlayerPosition`, `gm.CurrentRow`, `gm.State`, `gm.Mistakes`.
- `gm.ScareIntensity` (0..1): bölüm zorluğu + ilk hatadan sonra artış. Görünme sıklığı/yakınlığı buna bağlanabilir.
- `gm.IsShowingRoute`: rota gösteriliyor. Bu sırada efektler tuş parlamalarını örtmemeli.
- `GameEvents.PreviewScareSlot(merkez, satır, süre)`: rota gösterilirken **iki parlama arasındaki** güvenli an. Sudan yaratık, titreyen meşale, fısıltı buraya. Bu sürede hiçbir tuş parlamaz.
- `gm.darkness.Flicker()`: meşaleleri bir anlığına söndürüp yakar.

Örnek:

```csharp
using Sarnic;
using UnityEngine;

public class HorrorDirector : MonoBehaviour
{
    void OnEnable()
    {
        GameEvents.PreviewScareSlot += OnSlot;
        GameEvents.WrongTile += OnWrong;
        GameEvents.PlayerDied += OnDied;
        GameEvents.LightsOut += OnLightsOut;
    }
    void OnDisable()
    {
        GameEvents.PreviewScareSlot -= OnSlot;
        GameEvents.WrongTile -= OnWrong;
        GameEvents.PlayerDied -= OnDied;
        GameEvents.LightsOut -= OnLightsOut;
    }
    void OnSlot(Vector3 center, int row, float seconds) { /* sudan yaratık ya da GameManager.Instance.darkness.Flicker() */ }
    void OnWrong(Tile tile, int mistakes) { /* yüksek tuş sesi; mistakes==1 ise kalp atışı hızlansın */ }
    void OnDied(DeathType type) { /* Water: sudan canavar, Monster: arkadan saldırı + jumpscare */ }
    void OnLightsOut() { /* ışık sönme sesi */ }
}
```

`MonsterPresencePlaceholder` sadece örnek: arada bir oyuncunun önündeki bir noktada oyuncuya bakan iki göz belirir. Kendi sistemin hazır olunca onu sil.

Tüm olaylar: `LevelStarted`, `AttemptStarted`, `LevelCompleted`, `RoutePreviewStarted(tekrarMı)`, `SafeTileRevealed`, `PreviewScareSlot`, `RoutePreviewEnded`, `LightsOut`, `DarknessChanged`, `PlayerJumped`, `TileStepped`, `CorrectTile`, `WrongTile`, `TileSank`, `WaterChanged`, `WaterSurge`, `PlayerDied`.

Menüler: `SetPaused(true/false)`, `RestartAttempt()`, `NextLevel()`, `GameManager.BestLevel`, `water.SecondsLeft`. Butonla devam istenirse `Auto Restart After Death` / `Auto Next Level` kapatılır. Ölüm bekleme süresi (`Death Restart Delay`, 2,5 sn) canavar animasyonuna göre ayarlanır.

### 2. kişi (çizim, ortam)

`Game` objesindeki **LevelBuilder**:

- `Color Sprites` (sıra Red, Green, Blue, Yellow, Purple), `Tile Prefab`, `Start Platform Prefab`, `Exit Prefab`, `Column Prefab`.
- Koridor sağa/sola dönebilir. Duvarlar için `builder.RowCenters` ve `builder.RowDirections` (her satırın merkezi ve yönü), sütunlar için `builder.ColumnPositions` kullanılabilir.
- Karanlık: yer tutucu, ortası delik siyah bir katman. URP 2D ışıklarıyla yapılacaksa `DarknessController > Use Placeholder Overlay` kapatılır, ışıklar `GameEvents.DarknessChanged` (0 aydınlık, 1 karanlık) ile ayarlanır.
- Sorting Order düzeni: su -10, platform 0, tuş 1, sütun 2, karanlık 50, çıkış 55, karakter 60, parlayan tuş 70, ekran karartma 1000. Kendi karakterin karanlıkta görünsün diye 60 olmalı.
- Karakter: sahneye kendi Player objeni koyup **PlayerController** ekle. Animator verilirse zıplarken `IsJumping` (bool) ayarlanır.

## 6. Dosyalar

| Dosya | Görev |
|---|---|
| GameManager.cs | Akış: rota gösterimi, ışık sönmesi, kurallar, ölüm, tekrar izleme, bölüm geçişi, rekor |
| LevelGenerator.cs | Seed ile bölüm üretimi: satırlar, dönüşler, karanlık bölgeler |
| DifficultySettings.cs | Kolay / Orta / Zor kademeleri |
| LevelData.cs | Bölüm verisi |
| LevelBuilder.cs | Dönüşlü koridoru, sütunları ve yaratık noktalarını kurar |
| MonsterSpawnPoint.cs | Yaratık noktası verisi |
| Tile.cs | Tuş: basılma, parlama, sallanma, batma |
| PlayerController.cs | Dokunmatik kontrol ve zıplama |
| WaterController.cs | Yükselen su |
| CameraFollow.cs | Dikey ekran kamerası, koridor yönünde takip, rota gösteriminde elle sürüş |
| DarknessController.cs | Aydınlık/karanlık, karakter ışığı, titreme |
| ScreenFader.cs | Ekran karartma |
| GameEvents.cs | Ekip için olaylar |
| MonsterPresencePlaceholder.cs | Yaratık testi (Zozan'ın sistemi gelince silinir) |
| Placeholder.cs | Yer tutucu sprite'lar |
| DebugHUD.cs | Test yazısı |
