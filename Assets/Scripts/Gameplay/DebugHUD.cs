using UnityEngine;

namespace Sarnic
{
    /// <summary>
    /// Sadece test için basit ekran yazısı: bölüm, kademe, deneme, kalan hak, su, süre.
    /// 3. kişinin gerçek arayüzü gelince bu bileşeni kaldırın.
    /// </summary>
    public class DebugHUD : MonoBehaviour
    {
        public bool show = true;
        GUIStyle style;

        void OnGUI()
        {
            GameManager gm = GameManager.Instance;
            if (!show || gm == null || gm.water == null || gm.CurrentLevel == null) return;
            if (style == null) style = new GUIStyle(GUI.skin.label) { normal = { textColor = Color.white } };
            style.fontSize = Mathf.Max(14, Screen.height / 40);

            LevelData lv = gm.CurrentLevel;
            string text =
                $"Bölüm {gm.LevelNumber} ({lv.tierName}, {lv.rows.Count} sıra, {lv.turns} dönüş)   rekor {GameManager.BestLevel}\n" +
                $"Deneme {gm.Attempt}   Kalan hak {gm.MistakesLeft}   Ölüm {gm.DeathsSincePreview}/{gm.routeReplayAfterDeaths}\n" +
                $"Su %{gm.water.Level * 100f:0}   Süre {gm.water.SecondsLeft:0.0} sn   Korku {gm.ScareIntensity:0.0}\n" +
                $"{gm.State}";
            GUI.Label(new Rect(16, 16 + (Screen.height - Screen.safeArea.yMax), Screen.width - 32, Screen.height / 4f), text, style);
        }
    }
}
