namespace YMH219Translator.Models;

/// <summary>ComboBox'ta gösterilen dil (ad + ISO kodu).</summary>
public sealed record Dil(string Ad, string Kod)
{
    public override string ToString() => Ad;

    /// <summary>Hazır dil listesi (menü ile kolay seçim).</summary>
    public static IReadOnlyList<Dil> HazirListe { get; } = new List<Dil>
    {
        new("Türkçe", "tr"),
        new("İngilizce", "en"),
        new("Almanca", "de"),
        new("Fransızca", "fr"),
        new("İspanyolca", "es"),
        new("İtalyanca", "it"),
        new("Portekizce", "pt"),
        new("Rusça", "ru"),
        new("Arapça", "ar"),
        new("Japonca", "ja"),
        new("Çince", "zh-CN"),
        new("Korece", "ko"),
    };
}
