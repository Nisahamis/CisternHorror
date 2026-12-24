# Oynanış ↔ Korku/Arayüz bağlantısı

Oynanış kodu (Yeliz) ile korku/arayüz kodu (Zozan) birbirinin script'ini bilmez.
Aradaki tek bağlantı `Assets/Scripts/Shared/GameEvents.cs` dosyasıdır.

## Oynanış kodunun çağıracağı metotlar

| Ne zaman | Çağrı |
|---|---|
| Bölüm başladığında **ve** ölümden sonra bölüm sıfırlandığında | `GameEvents.RaiseLevelStarted(bolumNo)` (1'den başlar) |
| Doğru tuşa basıldığında | `GameEvents.RaiseCorrectKeyPressed(tus.transform.position)` |
| Yanlış tuşa basıldığında | `GameEvents.RaiseWrongKeyPressed(hataSayisi, tus.transform.position)` (bölümdeki toplam hata: 1 = bariyer, 2 = ölüm) |
| Su seviyesi değiştikçe (her karede olabilir) | `GameEvents.RaiseWaterLevelChanged(0..1)` (0 = başlangıç, 1 = oyuncuya ulaştı) |
| Oyuncu öldüğünde | `GameEvents.RaisePlayerDied(DeathCause.SecondMistake veya DeathCause.Drowned, oyuncu.transform.position)` |
| Çıkışa ulaşıldığında | `GameEvents.RaiseLevelCompleted(bolumNo)` |

## Oynanış kodunun dinleyeceği olaylar

| Olay | Oynanış ne yapmalı |
|---|---|
| `GameEvents.StartGameRequested` | Ana menüde "BAŞLA"ya basıldı: 1. bölümü başlat. |
| `GameEvents.RestartRequested` | Ölüm ekranında "TEKRAR DENE"ye basıldı: bölümü sıfırla, sonra `RaiseLevelStarted` çağır. |
| `GameEvents.ReturnToMenuRequested` | "ANA MENÜ"ye basıldı: bölümü durdur. Sonraki `StartGameRequested` 1. bölümü başlatır. |
| `GameEvents.PauseChanged` (isteğe bağlı) | Oyun duraklatıldı (`true`) / devam etti (`false`). |

Ölüm sırası: `RaisePlayerDied` → canavar saldırır (~1.5 sn) → ölüm ekranı → oyuncu "TEKRAR DENE"ye basar
→ `RestartRequested` → oynanış bölümü sıfırlar → `RaiseLevelStarted`.
Oyuncu öldükten sonra oynanış kodu `RestartRequested` gelene kadar bölümü kendisi sıfırlamamalı.

## Duraklatma

Duraklatınca `Time.timeScale` 0 olur; `Time.deltaTime` kullanan su ve hareket kodu kendiliğinden durur.
Dokunmalar ise durmaz. Tuşa dokunma kodunun başına şunu ekleyin:

```csharp
if (GameEvents.IsPaused) return;
```

## Örnek

```csharp
using CisternHorror;

void OnEnable()  { GameEvents.RestartRequested += ResetLevel; }
void OnDisable() { GameEvents.RestartRequested -= ResetLevel; }

void OnKeyTapped(KeyTile key)
{
    if (key.IsCorrect) GameEvents.RaiseCorrectKeyPressed(key.transform.position);
    else
    {
        mistakes++;
        GameEvents.RaiseWrongKeyPressed(mistakes, key.transform.position);
        if (mistakes >= 2) GameEvents.RaisePlayerDied(DeathCause.SecondMistake, player.position);
    }
}
```

## Test tuşları

Oynanış kodu yokken editörde Play'e basınca test tuşları çalışır:
`1` doğru tuş, `2` yanlış tuş, `3` su +%10, `4` bölümü bitir, `5` boğul.
Oynanış kodu ilk `RaiseLevelStarted`'ı gönderdiği anda test tuşları kendini kapatır.
