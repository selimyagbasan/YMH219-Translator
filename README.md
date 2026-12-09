# YMH219-Translator

**Çok Dilli Sözlük ve Çeviri Uygulaması (API)** — Nesne Tabanlı Programlama (YMH 219) ek uygulama ödevi.

Kullanıcının girdiği metni, bir web servisine (MyMemory Translation API) asenkron istek göndererek seçilen dile çeviren bir Windows Forms uygulamasıdır.

- **Ad Soyad:** _[ADINIZ SOYADINIZ]_
- **Öğrenci No:** _[ÖĞRENCİ NUMARANIZ]_

## Kullanılan Teknolojiler

| Teknoloji | Kullanım |
|---|---|
| C# / .NET 8, Windows Forms | Uygulama ve arayüz |
| `HttpClient` | API çağrısı |
| `async` / `await` | Arayüzü dondurmadan istek |
| `System.Text.Json` | JSON cevabını çözümleme |

**NuGet paketi gerekmez**; tüm kütüphaneler .NET ile birlikte gelir.

**API tercihi:** Ücretsiz ve anahtarsız [MyMemory](https://mymemory.translated.net/doc/spec.php) kullanıldı. API anahtarı gerekmediği için repoda gizli bilgi yoktur.

## Kurulum ve Çalıştırma

1. Gereksinimler: Windows, Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü) ve .NET 8 SDK.
2. Depoyu klonlayın:
   ```
   git clone https://github.com/<kullanici-adi>/YMH219-Translator.git
   ```
3. `YMH219-Translator.csproj` dosyasını Visual Studio ile açın.
4. **F5** ile çalıştırın (veya komut satırında `dotnet run`).
5. Uygulama internet bağlantısı gerektirir.

## Temel Özellikler

- Hazır dil listesinden (12 dil) kaynak ve hedef dil seçimi; ⇄ ile dilleri tersine çevirme
- Asenkron çeviri: istek sürerken arayüz donmaz, "Çevriliyor..." geri bildirimi gösterilir
- Anlaşılır hata mesajları: internet yok, zaman aşımı, servis hatası, boş/aşırı uzun metin, aynı dil seçimi, günlük kota dolması. Uygulama hata durumunda kapanmaz
- Çeviri geçmişini listeleme, temizleme ve `.txt` dosyasına kaydetme
- Çeviri işlemi `CeviriServisi` sınıfında kapsüllenmiştir

## Proje Yapısı

```
Models/      Dil.cs, CeviriKaydi.cs
Services/    CeviriServisi.cs (HttpClient + JSON), CeviriHatasi.cs, GecmisDeposu.cs
Form1.cs     Arayüz olayları (servisi çağırır, sonucu gösterir)
```

## Ekran Görüntüleri

> Uygulamayı çalıştırıp ekran görüntülerini `screenshots/` klasörüne ekleyin.

![Başarılı çeviri](screenshots/ceviri.png)

![Çevrimdışı hata mesajı](screenshots/hata-cevrimdisi.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- MyMemory ücretsiz kullanımda istek başına en fazla 500 bayt ve günlük kota sınırı vardır.
- Otomatik dil algılama yoktur; kaynak dil elle seçilir.
- Geçmiş yalnızca çalışma süresince bellekte tutulur; kalıcı olması için dosyaya kaydedilmelidir.
- Olası geliştirme: çevrilen metni sesli okutma.
