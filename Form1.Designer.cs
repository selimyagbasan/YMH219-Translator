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
        lblKaynak = new Label();
        lblHedef = new Label();
        cmbKaynak = new ComboBox();
        cmbHedef = new ComboBox();
        btnDegistir = new Button();
        txtGiris = new TextBox();
        txtSonuc = new TextBox();
        btnCevir = new Button();
        lblDurum = new Label();
        lblGecmis = new Label();
        lstGecmis = new ListBox();
        btnKaydet = new Button();
        btnTemizle = new Button();
        SuspendLayout();
        //
        // lblKaynak
        //
        lblKaynak.AutoSize = true;
        lblKaynak.Location = new Point(16, 16);
        lblKaynak.Text = "Kaynak dil:";
        //
        // cmbKaynak
        //
        cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynak.Location = new Point(16, 38);
        cmbKaynak.Size = new Size(200, 23);
        //
        // btnDegistir
        //
        btnDegistir.Location = new Point(228, 37);
        btnDegistir.Size = new Size(48, 25);
        btnDegistir.Text = "⇄";
        btnDegistir.Click += btnDegistir_Click;
        //
        // lblHedef
        //
        lblHedef.AutoSize = true;
        lblHedef.Location = new Point(288, 16);
        lblHedef.Text = "Hedef dil:";
        //
        // cmbHedef
        //
        cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedef.Location = new Point(288, 38);
        cmbHedef.Size = new Size(200, 23);
        //
        // txtGiris
        //
        txtGiris.Location = new Point(16, 76);
        txtGiris.Multiline = true;
        txtGiris.ScrollBars = ScrollBars.Vertical;
        txtGiris.Size = new Size(472, 100);
        txtGiris.PlaceholderText = "Çevrilecek metni buraya yazın...";
        txtGiris.MaxLength = 400;
        //
        // btnCevir
        //
        btnCevir.Location = new Point(16, 186);
        btnCevir.Size = new Size(472, 32);
        btnCevir.Text = "Çevir";
        btnCevir.Click += btnCevir_Click;
        //
        // txtSonuc
        //
        txtSonuc.Location = new Point(16, 228);
        txtSonuc.Multiline = true;
        txtSonuc.ReadOnly = true;
        txtSonuc.ScrollBars = ScrollBars.Vertical;
        txtSonuc.Size = new Size(472, 100);
        txtSonuc.PlaceholderText = "Çeviri burada görünecek";
        //
        // lblDurum
        //
        lblDurum.AutoSize = false;
        lblDurum.Location = new Point(16, 336);
        lblDurum.Size = new Size(472, 20);
        lblDurum.Text = "Hazır.";
        //
        // lblGecmis
        //
        lblGecmis.AutoSize = true;
        lblGecmis.Location = new Point(16, 366);
        lblGecmis.Text = "Çeviri geçmişi:";
        //
        // lstGecmis
        //
        lstGecmis.HorizontalScrollbar = true;
        lstGecmis.Location = new Point(16, 388);
        lstGecmis.Size = new Size(472, 94);
        //
        // btnKaydet
        //
        btnKaydet.Location = new Point(16, 490);
        btnKaydet.Size = new Size(160, 28);
        btnKaydet.Text = "Geçmişi dosyaya kaydet";
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnTemizle
        //
        btnTemizle.Location = new Point(186, 490);
        btnTemizle.Size = new Size(120, 28);
        btnTemizle.Text = "Geçmişi temizle";
        btnTemizle.Click += btnTemizle_Click;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(504, 533);
        Controls.AddRange(new Control[]
        {
            lblKaynak, cmbKaynak, btnDegistir, lblHedef, cmbHedef,
            txtGiris, btnCevir, txtSonuc, lblDurum,
            lblGecmis, lstGecmis, btnKaydet, btnTemizle
        });
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Çok Dilli Sözlük ve Çeviri";
        AcceptButton = btnCevir;
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblKaynak = null!;
    private Label lblHedef = null!;
    private ComboBox cmbKaynak = null!;
    private ComboBox cmbHedef = null!;
    private Button btnDegistir = null!;
    private TextBox txtGiris = null!;
    private TextBox txtSonuc = null!;
    private Button btnCevir = null!;
    private Label lblDurum = null!;
    private Label lblGecmis = null!;
    private ListBox lstGecmis = null!;
    private Button btnKaydet = null!;
    private Button btnTemizle = null!;
}
