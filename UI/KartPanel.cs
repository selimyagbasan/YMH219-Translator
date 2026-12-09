using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace YMH219Translator.UI;

/// <summary>Beyaz, ince kenarlıklı ve köşeleri yuvarlatılmış kart paneli.</summary>
public class KartPanel : Panel
{
    [DefaultValue(12)]
    public int Radius { get; set; } = 12;

    public KartPanel()
    {
        SetStyle(ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
        BackColor = Tema.Zemin; // köşelerde görünen zemin rengi
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var alan = new Rectangle(0, 0, Width - 1, Height - 1);
        using var yol = Tema.YuvarlakYol(alan, Radius);
        using var dolgu = new SolidBrush(Tema.Kart);
        using var kalem = new Pen(Tema.Kenarlik);

        e.Graphics.FillPath(dolgu, yol);
        e.Graphics.DrawPath(kalem, yol);
    }
}
