using YMH219Translator.UI;

namespace YMH219Translator;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tlpKok = new TableLayoutPanel();
        pnlBaslik = new Panel();
        lblBaslik = new Label();
        lblAltBaslik = new Label();
        pnlIcerik = new Panel();
        tlpAna = new TableLayoutPanel();
        kartDil = new KartPanel();
        tlpDil = new TableLayoutPanel();
        lblKaynak = new Label();
        cmbKaynak = new ComboBox();
        btnDegistir = new ModernButon();
        lblHedef = new Label();
        cmbHedef = new ComboBox();
        tlpMetin = new TableLayoutPanel();
        kartGiris = new KartPanel();
        tlpGiris = new TableLayoutPanel();
        lblGirisBaslik = new Label();
        txtGiris = new TextBox();
        tlpGirisAlt = new TableLayoutPanel();
        lblSayac = new Label();
        btnGirisTemizle = new ModernButon();
        kartSonuc = new KartPanel();
        tlpSonuc = new TableLayoutPanel();
        lblSonucBaslik = new Label();
        txtSonuc = new TextBox();
        tlpSonucAlt = new TableLayoutPanel();
        lblSonucBilgi = new Label();
        btnKopyala = new ModernButon();
        btnCevir = new ModernButon();
        kartGecmis = new KartPanel();
        tlpGecmis = new TableLayoutPanel();
        tlpGecmisUst = new TableLayoutPanel();
        lblGecmis = new Label();
        btnKaydet = new ModernButon();
        btnGecmisTemizle = new ModernButon();
        lvGecmis = new ListView();
        colSaat = new ColumnHeader();
        colYon = new ColumnHeader();
        colKaynak = new ColumnHeader();
        colSonuc = new ColumnHeader();
        lblBos = new Label();
        pnlDurum = new Panel();
        tlpDurum = new TableLayoutPanel();
        lblNokta = new Label();
        lblDurum = new Label();
        prgBekle = new ProgressBar();
        SuspendLayout();

        // ------------------------------------------------------------ kök yerleşim
        tlpKok.ColumnCount = 1;
        tlpKok.RowCount = 3;
        tlpKok.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpKok.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
        tlpKok.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpKok.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        tlpKok.Dock = DockStyle.Fill;
        tlpKok.Margin = Padding.Empty;
        tlpKok.Controls.Add(pnlBaslik, 0, 0);
        tlpKok.Controls.Add(pnlIcerik, 0, 1);
        tlpKok.Controls.Add(pnlDurum, 0, 2);

        // ------------------------------------------------------------ başlık bandı
        pnlBaslik.BackColor = Tema.BaslikZemin;
        pnlBaslik.Dock = DockStyle.Fill;
        pnlBaslik.Margin = Padding.Empty;
        pnlBaslik.Controls.Add(lblBaslik);
        pnlBaslik.Controls.Add(lblAltBaslik);

        lblBaslik.AutoSize = true;
        lblBaslik.BackColor = Color.Transparent;
        lblBaslik.Font = Tema.BaslikFont;
        lblBaslik.ForeColor = Color.White;
        lblBaslik.Location = new Point(24, 8);
        lblBaslik.Text = "Çok Dilli Sözlük ve Çeviri";

        lblAltBaslik.AutoSize = true;
        lblAltBaslik.BackColor = Color.Transparent;
        lblAltBaslik.Font = Tema.Yazi;
        lblAltBaslik.ForeColor = Tema.VurguKoyu;
        lblAltBaslik.Location = new Point(27, 48);
        lblAltBaslik.Text = "MyMemory API ile anlık metin çevirisi  ·  Nesne Tabanlı Programlama (YMH 219)";

        // ------------------------------------------------------------ içerik alanı
        pnlIcerik.BackColor = Tema.Zemin;
        pnlIcerik.Dock = DockStyle.Fill;
        pnlIcerik.Margin = Padding.Empty;
        pnlIcerik.Padding = new Padding(20, 16, 20, 12);
        pnlIcerik.Controls.Add(tlpAna);

        tlpAna.BackColor = Color.Transparent;
        tlpAna.ColumnCount = 1;
        tlpAna.RowCount = 4;
        tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpAna.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpAna.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpAna.Dock = DockStyle.Fill;
        tlpAna.Margin = Padding.Empty;
        tlpAna.Controls.Add(kartDil, 0, 0);
        tlpAna.Controls.Add(tlpMetin, 0, 1);
        tlpAna.Controls.Add(btnCevir, 0, 2);
        tlpAna.Controls.Add(kartGecmis, 0, 3);

        // ------------------------------------------------------------ dil seçimi kartı
        kartDil.Dock = DockStyle.Fill;
        kartDil.Margin = new Padding(0, 0, 0, 6);
        kartDil.Padding = new Padding(18, 8, 18, 8);
        kartDil.Controls.Add(tlpDil);

        tlpDil.BackColor = Color.Transparent;
        tlpDil.ColumnCount = 5;
        tlpDil.RowCount = 1;
        tlpDil.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpDil.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpDil.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72F));
        tlpDil.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpDil.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpDil.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpDil.Dock = DockStyle.Fill;
        tlpDil.Margin = Padding.Empty;
        tlpDil.Controls.Add(lblKaynak, 0, 0);
        tlpDil.Controls.Add(cmbKaynak, 1, 0);
        tlpDil.Controls.Add(btnDegistir, 2, 0);
        tlpDil.Controls.Add(lblHedef, 3, 0);
        tlpDil.Controls.Add(cmbHedef, 4, 0);

        lblKaynak.Anchor = AnchorStyles.Left;
        lblKaynak.AutoSize = true;
        lblKaynak.BackColor = Color.Transparent;
        lblKaynak.Font = Tema.EtiketFont;
        lblKaynak.ForeColor = Tema.Soluk;
        lblKaynak.Margin = new Padding(0, 0, 10, 0);
        lblKaynak.Text = "Kaynak dil";

        cmbKaynak.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbKaynak.BackColor = Tema.Kart;
        cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynak.Font = Tema.Yazi;
        cmbKaynak.Margin = Padding.Empty;
        cmbKaynak.SelectedIndexChanged += Dil_Degisti;

        btnDegistir.Anchor = AnchorStyles.None;
        btnDegistir.Font = Tema.SembolFont;
        btnDegistir.Radius = 18;
        btnDegistir.Size = new Size(48, 36);
        btnDegistir.Stil = ButonStili.Ikincil;
        btnDegistir.Text = "⇄";
        btnDegistir.Click += btnDegistir_Click;

        lblHedef.Anchor = AnchorStyles.Left;
        lblHedef.AutoSize = true;
        lblHedef.BackColor = Color.Transparent;
        lblHedef.Font = Tema.EtiketFont;
        lblHedef.ForeColor = Tema.Soluk;
        lblHedef.Margin = new Padding(0, 0, 10, 0);
        lblHedef.Text = "Hedef dil";

        cmbHedef.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbHedef.BackColor = Tema.Kart;
        cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedef.Font = Tema.Yazi;
        cmbHedef.Margin = Padding.Empty;
        cmbHedef.SelectedIndexChanged += Dil_Degisti;

        // ------------------------------------------------------------ metin kartları
        tlpMetin.BackColor = Color.Transparent;
        tlpMetin.ColumnCount = 2;
        tlpMetin.RowCount = 1;
        tlpMetin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpMetin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpMetin.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMetin.Dock = DockStyle.Fill;
        tlpMetin.Margin = Padding.Empty;
        tlpMetin.Controls.Add(kartGiris, 0, 0);
        tlpMetin.Controls.Add(kartSonuc, 1, 0);

        // --- kaynak metin kartı
        kartGiris.Dock = DockStyle.Fill;
        kartGiris.Margin = new Padding(0, 6, 6, 6);
        kartGiris.Padding = new Padding(16, 12, 16, 8);
        kartGiris.Controls.Add(tlpGiris);

        tlpGiris.BackColor = Color.Transparent;
        tlpGiris.ColumnCount = 1;
        tlpGiris.RowCount = 3;
        tlpGiris.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpGiris.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpGiris.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpGiris.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tlpGiris.Dock = DockStyle.Fill;
        tlpGiris.Margin = Padding.Empty;
        tlpGiris.Controls.Add(lblGirisBaslik, 0, 0);
        tlpGiris.Controls.Add(txtGiris, 0, 1);
        tlpGiris.Controls.Add(tlpGirisAlt, 0, 2);

        lblGirisBaslik.Anchor = AnchorStyles.Left;
        lblGirisBaslik.AutoSize = true;
        lblGirisBaslik.BackColor = Color.Transparent;
        lblGirisBaslik.Font = Tema.KartBaslikFont;
        lblGirisBaslik.ForeColor = Tema.Metin;
        lblGirisBaslik.Margin = new Padding(0, 0, 0, 8);
        lblGirisBaslik.Text = "Kaynak metin";

        txtGiris.BackColor = Tema.Kart;
        txtGiris.BorderStyle = BorderStyle.None;
        txtGiris.Dock = DockStyle.Fill;
        txtGiris.Font = Tema.MetinFont;
        txtGiris.ForeColor = Tema.Metin;
        txtGiris.Margin = Padding.Empty;
        txtGiris.Multiline = true;
        txtGiris.ScrollBars = ScrollBars.Vertical;
        txtGiris.TextChanged += txtGiris_TextChanged;

        tlpGirisAlt.BackColor = Color.Transparent;
        tlpGirisAlt.ColumnCount = 2;
        tlpGirisAlt.RowCount = 1;
        tlpGirisAlt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpGirisAlt.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpGirisAlt.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpGirisAlt.Dock = DockStyle.Fill;
        tlpGirisAlt.Margin = Padding.Empty;
        tlpGirisAlt.Controls.Add(lblSayac, 0, 0);
        tlpGirisAlt.Controls.Add(btnGirisTemizle, 1, 0);

        lblSayac.Anchor = AnchorStyles.Left;
        lblSayac.AutoSize = true;
        lblSayac.BackColor = Color.Transparent;
        lblSayac.Font = Tema.KucukFont;
        lblSayac.ForeColor = Tema.Soluk;
        lblSayac.Text = "0 / 500 bayt";

        btnGirisTemizle.Anchor = AnchorStyles.None;
        btnGirisTemizle.Font = Tema.KucukButonFont;
        btnGirisTemizle.Size = new Size(88, 28);
        btnGirisTemizle.Stil = ButonStili.Ikincil;
        btnGirisTemizle.Text = "Temizle";
        btnGirisTemizle.Click += btnGirisTemizle_Click;

        // --- çeviri kartı
        kartSonuc.Dock = DockStyle.Fill;
        kartSonuc.Margin = new Padding(6, 6, 0, 6);
        kartSonuc.Padding = new Padding(16, 12, 16, 8);
        kartSonuc.Controls.Add(tlpSonuc);

        tlpSonuc.BackColor = Color.Transparent;
        tlpSonuc.ColumnCount = 1;
        tlpSonuc.RowCount = 3;
        tlpSonuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSonuc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSonuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpSonuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tlpSonuc.Dock = DockStyle.Fill;
        tlpSonuc.Margin = Padding.Empty;
        tlpSonuc.Controls.Add(lblSonucBaslik, 0, 0);
        tlpSonuc.Controls.Add(txtSonuc, 0, 1);
        tlpSonuc.Controls.Add(tlpSonucAlt, 0, 2);

        lblSonucBaslik.Anchor = AnchorStyles.Left;
        lblSonucBaslik.AutoSize = true;
        lblSonucBaslik.BackColor = Color.Transparent;
        lblSonucBaslik.Font = Tema.KartBaslikFont;
        lblSonucBaslik.ForeColor = Tema.Birincil;
        lblSonucBaslik.Margin = new Padding(0, 0, 0, 8);
        lblSonucBaslik.Text = "Çeviri";

        txtSonuc.Dock = DockStyle.Fill;
        txtSonuc.Font = Tema.MetinFont;
        txtSonuc.Margin = Padding.Empty;
        txtSonuc.Multiline = true;
        txtSonuc.ReadOnly = true;
        txtSonuc.ScrollBars = ScrollBars.Vertical;
        txtSonuc.BorderStyle = BorderStyle.None;
        txtSonuc.BackColor = Tema.Kart;
        txtSonuc.ForeColor = Tema.Metin;

        tlpSonucAlt.BackColor = Color.Transparent;
        tlpSonucAlt.ColumnCount = 2;
        tlpSonucAlt.RowCount = 1;
        tlpSonucAlt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSonucAlt.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpSonucAlt.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpSonucAlt.Dock = DockStyle.Fill;
        tlpSonucAlt.Margin = Padding.Empty;
        tlpSonucAlt.Controls.Add(lblSonucBilgi, 0, 0);
        tlpSonucAlt.Controls.Add(btnKopyala, 1, 0);

        lblSonucBilgi.Anchor = AnchorStyles.Left;
        lblSonucBilgi.AutoSize = true;
        lblSonucBilgi.BackColor = Color.Transparent;
        lblSonucBilgi.Font = Tema.KucukFont;
        lblSonucBilgi.ForeColor = Tema.Soluk;
        lblSonucBilgi.Text = "Çeviri burada görünecek";

        btnKopyala.Anchor = AnchorStyles.None;
        btnKopyala.Font = Tema.KucukButonFont;
        btnKopyala.Size = new Size(88, 28);
        btnKopyala.Stil = ButonStili.Ikincil;
        btnKopyala.Text = "Kopyala";
        btnKopyala.Click += btnKopyala_Click;

        // ------------------------------------------------------------ çevir butonu
        btnCevir.Dock = DockStyle.Fill;
        btnCevir.Font = Tema.ButonFont;
        btnCevir.Margin = new Padding(0, 6, 0, 6);
        btnCevir.Radius = 12;
        btnCevir.Stil = ButonStili.Birincil;
        btnCevir.Text = "Çevir";
        btnCevir.Click += btnCevir_Click;

        // ------------------------------------------------------------ geçmiş kartı
        kartGecmis.Dock = DockStyle.Fill;
        kartGecmis.Margin = new Padding(0, 6, 0, 0);
        kartGecmis.Padding = new Padding(16, 10, 16, 10);
        kartGecmis.Controls.Add(tlpGecmis);

        tlpGecmis.BackColor = Color.Transparent;
        tlpGecmis.ColumnCount = 1;
        tlpGecmis.RowCount = 2;
        tlpGecmis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpGecmis.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tlpGecmis.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpGecmis.Dock = DockStyle.Fill;
        tlpGecmis.Margin = Padding.Empty;
        tlpGecmis.Controls.Add(tlpGecmisUst, 0, 0);
        tlpGecmis.Controls.Add(lvGecmis, 0, 1);

        tlpGecmisUst.BackColor = Color.Transparent;
        tlpGecmisUst.ColumnCount = 3;
        tlpGecmisUst.RowCount = 1;
        tlpGecmisUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpGecmisUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpGecmisUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpGecmisUst.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpGecmisUst.Dock = DockStyle.Fill;
        tlpGecmisUst.Margin = Padding.Empty;
        tlpGecmisUst.Controls.Add(lblGecmis, 0, 0);
        tlpGecmisUst.Controls.Add(btnKaydet, 1, 0);
        tlpGecmisUst.Controls.Add(btnGecmisTemizle, 2, 0);

        lblGecmis.Anchor = AnchorStyles.Left;
        lblGecmis.AutoSize = true;
        lblGecmis.BackColor = Color.Transparent;
        lblGecmis.Font = Tema.KartBaslikFont;
        lblGecmis.ForeColor = Tema.Metin;
        lblGecmis.Text = "Çeviri geçmişi";

        btnKaydet.Anchor = AnchorStyles.None;
        btnKaydet.Font = Tema.KucukButonFont;
        btnKaydet.Margin = new Padding(0, 0, 8, 0);
        btnKaydet.Size = new Size(132, 28);
        btnKaydet.Stil = ButonStili.Ikincil;
        btnKaydet.Text = "Dosyaya kaydet";
        btnKaydet.Click += btnKaydet_Click;

        btnGecmisTemizle.Anchor = AnchorStyles.None;
        btnGecmisTemizle.Font = Tema.KucukButonFont;
        btnGecmisTemizle.Size = new Size(88, 28);
        btnGecmisTemizle.Stil = ButonStili.Ikincil;
        btnGecmisTemizle.Text = "Temizle";
        btnGecmisTemizle.Click += btnGecmisTemizle_Click;

        lvGecmis.BackColor = Tema.Kart;
        lvGecmis.BorderStyle = BorderStyle.None;
        lvGecmis.Columns.AddRange(new ColumnHeader[] { colSaat, colYon, colKaynak, colSonuc });
        lvGecmis.Dock = DockStyle.Fill;
        lvGecmis.Font = Tema.KucukFont;
        lvGecmis.ForeColor = Tema.Metin;
        lvGecmis.FullRowSelect = true;
        lvGecmis.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        lvGecmis.Margin = Padding.Empty;
        lvGecmis.MultiSelect = false;
        lvGecmis.View = View.Details;
        lvGecmis.Controls.Add(lblBos);
        lvGecmis.DoubleClick += lvGecmis_DoubleClick;
        lvGecmis.Resize += lvGecmis_Resize;

        colSaat.Text = "Saat";
        colSaat.Width = 60;
        colYon.Text = "Yön";
        colYon.Width = 170;
        colKaynak.Text = "Kaynak metin";
        colKaynak.Width = 200;
        colSonuc.Text = "Çeviri";
        colSonuc.Width = 200;

        lblBos.BackColor = Tema.Kart;
        lblBos.Dock = DockStyle.Fill;
        lblBos.Font = Tema.Yazi;
        lblBos.ForeColor = Tema.Soluk;
        lblBos.Text = "Henüz çeviri yapılmadı.\r\nBir metin çevirdiğinizde burada listelenir. Satıra çift tıklayarak geri yükleyebilirsiniz.";
        lblBos.TextAlign = ContentAlignment.MiddleCenter;

        // ------------------------------------------------------------ durum çubuğu
        pnlDurum.BackColor = Tema.Kart;
        pnlDurum.Dock = DockStyle.Fill;
        pnlDurum.Margin = Padding.Empty;
        pnlDurum.Padding = new Padding(20, 0, 20, 0);
        pnlDurum.Controls.Add(tlpDurum);

        tlpDurum.BackColor = Color.Transparent;
        tlpDurum.ColumnCount = 3;
        tlpDurum.RowCount = 1;
        tlpDurum.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpDurum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpDurum.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
        tlpDurum.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpDurum.Dock = DockStyle.Fill;
        tlpDurum.Margin = Padding.Empty;
        tlpDurum.Controls.Add(lblNokta, 0, 0);
        tlpDurum.Controls.Add(lblDurum, 1, 0);
        tlpDurum.Controls.Add(prgBekle, 2, 0);

        lblNokta.Anchor = AnchorStyles.Left;
        lblNokta.AutoSize = true;
        lblNokta.BackColor = Color.Transparent;
        lblNokta.Font = Tema.Yazi;
        lblNokta.ForeColor = Tema.Soluk;
        lblNokta.Margin = new Padding(0, 0, 8, 0);
        lblNokta.Text = "●";

        lblDurum.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblDurum.AutoEllipsis = true;
        lblDurum.BackColor = Color.Transparent;
        lblDurum.Font = Tema.KucukFont;
        lblDurum.ForeColor = Tema.Soluk;
        lblDurum.Margin = Padding.Empty;
        lblDurum.Size = new Size(200, 20);
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;

        prgBekle.Anchor = AnchorStyles.Right;
        prgBekle.MarqueeAnimationSpeed = 25;
        prgBekle.Size = new Size(120, 8);
        prgBekle.Style = ProgressBarStyle.Marquee;
        prgBekle.Visible = false;

        // ------------------------------------------------------------ form
        AcceptButton = btnCevir;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Tema.Zemin;
        ClientSize = new Size(860, 700);
        Controls.Add(tlpKok);
        Font = Tema.Yazi;
        MinimumSize = new Size(780, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Çok Dilli Sözlük ve Çeviri";
        ResumeLayout(false);
    }

    private TableLayoutPanel tlpKok = null!;
    private Panel pnlBaslik = null!;
    private Label lblBaslik = null!;
    private Label lblAltBaslik = null!;
    private Panel pnlIcerik = null!;
    private TableLayoutPanel tlpAna = null!;
    private KartPanel kartDil = null!;
    private TableLayoutPanel tlpDil = null!;
    private Label lblKaynak = null!;
    private ComboBox cmbKaynak = null!;
    private ModernButon btnDegistir = null!;
    private Label lblHedef = null!;
    private ComboBox cmbHedef = null!;
    private TableLayoutPanel tlpMetin = null!;
    private KartPanel kartGiris = null!;
    private TableLayoutPanel tlpGiris = null!;
    private Label lblGirisBaslik = null!;
    private TextBox txtGiris = null!;
    private TableLayoutPanel tlpGirisAlt = null!;
    private Label lblSayac = null!;
    private ModernButon btnGirisTemizle = null!;
    private KartPanel kartSonuc = null!;
    private TableLayoutPanel tlpSonuc = null!;
    private Label lblSonucBaslik = null!;
    private TextBox txtSonuc = null!;
    private TableLayoutPanel tlpSonucAlt = null!;
    private Label lblSonucBilgi = null!;
    private ModernButon btnKopyala = null!;
    private ModernButon btnCevir = null!;
    private KartPanel kartGecmis = null!;
    private TableLayoutPanel tlpGecmis = null!;
    private TableLayoutPanel tlpGecmisUst = null!;
    private Label lblGecmis = null!;
    private ModernButon btnKaydet = null!;
    private ModernButon btnGecmisTemizle = null!;
    private ListView lvGecmis = null!;
    private ColumnHeader colSaat = null!;
    private ColumnHeader colYon = null!;
    private ColumnHeader colKaynak = null!;
    private ColumnHeader colSonuc = null!;
    private Label lblBos = null!;
    private Panel pnlDurum = null!;
    private TableLayoutPanel tlpDurum = null!;
    private Label lblNokta = null!;
    private Label lblDurum = null!;
    private ProgressBar prgBekle = null!;
}
