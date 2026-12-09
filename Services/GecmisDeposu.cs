using System.Text;
using YMH219Translator.Models;

namespace YMH219Translator.Services;

/// <summary>Çeviri geçmişini bellekte tutar ve düz metin dosyasına kaydeder.</summary>
public sealed class GecmisDeposu
{
    private readonly List<CeviriKaydi> _kayitlar = new();

    public IReadOnlyList<CeviriKaydi> Kayitlar => _kayitlar;

    public void Ekle(CeviriKaydi kayit) => _kayitlar.Add(kayit);

    public void Temizle() => _kayitlar.Clear();

    public void DosyayaKaydet(string yol)
    {
        var sb = new StringBuilder();
        foreach (var k in _kayitlar)
            sb.AppendLine($"{k.Zaman:yyyy-MM-dd HH:mm:ss}\t{k.KaynakDil}\t{k.HedefDil}\t{k.Kaynak}\t{k.Sonuc}");

        File.WriteAllText(yol, sb.ToString(), Encoding.UTF8);
    }
}
