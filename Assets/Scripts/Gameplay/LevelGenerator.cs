using System;
using System.Collections.Generic;

namespace Sarnic
{
    /// <summary>
    /// Procedural bölüm üretimi. Aynı (levelNumber, seed) her zaman aynı bölümü verir.
    /// Belirler: satır sayısı, satır başına tuş, renkler, güvenli tuş, koridor dönüşleri,
    /// karanlık bölgeler, su ve rota gösterim süreleri.
    /// </summary>
    public static class LevelGenerator
    {
        static readonly int ColorCount = Enum.GetValues(typeof(TileColor)).Length;
        const int MinRowsPerSegment = 2;
        const int MaxRowsPerSideSegment = 3; // dikey ekranda yatay koridor kısa kalmalı

        public static LevelData Generate(int levelNumber, int seed, DifficultySettings d)
        {
            var rng = new Random(seed);
            int rowCount = d.RowsFor(levelNumber);
            DifficultyTier tier = d.TierFor(rowCount);

            var level = new LevelData
            {
                levelNumber = levelNumber,
                seed = seed,
                tierName = tier.name,
                waterStart = tier.waterStart,
                surgeAmount = d.firstMistakeSurge,
                previewSecondsPerRow = tier.previewSecondsPerRow,
                flashSeconds = tier.flashSeconds,
                darkZoneFlashMultiplier = d.darkZoneFlashMultiplier,
                scareIntensity = tier.scareIntensity
            };

            // ---- Koridor parçaları: Yukarı, Yan, Yukarı, Yan ... ----
            int turns = rng.Next(tier.minTurns, tier.maxTurns + 1);
            while (turns > 0 && rowCount < (turns + 1) * MinRowsPerSegment) turns--;
            level.turns = turns;

            int segmentCount = turns + 1;
            var segRows = new int[segmentCount];
            var segDirs = new CorridorDir[segmentCount];
            int remaining = rowCount;
            for (int s = 0; s < segmentCount; s++) { segRows[s] = MinRowsPerSegment; remaining -= MinRowsPerSegment; }

            // Yan parçalara en fazla 3 satır, kalanı yukarı parçalara.
            for (int s = 1; s < segmentCount && remaining > 0; s += 2)
                if (rng.NextDouble() < 0.5) { segRows[s]++; remaining--; }
            var upSegments = new List<int>();
            for (int s = 0; s < segmentCount; s += 2) upSegments.Add(s);
            while (remaining > 0)
            {
                int s = upSegments[rng.Next(upSegments.Count)];
                segRows[s]++; remaining--;
            }

            // Yan yönler: merkezden çok uzaklaşmasın diye zikzak.
            int sideOffset = 0;
            for (int s = 0; s < segmentCount; s++)
            {
                if (s % 2 == 0) { segDirs[s] = CorridorDir.Up; continue; }
                bool right = sideOffset < 0 || (sideOffset == 0 && rng.NextDouble() < 0.5);
                segDirs[s] = right ? CorridorDir.Right : CorridorDir.Left;
                sideOffset += right ? segRows[s] : -segRows[s];
            }

            // Karanlık bölgeler (ilk parça her zaman normal).
            var segDark = new bool[segmentCount];
            for (int s = 1; s < segmentCount; s++) segDark[s] = rng.NextDouble() < tier.darkZoneChance;

            // ---- Satırlar ----
            var palette = new List<int>(ColorCount);
            int lastSafe = -1, sameSafeStreak = 0;
            for (int s = 0; s < segmentCount; s++)
            for (int k = 0; k < segRows[s]; k++)
            {
                int count = rng.NextDouble() < tier.threeTileChance ? 3 : 2;

                // Bir satırda aynı renk iki kez olmasın: oyuncu renkleri ezberleyebilsin.
                palette.Clear();
                for (int i = 0; i < ColorCount; i++) palette.Add(i);
                for (int i = palette.Count - 1; i > 0; i--)
                {
                    int j = rng.Next(i + 1);
                    (palette[i], palette[j]) = (palette[j], palette[i]);
                }

                var row = new RowData { colors = new TileColor[count], direction = segDirs[s], darkZone = segDark[s] };
                for (int c = 0; c < count; c++) row.colors[c] = (TileColor)palette[c];

                // Güvenli tuş aynı sütunda 3 kez üst üste gelmesin.
                int safe = rng.Next(count);
                if (safe == lastSafe && sameSafeStreak >= 2)
                    safe = (safe + 1 + rng.Next(count - 1)) % count;
                sameSafeStreak = safe == lastSafe ? sameSafeStreak + 1 : 1;
                lastSafe = safe;
                row.safeIndex = safe;

                level.rows.Add(row);
            }

            // ---- Su ----
            float secondsPerRow = Math.Max(d.waterSecondsPerRowMin,
                tier.waterSecondsPerRow - d.LevelsPastMaxRows(levelNumber) * d.waterSecondsDecreasePerLevel);
            float timeLimit = rowCount * secondsPerRow + d.extraSeconds;
            level.waterRiseSpeed = (1f - level.waterStart) / timeLimit;
            return level;
        }
    }
}
