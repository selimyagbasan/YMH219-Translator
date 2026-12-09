using System.Text;
using System.Text.Json;
using YMH219Translator.Models;

namespace YMH219Translator.Services;

/// <summary>
/// MyMemory (ücretsiz, anahtarsız) çeviri API'sini saran servis sınıfı.
/// Arayüz bu sınıf dışında HTTP/JSON ile ilgilenmez.
/// </summary>
public sealed class CeviriServisi : IDisposable
{
    private const string TabanAdres = "https://api.mymemory.translated.net/get";
    private const int MaksimumBayt = 500; // MyMemory ücretsiz sınırı

    private readonly HttpClient _http;

    public CeviriServisi()
    {
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
    }

    /// <summary>Metni kaynak dilden hedef dile asenkron çevirir.</summary>
    /// <exception cref="CeviriHatasi">Girdi, ağ veya servis hatalarında.</exception>
    public async Task<string> CevirAsync(
        string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new CeviriHatasi("Lütfen çevrilecek bir metin girin.");

        if (Encoding.UTF8.GetByteCount(metin) > MaksimumBayt)
            throw new CeviriHatasi(
                $"Metin çok uzun. Ücretsiz servis en fazla {MaksimumBayt} bayta izin veriyor; metni kısaltın.");

        if (kaynak.Kod == hedef.Kod)
            throw new CeviriHatasi("Kaynak ve hedef dil aynı olamaz.");

        string adres = $"{TabanAdres}?q={Uri.EscapeDataString(metin)}" +
                       $"&langpair={Uri.EscapeDataString($"{kaynak.Kod}|{hedef.Kod}")}";

        string json;
        try
        {
            using var cevap = await _http.GetAsync(adres, iptal);
            if (!cevap.IsSuccessStatusCode)
                throw new CeviriHatasi(
                    $"Servis hata döndürdü (HTTP {(int)cevap.StatusCode}). Daha sonra tekrar deneyin.");

            json = await cevap.Content.ReadAsStringAsync(iptal);
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi(
                "Servise ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new CeviriHatasi(
                "İstek zaman aşımına uğradı. Bağlantınızı kontrol edip tekrar deneyin.", ex);
        }

        return CevabiCozumle(json);
    }

    /// <summary>MyMemory JSON cevabından çeviri metnini çıkarır (System.Text.Json).</summary>
    private static string CevabiCozumle(string json)
    {
        try
        {
            using var belge = JsonDocument.Parse(json);
            var kok = belge.RootElement;

            // responseStatus bazen sayı (200), bazen metin ("200") gelir.
            int durum = 200;
            if (kok.TryGetProperty("responseStatus", out var d))
            {
                durum = d.ValueKind == JsonValueKind.Number
                    ? d.GetInt32()
                    : int.TryParse(d.GetString(), out var s) ? s : 200;
            }

            string ayrinti = kok.TryGetProperty("responseDetails", out var a)
                ? a.GetString() ?? "" : "";

            if (durum != 200)
                throw new CeviriHatasi(
                    $"Servis isteği reddetti: {(string.IsNullOrWhiteSpace(ayrinti) ? "bilinmeyen hata" : ayrinti)}");

            string? sonuc = kok.GetProperty("responseData")
                               .GetProperty("translatedText").GetString();

            if (string.IsNullOrWhiteSpace(sonuc))
                throw new CeviriHatasi("Servis boş bir çeviri döndürdü.");

            // Günlük ücretsiz kota dolduğunda MyMemory uyarıyı çeviri metni olarak gönderir.
            if (sonuc.StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
                throw new CeviriHatasi(
                    "Günlük ücretsiz çeviri kotası doldu. Yarın tekrar deneyin.");

            return System.Net.WebUtility.HtmlDecode(sonuc);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException
                                       or InvalidOperationException)
        {
            throw new CeviriHatasi("Servis cevabı çözümlenemedi (beklenmeyen biçim).", ex);
        }
    }

    public void Dispose() => _http.Dispose();
}
