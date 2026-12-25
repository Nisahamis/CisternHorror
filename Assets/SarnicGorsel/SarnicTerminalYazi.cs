using TMPro;
using UnityEngine;

namespace Sarnic.Gorsel
{
    public static class SarnicTerminalYazi
    {
        public static void Boyut(TMP_Text yazi, float enAz, float enCok)
        {
            yazi.fontSize = enCok;
            yazi.fontSizeMin = enAz;
            yazi.fontSizeMax = enCok;
            yazi.enableAutoSizing = true;
        }

        public static void Bicim(TextMeshProUGUI yazi, string metin, float boyut,
            TextAlignmentOptions hizalama, Color renk, bool kalin = false)
        {
            yazi.font = TMP_Settings.defaultFontAsset;
            yazi.text = metin;
            Boyut(yazi, Mathf.Max(12, Mathf.Floor(boyut * .65f)), boyut);
            yazi.alignment = hizalama;
            yazi.color = renk;
            yazi.fontStyle = kalin ? FontStyles.Bold : FontStyles.Normal;
            yazi.textWrappingMode = TextWrappingModes.Normal;
            yazi.overflowMode = TextOverflowModes.Overflow;
            yazi.richText = false;
            yazi.raycastTarget = false;
        }
    }
}
