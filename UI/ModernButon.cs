using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace YMH219Translator.UI;

public enum ButonStili
{
    /// <summary>Dolu renkli ana eylem butonu.</summary>
    Birincil,
    /// <summary>Beyaz zeminli, kenarlıklı yardımcı buton.</summary>
    Ikincil
}

/// <summary>Yuvarlak köşeli, üzerine gelince/basılınca renk değiştiren düz buton.</summary>
public class ModernButon : Button
{
    private bool _ustunde;
    private bool _basili;

    [DefaultValue(ButonStili.Birincil)]
    public ButonStili Stil { get; set; } = ButonStili.Birincil;

    [DefaultValue(10)]
    public int Radius { get; set; } = 10;

    public ModernButon()
    {
        SetStyle(ControlStyles.UserPaint |
                 ControlStyles.SupportsTransparentBackColor |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.OptimizedDoubleBuffer, true);

        BackColor = Color.Transparent;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
    }

    protected override void OnMouseEnter(EventArgs e) { _ustunde = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _ustunde = false; _basili = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _basili = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _basili = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Color dolgu, yazi;
        Color? kenar = null;

        if (Stil == ButonStili.Birincil)
        {
            dolgu = !Enabled ? Tema.Pasif
                  : _basili ? Tema.BirincilBasili
                  : _ustunde ? Tema.BirincilHover
                  : Tema.Birincil;
            yazi = Color.White;
        }
        else
        {
            dolgu = !Enabled ? Tema.Kart
                  : _basili ? Tema.VurguKoyu
                  : _ustunde ? Tema.Vurgu
                  : Tema.Kart;
            kenar = _ustunde && Enabled ? Tema.Birincil : Tema.Kenarlik;
            yazi = Enabled ? Tema.Birincil : Tema.Soluk;
        }

        var alan = new Rectangle(0, 0, Width - 1, Height - 1);
        using var yol = Tema.YuvarlakYol(alan, Radius);
        using var firca = new SolidBrush(dolgu);
        g.FillPath(firca, yol);

        if (kenar is Color k)
        {
            using var kalem = new Pen(k);
            g.DrawPath(kalem, yol);
        }

        TextRenderer.DrawText(g, Text, Font, ClientRectangle, yazi,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
    }
}
