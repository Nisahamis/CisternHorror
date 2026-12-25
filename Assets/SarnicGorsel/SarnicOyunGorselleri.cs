using System.Collections.Generic;
using CisternHorror.KorkuArayuz;
using UnityEngine;
using UnityEngine.Tilemaps;
using MapTile = UnityEngine.Tilemaps.Tile;

namespace Sarnic.Gorsel
{
    using Ortak = CisternHorror.GameEvents;
    using Oynanis = Sarnic.GameEvents;

    // LevelBuilder owns playable geometry. This component dresses its generated path.
    public sealed class SarnicOyunGorselleri : MonoBehaviour
    {
        [SerializeField] GameManager oyun;
        [SerializeField] SarnicAtmosfer atmosfer;
        [SerializeField] SarnicKarakterGorseli karakter;
        [SerializeField] SarnicGorselGecis gecis;
        [SerializeField] SarnicSuYankisi yankilar;
        [SerializeField] Sprite[] suKarolari, duvarKarolari, basilmis, batmis, nisler;
        [SerializeField] Material tasMalzemesi;
        [SerializeField] GameObject dalga, mum, sis, cikisPlatformu;
        readonly HashSet<Vector3Int> alan = new();
        readonly HashSet<Vector3Int> kenar = new();
        MapTile[] su, duvar;
        Tilemap suHaritasi;
        Transform suYuzeyi;
        SarnicCikisKadraj cikis;
        MonsterDirector canavar;
        bool sonRotaGosterildi;
        float inisSonu, ziplaAni;

        void OnEnable()
        {
            Oynanis.LevelStarted += BolumKur;
            Oynanis.AttemptStarted += Deneme;
            Oynanis.RoutePreviewStarted += RotaBasladi;
            Oynanis.RoutePreviewEnded += RotaBitti;
            Oynanis.SafeTileRevealed += GuvenliGosterildi;
            Oynanis.PreviewScareSlot += RotaKorkusu;
            Oynanis.DarknessChanged += atmosfer.OynanisKaranligiAta;
            Oynanis.WaterChanged += SuDegisti;
            Oynanis.PlayerJumped += Ziplandi;
            Oynanis.TileSank += TusBatti;
            Oynanis.PlayerDied += Olum;
            Ortak.ReturnToMenuRequested += Menu;
            oyun.player.Landed += Inildi;
        }

        void OnDisable()
        {
            Oynanis.LevelStarted -= BolumKur;
            Oynanis.AttemptStarted -= Deneme;
            Oynanis.RoutePreviewStarted -= RotaBasladi;
            Oynanis.RoutePreviewEnded -= RotaBitti;
            Oynanis.SafeTileRevealed -= GuvenliGosterildi;
            Oynanis.PreviewScareSlot -= RotaKorkusu;
            Oynanis.DarknessChanged -= atmosfer.OynanisKaranligiAta;
            Oynanis.WaterChanged -= SuDegisti;
            Oynanis.PlayerJumped -= Ziplandi;
            Oynanis.TileSank -= TusBatti;
            Oynanis.PlayerDied -= Olum;
            Ortak.ReturnToMenuRequested -= Menu;
            if (oyun && oyun.player) oyun.player.Landed -= Inildi;
        }

        void OnDestroy()
        {
            if (su != null) foreach (var karo in su) Destroy(karo);
            if (duvar != null) foreach (var karo in duvar) Destroy(karo);
        }

        void BolumKur(int bolum)
        {
            var builder = oyun.builder;
            atmosfer.TemaSec((SarnicAtmosfer.Tema)((bolum - 1) % 3));
            su ??= KarolariHazirla(suKarolari);
            duvar ??= KarolariHazirla(duvarKarolari);
            alan.Clear();
            kenar.Clear();
            Vector2 onceki = builder.StartPosition;
            for (int i = 0; i < builder.Rows.Count; i++)
            {
                Vector2 merkez = builder.RowCenters[i];
                Vector2 kose = i > 0 && builder.RowDirections[i - 1] != CorridorDir.Up
                    ? new Vector2(merkez.x, onceki.y) : new Vector2(onceki.x, merkez.y);
                Cizgi(onceki, kose);
                Cizgi(kose, merkez);
                onceki = merkez;
                foreach (var tus in builder.Rows[i])
                    tus.SetStateSprites(basilmis[(int)tus.TileColor], batmis[(int)tus.TileColor]);
            }
            Cizgi(onceki, builder.Exit.LandingPosition);
            foreach (var hucre in alan)
                for (int dx = -1; dx <= 1; dx++)
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        var komsu = hucre + new Vector3Int(dx, dy, 0);
                        if (!alan.Contains(komsu)) kenar.Add(komsu);
                    }

            var grid = new GameObject("Sarnıç su ve duvar örgüsü", typeof(Grid)).transform;
            grid.SetParent(builder.LevelRoot, false);
            grid.localPosition = new Vector3(-.5f, -.5f, 0);
            suHaritasi = Harita("Su", grid, alan, su, -1);
            Harita("Taş duvar", grid, kenar, duvar, 1);
            var dekor = new GameObject("Sarnıç dekoru").transform;
            dekor.SetParent(builder.LevelRoot, false);
            var kenarSu = Instantiate(dalga, dekor);
            kenarSu.name = "Yükselen su yüzeyi";
            kenarSu.transform.position = builder.StartPosition + new Vector3(0, -1.65f);
            suYuzeyi = kenarSu.transform;
            Instantiate(cikisPlatformu, builder.Exit.LandingPosition + Vector3.down, Quaternion.identity, dekor);
            foreach (var nokta in builder.SpawnPoints)
            {
                if (nokta.type == SpawnPointType.Corner) continue;
                var yuva = new GameObject("Canavar göz yuvası").AddComponent<SarnicGozYuvasi>();
                yuva.transform.SetParent(dekor, false);
                yuva.transform.position = nokta.position;
                bool sutun = nokta.type == SpawnPointType.Column;
                yuva.KonfigurasyonAta(sutun ? SarnicGozYuvasi.Ortam.SutunArkasi : SarnicGozYuvasi.Ortam.Su,
                    sutun ? .66f : .84f);
            }
            for (int row = 1; row < builder.Rows.Count; row += 3)
            {
                var merkez = builder.RowCenters[row];
                var yan = (Vector3)LevelBuilder.Perpendicular(builder.RowDirections[row]) * ((row % 2 == 0) ? 3.62f : -3.62f);
                var konum = merkez + yan;
                if (row % 2 == 1) builder.KeepClearOfTiles(Instantiate(mum, konum, Quaternion.identity, dekor));
                Instantiate(dalga, merkez, Quaternion.identity, dekor);
                if (row % 2 == 0) Instantiate(sis, merkez + yan * .72f, Quaternion.identity, dekor);
                var nis = new GameObject("Niş kabartması");
                nis.transform.SetParent(dekor, false);
                nis.transform.position = konum + Vector3.up;
                var resim = nis.AddComponent<SpriteRenderer>();
                resim.sharedMaterial = tasMalzemesi;
                resim.sortingOrder = 5;
                nis.AddComponent<SarnicDuvarAksani>().VaryantAta(nisler[row % 2 == 0 ? 3 : 0], nisler[1], nisler[2]);
                builder.KeepClearOfTiles(nis);
            }
            cikis = builder.Exit.GetComponent<SarnicCikisKadraj>();
            cikis.YaklasimAta(false);
            var min = builder.Bounds.min - Vector2.one * 2;
            var max = builder.Bounds.max + Vector2.one * 2;
            oyun.cameraFollow.SetBounds(Rect.MinMaxRect(min.x, min.y, max.x, max.y));
            gecis.OrtamAta(atmosfer, suYuzeyi);
            canavar = FindAnyObjectByType<MonsterDirector>();
        }

        void Cizgi(Vector2 bas, Vector2 son)
        {
            int x0 = Mathf.RoundToInt(Mathf.Min(bas.x, son.x)) - 3;
            int x1 = Mathf.RoundToInt(Mathf.Max(bas.x, son.x)) + 3;
            int y0 = Mathf.RoundToInt(Mathf.Min(bas.y, son.y)) - 3;
            int y1 = Mathf.RoundToInt(Mathf.Max(bas.y, son.y)) + 3;
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++) alan.Add(new Vector3Int(x, y));
        }

        static MapTile[] KarolariHazirla(Sprite[] sprite)
        {
            var karolar = new MapTile[sprite.Length];
            for (int i = 0; i < sprite.Length; i++)
            {
                karolar[i] = ScriptableObject.CreateInstance<MapTile>();
                karolar[i].sprite = sprite[i];
                karolar[i].colliderType = MapTile.ColliderType.None;
            }
            return karolar;
        }

        Tilemap Harita(string ad, Transform grid, HashSet<Vector3Int> hucreler, MapTile[] karolar, int sira)
        {
            var katman = new GameObject(ad, typeof(Tilemap), typeof(TilemapRenderer));
            katman.transform.SetParent(grid, false);
            var harita = katman.GetComponent<Tilemap>();
            var renderer = katman.GetComponent<TilemapRenderer>();
            renderer.sharedMaterial = tasMalzemesi;
            renderer.sortingOrder = sira;
            foreach (var p in hucreler)
                harita.SetTile(p, karolar[(int)((uint)(p.x * 73856093 ^ p.y * 19349663) % karolar.Length)]);
            return harita;
        }

        void Deneme(int _)
        {
            karakter.gameObject.SetActive(true);
            inisSonu = ziplaAni = 0;
            cikis.YaklasimAta(false);
            sonRotaGosterildi = false;
        }
        void RotaBasladi(bool _) => atmosfer.RotaGosterimi(true);
        void RotaBitti()
        {
            atmosfer.RotaGosterimi(false);
            sonRotaGosterildi = false;
        }
        void GuvenliGosterildi(Tile tus) => sonRotaGosterildi = tus.Row == oyun.builder.LastRow;
        void RotaKorkusu(Vector3 _, int __, float sure)
        {
            if (canavar) canavar.ShowPreviewGlimpse(sure);
        }
        void SuDegisti(float seviye)
        {
            if (suHaritasi) suHaritasi.color = Color.Lerp(Color.white, new Color(.76f, .89f, .91f), seviye);
        }
        void TusBatti(Tile tus) => yankilar.HalkaCiz(tus.transform.position, .65f);
        void Ziplandi()
        {
            Vector3 d = oyun.player.JumpDirection;
            karakter.Goster(Mathf.Abs(d.x) > Mathf.Abs(d.y)
                ? d.x > 0 ? SarnicKarakterGorseli.Poz.Dogu : SarnicKarakterGorseli.Poz.Bati
                : d.y > 0 ? SarnicKarakterGorseli.Poz.Kuzey : SarnicKarakterGorseli.Poz.Guney, true);
            ziplaAni = Time.time + .075f;
        }
        void Inildi()
        {
            ziplaAni = 0;
            karakter.Goster(SarnicKarakterGorseli.Poz.Inis, true);
            inisSonu = Time.time + .31f;
        }
        void Olum(DeathType _) => inisSonu = ziplaAni = 0;
        void Menu()
        {
            RotaBitti();
            karakter.gameObject.SetActive(false);
        }

        void LateUpdate()
        {
            if (oyun.CurrentLevel == null) return;
            if (ziplaAni > 0 && Time.time >= ziplaAni && oyun.player.IsJumping)
            {
                ziplaAni = 0;
                karakter.Goster(SarnicKarakterGorseli.Poz.Zipla, true);
            }
            if (inisSonu > 0 && Time.time >= inisSonu && !oyun.player.IsJumping)
            {
                inisSonu = 0;
                if (oyun.State != GameState.Dead) karakter.Goster(SarnicKarakterGorseli.Poz.Bekle);
            }
            if (cikis)
            {
                bool sonYaklasim = oyun.CurrentRow >= oyun.builder.LastRow - 1;
                bool sonGosterim = oyun.IsShowingRoute && sonRotaGosterildi &&
                    Vector2.Distance(oyun.cameraFollow.transform.position, cikis.transform.position) < 4.6f;
                cikis.YaklasimAta(sonGosterim || (!oyun.IsShowingRoute && sonYaklasim));
            }
        }
    }
}
