using System.Drawing.Drawing2D;

namespace YMH219Translator.UI;

/// <summary>Uygulamanın renk paleti, yazı tipleri ve ortak çizim yardımcıları.</summary>
public static class Tema
{
    // Renkler
    public static readonly Color Zemin = ColorTranslator.FromHtml("#F3F4F6");
    public static readonly Color Kart = Color.White;
    public static readonly Color Kenarlik = ColorTranslator.FromHtml("#E5E7EB");
    public static readonly Color BaslikZemin = ColorTranslator.FromHtml("#312E81");
    public static readonly Color Birincil = ColorTranslator.FromHtml("#4F46E5");
    public static readonly Color BirincilHover = ColorTranslator.FromHtml("#4338CA");
    public static readonly Color BirincilBasili = ColorTranslator.FromHtml("#3730A3");
    public static readonly Color Vurgu = ColorTranslator.FromHtml("#EEF2FF");
    public static readonly Color VurguKoyu = ColorTranslator.FromHtml("#E0E7FF");
    public static readonly Color Metin = ColorTranslator.FromHtml("#111827");
    public static readonly Color Soluk = ColorTranslator.FromHtml("#6B7280");
    public static readonly Color Pasif = ColorTranslator.FromHtml("#A5B4FC");
    public static readonly Color Basari = ColorTranslator.FromHtml("#059669");
    public static readonly Color Hata = ColorTranslator.FromHtml("#DC2626");

    // Yazı tipleri
    public static readonly Font Yazi = new("Segoe UI", 10F);
    public static readonly Font KucukFont = new("Segoe UI", 9F);
    public static readonly Font EtiketFont = new("Segoe UI Semibold", 10F);
    public static readonly Font KartBaslikFont = new("Segoe UI Semibold", 11F);
    public static readonly Font MetinFont = new("Segoe UI", 12F);
    public static readonly Font BaslikFont = new("Segoe UI Semibold", 20F);
    public static readonly Font ButonFont = new("Segoe UI Semibold", 12F);
    public static readonly Font KucukButonFont = new("Segoe UI Semibold", 9F);
    public static readonly Font SembolFont = new("Segoe UI Symbol", 12F);

    /// <summary>Köşeleri yuvarlatılmış dikdörtgen yolu üretir.</summary>
    public static GraphicsPath YuvarlakYol(Rectangle alan, int yaricap)
    {
        int cap = Math.Max(1, yaricap * 2);
        var yol = new GraphicsPath();
        yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
        yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
        yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
