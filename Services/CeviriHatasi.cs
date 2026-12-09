namespace YMH219Translator.Services;

/// <summary>
/// Ağ, servis veya cevap çözümleme hatalarını kullanıcıya anlaşılır
/// bir mesajla iletmek için kullanılan özel istisna.
/// </summary>
public sealed class CeviriHatasi : Exception
{
    public CeviriHatasi(string mesaj) : base(mesaj) { }
    public CeviriHatasi(string mesaj, Exception ic) : base(mesaj, ic) { }
}
