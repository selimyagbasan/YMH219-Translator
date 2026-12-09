namespace YMH219Translator.Models;

/// <summary>Geçmiş listesinde tutulan tek bir çeviri kaydı.</summary>
public sealed record CeviriKaydi(
    DateTime Zaman,
    string KaynakDil,
    string HedefDil,
    string Kaynak,
    string Sonuc)
{
    public override string ToString() =>
        $"[{Zaman:HH:mm}] {KaynakDil}→{HedefDil}: {Kaynak} = {Sonuc}";
}
