using System.Collections.Generic;
using UnityEngine;

namespace Sarnic
{
    /// <summary>
    /// LevelData'yı sahnede kurar: başlangıç platformu, dönüşlü koridordaki tuş satırları, çıkış kapısı,
    /// sütun yerleri ve yaratıkların belirebileceği noktalar.
    /// Prefab ya da sprite verilmezse yer tutucu kareler oluşturur; çizimler gelmeden test edilebilir.
    /// </summary>
    public class LevelBuilder : MonoBehaviour
    {
        [Header("Prefab'lar (opsiyonel, 2. kişinin çizimleri gelince)")]
        public Tile tilePrefab;
        public GameObject startPlatformPrefab;
        public ExitDoor exitPrefab;
        [Tooltip("Boşsa sütun yerlerine soluk gri yer tutucu konur. Hiç sütun istenmiyorsa 'Place Columns' kapatılır.")]
        public GameObject columnPrefab;
        public bool placeColumns = true;

        [Header("Renk başına sprite (opsiyonel, sıra: Red, Green, Blue, Yellow, Purple)")]
        public Sprite[] colorSprites;
        [Tooltip("Sprite yoksa tuşlar bu renklerle boyanır. Sprite varsa beyaz bırakmak için hepsini beyaz yapın.")]
        public Color[] colorTints =
        {
            new Color(0.75f, 0.18f, 0.18f), // Red
            new Color(0.25f, 0.60f, 0.28f), // Green
            new Color(0.25f, 0.42f, 0.80f), // Blue
            new Color(0.85f, 0.70f, 0.20f), // Yellow
            new Color(0.52f, 0.30f, 0.70f), // Purple
        };

        [Header("Yerleşim (dünya birimi)")]
        public float rowSpacing = 1.4f;
        public float columnSpacing = 1.7f;
        public Vector2 tileSize = new Vector2(1.1f, 0.85f);
        [Tooltip("Dönüşlerde köşe boşluğu. Küçültülürse köşedeki tuşlar üst üste binebilir.")]
        public float turnGap = 2.0f;
        public float startGap = 1.8f;
        public float exitGap = 1.8f;
        public Vector2 startPlatformSize = new Vector2(3.4f, 1.4f);
        public Vector2 exitSize = new Vector2(2.2f, 1.4f);

        [Header("Sütunlar ve yaratık noktaları")]
        [Tooltip("Sütunlar kaç satırda bir konsun.")]
        public int columnEveryRows = 2;
        [Tooltip("Sütunların koridor merkezine uzaklığı.")]
        public float columnOffset = 3.0f;
        [Tooltip("Su noktalarının koridor merkezine uzaklığı.")]
        public float waterPointOffset = 2.4f;
        [Tooltip("Sütun noktasının sütunun ne kadar arkasında olduğu.")]
        public float behindColumn = 0.7f;
        [Tooltip("Bir nokta herhangi bir tuşa bundan daha yakın olamaz.")]
        public float minDistanceToTiles = 1.0f;

        // Sorting Order düzeni: su -10, platform 0, tuş 1, sütun 2, karanlık 50, çıkış 55, karakter 60, parlayan tuş 70.
        public const int ExitSortingOrder = 55;

        public readonly List<List<Tile>> Rows = new List<List<Tile>>();
        /// <summary>Her satırın merkezi (rota gösterimi ve kamera için).</summary>
        public readonly List<Vector3> RowCenters = new List<Vector3>();
        public readonly List<CorridorDir> RowDirections = new List<CorridorDir>();
        /// <summary>Sütun konumları (2. kişi kendi sütunlarını buraya koyabilir).</summary>
        public readonly List<Vector3> ColumnPositions = new List<Vector3>();
        /// <summary>Yaratıkların belirebileceği noktalar (3. kişinin korku sistemi için).</summary>
        public readonly List<MonsterSpawnPoint> SpawnPoints = new List<MonsterSpawnPoint>();

        public Vector3 StartPosition { get; private set; }
        public ExitDoor Exit { get; private set; }
        public int LastRow => Rows.Count - 1;
        /// <summary>Bölümün kapladığı alan (kamera sınırları için).</summary>
        public Rect Bounds { get; private set; }
        public Transform LevelRoot => root;

        Transform root;
        readonly List<Vector2> tilePositions = new List<Vector2>();

        public static Vector2 DirVector(CorridorDir d) =>
            d == CorridorDir.Left ? Vector2.left : d == CorridorDir.Right ? Vector2.right : Vector2.up;

        /// <summary>Koridora dik yön (tuşlar bu yönde dizilir).</summary>
        public static Vector2 Perpendicular(CorridorDir d) => d == CorridorDir.Up ? Vector2.right : Vector2.up;

        /// <summary>Verilen satırdan sonra hangi yöne gidileceği (kamera önden baksın diye).</summary>
        public Vector2 DirectionAfter(int row)
        {
            if (RowDirections.Count == 0) return Vector2.up;
            int next = Mathf.Clamp(row + 1, 0, RowDirections.Count - 1);
            return DirVector(RowDirections[next]);
        }

        public void Build(LevelData data)
        {
            Clear();
            root = new GameObject("Level " + data.levelNumber).transform;
            root.SetParent(transform, false);
            Vector2 origin = root.position;

            // Başlangıç platformu
            GameObject start = startPlatformPrefab != null
                ? Instantiate(startPlatformPrefab, root)
                : Placeholder.CreateBlock("Start Platform", root, Placeholder.Square, new Color(0.30f, 0.28f, 0.26f), startPlatformSize, 0);
            start.transform.localPosition = Vector3.zero;
            StartPosition = start.transform.position;

            Vector2 min = origin - startPlatformSize * 0.5f, max = origin + startPlatformSize * 0.5f;

            // Tuş satırları: koridor boyunca yürü.
            Vector2 cursor = Vector2.zero;
            CorridorDir prev = CorridorDir.Up;
            var corners = new List<(Vector2 corner, CorridorDir from, CorridorDir to, int row)>();
            for (int r = 0; r < data.rows.Count; r++)
            {
                RowData row = data.rows[r];
                CorridorDir dir = row.direction;
                if (r == 0)
                {
                    cursor += DirVector(dir) * startGap;
                }
                else if (dir != prev)
                {
                    // Köşede iki satırın tuşları üst üste binmesin: geniş satırlarda boşluk büyür.
                    float halfSpread = Mathf.Min(data.rows[r - 1].Count - 1, row.Count - 1) * 0.5f * columnSpacing;
                    float gap = Mathf.Max(turnGap, halfSpread + (tileSize.x + tileSize.y) * 0.5f + 0.1f);
                    Vector2 corner = cursor + DirVector(prev) * gap;
                    corners.Add((corner, prev, dir, r));
                    cursor = corner + DirVector(dir) * gap;
                }
                else
                {
                    cursor += DirVector(dir) * rowSpacing;
                }
                prev = dir;

                Vector2 perp = Perpendicular(dir);
                bool horizontal = dir != CorridorDir.Up;
                var list = new List<Tile>(row.Count);
                for (int c = 0; c < row.Count; c++)
                {
                    Vector2 pos = cursor + perp * ((c - (row.Count - 1) / 2f) * columnSpacing);
                    Tile tile = CreateTile(r, c, horizontal);
                    tile.transform.localPosition = pos;
                    int ci = (int)row.colors[c];
                    Sprite sprite = colorSprites != null && ci < colorSprites.Length ? colorSprites[ci] : null;
                    Color tint = colorTints != null && ci < colorTints.Length ? colorTints[ci] : Color.white;
                    tile.Setup(r, c, row.colors[c], c == row.safeIndex, tint, sprite);
                    list.Add(tile);
                    tilePositions.Add(origin + pos);
                    min = Vector2.Min(min, origin + pos - Vector2.one);
                    max = Vector2.Max(max, origin + pos + Vector2.one);
                }
                Rows.Add(list);
                RowCenters.Add(origin + cursor);
                RowDirections.Add(dir);
            }

            // Çıkış
            Vector2 exitPos = cursor + DirVector(prev) * exitGap;
            if (exitPrefab != null)
            {
                Exit = Instantiate(exitPrefab, root);
            }
            else
            {
                var go = Placeholder.CreateBlock("Exit Door", root, Placeholder.Square, new Color(1f, 0.85f, 0.45f), exitSize, ExitSortingOrder);
                Exit = go.AddComponent<ExitDoor>();
            }
            Exit.transform.localPosition = exitPos;
            min = Vector2.Min(min, origin + exitPos - exitSize);
            max = Vector2.Max(max, origin + exitPos + exitSize);

            BuildColumnsAndSpawnPoints(data, corners, origin);
            foreach (Vector3 p in ColumnPositions)
            {
                min = Vector2.Min(min, (Vector2)p - Vector2.one);
                max = Vector2.Max(max, (Vector2)p + Vector2.one);
            }
            Bounds = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        void BuildColumnsAndSpawnPoints(LevelData data, List<(Vector2 corner, CorridorDir from, CorridorDir to, int row)> corners, Vector2 origin)
        {
            for (int r = 0; r < RowCenters.Count; r++)
            {
                Vector2 center = RowCenters[r];
                Vector2 perp = Perpendicular(RowDirections[r]);
                bool dark = data.rows[r].darkZone;
                bool columnRow = columnEveryRows > 0 && r % columnEveryRows == 0;

                for (int side = -1; side <= 1; side += 2)
                {
                    Vector2 outward = perp * side;
                    if (columnRow)
                    {
                        Vector2 colPos = center + outward * columnOffset;
                        if (IsClear(colPos, minDistanceToTiles) && (!placeColumns || PlaceColumn(colPos, origin)))
                        {
                            ColumnPositions.Add(colPos);
                            AddPoint(colPos + outward * behindColumn, SpawnPointType.Column, r, -outward, dark);
                        }
                    }
                    else
                    {
                        AddPoint(center + outward * waterPointOffset, SpawnPointType.Water, r, -outward, dark);
                    }
                }
            }

            foreach (var c in corners)
            {
                // Dış köşe: eski yönün devamı, yeni yönün tersi tarafı.
                Vector2 outer = c.corner + DirVector(c.from) * 1.8f - DirVector(c.to) * 1.8f;
                AddPoint(outer, SpawnPointType.Corner, c.row, (c.corner - outer).normalized, data.rows[c.row].darkZone);
            }
        }

        void AddPoint(Vector2 pos, SpawnPointType type, int row, Vector2 facing, bool dark)
        {
            if (!IsClear(pos, minDistanceToTiles)) return;
            if (Vector2.Distance(pos, StartPosition) < startPlatformSize.magnitude * 0.5f + 0.5f) return;
            if (Exit != null && Vector2.Distance(pos, Exit.transform.position) < exitSize.magnitude * 0.5f + 0.5f) return;
            SpawnPoints.Add(new MonsterSpawnPoint { position = pos, type = type, nearRow = row, facing = facing, darkZone = dark });
        }

        bool IsClear(Vector2 pos, float minDist)
        {
            foreach (Vector2 t in tilePositions)
                if ((t - pos).sqrMagnitude < minDist * minDist) return false;
            return true;
        }

        bool PlaceColumn(Vector2 worldPos, Vector2 origin)
        {
            GameObject col = columnPrefab != null
                ? Instantiate(columnPrefab, root)
                : Placeholder.CreateSprite("Column", root, Placeholder.Square, new Color(0.22f, 0.22f, 0.24f), new Vector2(0.7f, 0.7f), 2).gameObject;
            col.transform.localPosition = worldPos - origin;
            return columnPrefab == null || KeepClearOfTiles(col);
        }

        /// <summary>Bir dekorun görüntüsü oynanabilir tuşla çakışıyorsa dekoru kaldırır.</summary>
        public bool KeepClearOfTiles(GameObject decoration)
        {
            foreach (var decorativeSprite in decoration.GetComponentsInChildren<SpriteRenderer>())
            {
                var area = decorativeSprite.bounds;
                area.Expand(0.12f);
                foreach (var row in Rows)
                    foreach (var tile in row)
                        if (tile.TryGetComponent<SpriteRenderer>(out var tileSprite) && area.Intersects(tileSprite.bounds))
                        {
                            decoration.SetActive(false);
                            Destroy(decoration);
                            return false;
                        }
            }
            return true;
        }

        Tile CreateTile(int r, int c, bool horizontal)
        {
            if (tilePrefab != null)
            {
                Tile t = Instantiate(tilePrefab, root);
                t.name = $"Tile {r}-{c}";
                return t;
            }
            Vector2 size = horizontal ? new Vector2(tileSize.y, tileSize.x) : tileSize;
            var go = Placeholder.CreateBlock($"Tile {r}-{c}", root, Placeholder.Square, Color.white, size, 1);
            return go.AddComponent<Tile>();
        }

        /// <summary>Oyuncunun önündeki (henüz geçilmemiş) satırlara yakın noktalar.</summary>
        public List<MonsterSpawnPoint> SpawnPointsAhead(int currentRow, int range)
        {
            var result = new List<MonsterSpawnPoint>();
            foreach (var p in SpawnPoints)
                if (p.nearRow > currentRow && p.nearRow <= currentRow + range) result.Add(p);
            return result;
        }

        /// <summary>Ölümden sonra: düşen tuşlar eski yerine döner, dizilim aynı kalır.</summary>
        public void ResetTiles()
        {
            foreach (var row in Rows)
                foreach (var t in row)
                    t.ResetTile();
        }

        public void Clear()
        {
            Rows.Clear();
            RowCenters.Clear();
            RowDirections.Clear();
            ColumnPositions.Clear();
            SpawnPoints.Clear();
            tilePositions.Clear();
            Exit = null;
            if (root != null)
            {
                root.gameObject.SetActive(false);
                Destroy(root.gameObject);
            }
            root = null;
        }

        // Scene görünümünde noktaları gösterir: mavi su, gri sütun, kırmızı köşe.
        void OnDrawGizmos()
        {
            foreach (var p in SpawnPoints)
            {
                Gizmos.color = p.type == SpawnPointType.Water ? Color.cyan : p.type == SpawnPointType.Column ? Color.gray : Color.red;
                Gizmos.DrawWireSphere(p.position, 0.25f);
                Gizmos.DrawLine(p.position, p.position + (Vector3)(p.facing * 0.5f));
            }
        }
    }
}
