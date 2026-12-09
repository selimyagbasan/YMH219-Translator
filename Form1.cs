using YMH219Translator.Models;
using YMH219Translator.Services;

namespace YMH219Translator;

public partial class Form1 : Form
{
    private readonly CeviriServisi _servis = new();
    private readonly GecmisDeposu _gecmis = new();

    public Form1()
    {
        InitializeComponent();

        cmbKaynak.DataSource = Dil.HazirListe.ToList();
        cmbHedef.DataSource = Dil.HazirListe.ToList();
        cmbKaynak.SelectedIndex = 1; // İngilizce
        cmbHedef.SelectedIndex = 0;  // Türkçe

        FormClosed += (_, _) => _servis.Dispose();
    }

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
            _gecmis.Ekle(new CeviriKaydi(DateTime.Now, kaynak.Ad, hedef.Ad, metin, sonuc));
            lstGecmis.Items.Add(_gecmis.Kayitlar[^1]);
            Durum("Çeviri tamamlandı.", false);
        }
        catch (CeviriHatasi ex)
        {
            txtSonuc.Clear();
            Durum(ex.Message, true);
            MessageBox.Show(ex.Message, "Çeviri yapılamadı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) // uygulamanın kapanmaması için son güvenlik ağı
        {
            Durum("Beklenmeyen bir hata oluştu.", true);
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
        }
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (_gecmis.Kayitlar.Count == 0)
        {
            Durum("Kaydedilecek geçmiş yok.", true);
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
            Durum("Geçmiş dosyaya kaydedildi.", false);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Durum("Dosya kaydedilemedi: " + ex.Message, true);
        }
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        _gecmis.Temizle();
        lstGecmis.Items.Clear();
        Durum("Geçmiş temizlendi.", false);
    }

    /// <summary>İstek sürerken kullanıcıya geri bildirim verir.</summary>
    private void Mesgul(bool mesgul)
    {
        btnCevir.Enabled = !mesgul;
        btnDegistir.Enabled = !mesgul;
        cmbKaynak.Enabled = !mesgul;
        cmbHedef.Enabled = !mesgul;
        UseWaitCursor = mesgul;
        if (mesgul) Durum("Çevriliyor...", false);
    }

    private void Durum(string mesaj, bool hata)
    {
        lblDurum.Text = mesaj;
        lblDurum.ForeColor = hata ? Color.Firebrick : Color.DarkGreen;
    }
}
