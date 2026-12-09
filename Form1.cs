using System.Runtime.InteropServices;
using System.Text;
using YMH219Translator.Models;
using YMH219Translator.Services;
using YMH219Translator.UI;

namespace YMH219Translator;

public partial class Form1 : Form
{
    private enum DurumTuru { Bilgi, Basari, Hata, Mesgul }

    private const string VarsayilanSonucBilgisi = "Çeviri burada görünecek";

    private readonly CeviriServisi _servis = new();
    private readonly GecmisDeposu _gecmis = new();

    public Form1()
    {
        InitializeComponent();

        // İki ComboBox aynı listeyi paylaşırsa seçimleri birbirine bağlanır; ayrı kopyalar verilir.
        cmbKaynak.DataSource = Dil.HazirListe.ToList();
        cmbHedef.DataSource = Dil.HazirListe.ToList();
        cmbKaynak.SelectedIndex = 1; // İngilizce
        cmbHedef.SelectedIndex = 0;  // Türkçe

        BasliklariGuncelle();
        SayaciGuncelle();
        Durum("Hazır", DurumTuru.Bilgi);

        Shown += (_, _) => SutunlariAyarla();
        FormClosed += (_, _) => _servis.Dispose();
    }

    // ------------------------------------------------------------------ çeviri

    private async void btnCevir_Click(object? sender, EventArgs e)
    {
        var kaynak = (Dil)cmbKaynak.SelectedItem!;
        var hedef = (Dil)cmbHedef.SelectedItem!;
        string metin = txtGiris.Text.Trim();

        Mesgul(true);
        try
        {
            // await sayesinde istek sürerken arayüz donmaz.
            string sonuc = await _servis.CevirAsync(metin, kaynak, hedef);

            txtSonuc.Text = sonuc;
            lblSonucBilgi.Text = $"Çevrildi · {DateTime.Now:HH:mm}";

            var kayit = new CeviriKaydi(DateTime.Now, kaynak.Ad, hedef.Ad, metin, sonuc);
            _gecmis.Ekle(kayit);
            GecmiseSatirEkle(kayit);

            Durum("Çeviri tamamlandı.", DurumTuru.Basari);
        }
        catch (CeviriHatasi ex)
        {
            txtSonuc.Clear();
            lblSonucBilgi.Text = VarsayilanSonucBilgisi;
            Durum(ex.Message, DurumTuru.Hata);
            MessageBox.Show(ex.Message, "Çeviri yapılamadı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) // uygulamanın kapanmaması için son güvenlik ağı
        {
            Durum("Beklenmeyen bir hata oluştu.", DurumTuru.Hata);
            MessageBox.Show("Beklenmeyen bir hata oluştu:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Mesgul(false);
        }
    }

    private void btnDegistir_Click(object? sender, EventArgs e)
    {
        (cmbKaynak.SelectedIndex, cmbHedef.SelectedIndex) =
            (cmbHedef.SelectedIndex, cmbKaynak.SelectedIndex);

        if (!string.IsNullOrWhiteSpace(txtSonuc.Text))
        {
            txtGiris.Text = txtSonuc.Text;
            txtSonuc.Clear();
            lblSonucBilgi.Text = VarsayilanSonucBilgisi;
        }
    }

    // ------------------------------------------------------------------ metin kutuları

    private void txtGiris_TextChanged(object? sender, EventArgs e) => SayaciGuncelle();

    private void btnGirisTemizle_Click(object? sender, EventArgs e)
    {
        txtGiris.Clear();
        txtSonuc.Clear();
        lblSonucBilgi.Text = VarsayilanSonucBilgisi;
        Durum("Hazır", DurumTuru.Bilgi);
        txtGiris.Focus();
    }

    private void btnKopyala_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtSonuc.Text))
        {
            Durum("Kopyalanacak bir çeviri yok.", DurumTuru.Bilgi);
            return;
        }

        try
        {
            Clipboard.SetText(txtSonuc.Text);
            Durum("Çeviri panoya kopyalandı.", DurumTuru.Basari);
        }
        catch (ExternalException)
        {
            Durum("Panoya erişilemedi, tekrar deneyin.", DurumTuru.Hata);
        }
    }

    private void Dil_Degisti(object? sender, EventArgs e) => BasliklariGuncelle();

    // ------------------------------------------------------------------ geçmiş

    private void GecmiseSatirEkle(CeviriKaydi k)
    {
        var oge = new ListViewItem(new[]
        {
            k.Zaman.ToString("HH:mm"),
            $"{k.KaynakDil} → {k.HedefDil}",
            k.Kaynak.ReplaceLineEndings(" "),
            k.Sonuc.ReplaceLineEndings(" ")
        })
        { Tag = k };

        lvGecmis.Items.Insert(0, oge); // en yeni en üstte
        lblBos.Visible = false;
    }

    private void lvGecmis_DoubleClick(object? sender, EventArgs e)
    {
        if (lvGecmis.SelectedItems.Count == 0 ||
            lvGecmis.SelectedItems[0].Tag is not CeviriKaydi k) return;

        int kaynakIndeks = DilIndeksi(k.KaynakDil);
        int hedefIndeks = DilIndeksi(k.HedefDil);
        if (kaynakIndeks >= 0) cmbKaynak.SelectedIndex = kaynakIndeks;
        if (hedefIndeks >= 0) cmbHedef.SelectedIndex = hedefIndeks;

        txtGiris.Text = k.Kaynak;
        txtSonuc.Text = k.Sonuc;
        lblSonucBilgi.Text = $"Geçmişten yüklendi · {k.Zaman:HH:mm}";
        Durum("Geçmiş kaydı geri yüklendi.", DurumTuru.Bilgi);
    }

    private void lvGecmis_Resize(object? sender, EventArgs e) => SutunlariAyarla();

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (_gecmis.Kayitlar.Count == 0)
        {
            Durum("Kaydedilecek geçmiş yok.", DurumTuru.Bilgi);
            return;
        }

        using var dlg = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = "ceviri-gecmisi.txt"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            _gecmis.DosyayaKaydet(dlg.FileName);
            Durum("Geçmiş dosyaya kaydedildi.", DurumTuru.Basari);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Durum("Dosya kaydedilemedi: " + ex.Message, DurumTuru.Hata);
        }
    }

    private void btnGecmisTemizle_Click(object? sender, EventArgs e)
    {
        _gecmis.Temizle();
        lvGecmis.Items.Clear();
        lblBos.Visible = true;
        Durum("Geçmiş temizlendi.", DurumTuru.Bilgi);
    }

    // ------------------------------------------------------------------ yardımcılar

    private static int DilIndeksi(string ad)
    {
        for (int i = 0; i < Dil.HazirListe.Count; i++)
            if (Dil.HazirListe[i].Ad == ad) return i;
        return -1;
    }

    private void BasliklariGuncelle()
    {
        if (cmbKaynak.SelectedItem is Dil k) lblGirisBaslik.Text = $"Kaynak metin · {k.Ad}";
        if (cmbHedef.SelectedItem is Dil h) lblSonucBaslik.Text = $"Çeviri · {h.Ad}";
    }

    private void SayaciGuncelle()
    {
        int bayt = Encoding.UTF8.GetByteCount(txtGiris.Text);
        bool asildi = bayt > CeviriServisi.MaksimumBayt;
        lblSayac.Text = $"{bayt} / {CeviriServisi.MaksimumBayt} bayt";
        lblSayac.ForeColor = asildi ? Tema.Hata : Tema.Soluk;
    }

    /// <summary>Geçmiş listesinin son iki sütununu kalan genişliğe eşit paylaştırır.</summary>
    private void SutunlariAyarla()
    {
        int kalan = lvGecmis.ClientSize.Width - colSaat.Width - colYon.Width;
        if (kalan < 160) return;
        colKaynak.Width = kalan / 2;
        colSonuc.Width = kalan - kalan / 2;
    }

    /// <summary>İstek sürerken kullanıcıya geri bildirim verir ve çift tıklamayı önler.</summary>
    private void Mesgul(bool mesgul)
    {
        btnCevir.Enabled = !mesgul;
        btnCevir.Text = mesgul ? "Çevriliyor…" : "Çevir";
        btnDegistir.Enabled = !mesgul;
        cmbKaynak.Enabled = !mesgul;
        cmbHedef.Enabled = !mesgul;
        prgBekle.Visible = mesgul;
        UseWaitCursor = mesgul;
        if (mesgul) Durum("Çevriliyor…", DurumTuru.Mesgul);
    }

    private void Durum(string mesaj, DurumTuru tur)
    {
        Color renk = tur switch
        {
            DurumTuru.Basari => Tema.Basari,
            DurumTuru.Hata => Tema.Hata,
            DurumTuru.Mesgul => Tema.Birincil,
            _ => Tema.Soluk
        };

        lblNokta.ForeColor = renk;
        lblDurum.ForeColor = tur == DurumTuru.Bilgi ? Tema.Soluk : renk;
        lblDurum.Text = mesaj;
    }
}
