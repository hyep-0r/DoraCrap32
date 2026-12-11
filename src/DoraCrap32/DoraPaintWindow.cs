using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace DoraCrap32;

public sealed class DoraPaintWindow : Form
{
    private readonly PaintSurface surface = new() { Dock = DockStyle.Fill, BackColor = Color.White };
    private Color selected = Color.Black;

    public DoraPaintWindow()
    {
        Text = "Dora Paint — surprisingly usable";
        Size = new Size(900, 650);
        StartPosition = FormStartPosition.CenterParent;
        var tools = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(5) };
        AddColor("Black", Color.Black); AddColor("Red", Color.Red); AddColor("Blue", Color.Blue);
        AddColor("Green", Color.Green); AddColor("Pink", Color.HotPink);
        var clear = new Button { Text = "Clear canvas" };
        clear.Click += (_, _) => surface.ClearCanvas();
        var save = new Button { Text = "Save PNG" };
        save.Click += (_, _) => {
            using var dialog = new SaveFileDialog { Filter = "PNG image|*.png", FileName = "my-dora-art.png" };
            if (dialog.ShowDialog(this) == DialogResult.OK) surface.Save(dialog.FileName);
        };
        tools.Controls.Add(clear); tools.Controls.Add(save);
        Controls.Add(surface); Controls.Add(tools);

        void AddColor(string name, Color color)
        {
            var b = new Button { Text = name, BackColor = color, ForeColor = color.GetBrightness() < .45f ? Color.White : Color.Black };
            b.Click += (_, _) => selected = color; tools.Controls.Add(b);
        }
        surface.BrushColor = selected;
        surface.MouseDown += (_, _) => surface.BrushColor = selected;
        surface.MouseMove += (_, _) => surface.BrushColor = selected;
    }
}

internal sealed class PaintSurface : Panel
{
    private readonly Bitmap drawing = new(1600, 1000);
    private Point previous;
    private bool drawingNow;
    public Color BrushColor { get; set; } = Color.Black;
    public PaintSurface() { DoubleBuffered = true; }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { drawingNow = true; previous = e.Location; } }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); drawingNow = false; }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!drawingNow) return;
        using var g = Graphics.FromImage(drawing);
        using var pen = new Pen(BrushColor, 5) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round };
        g.DrawLine(pen, previous, e.Location); previous = e.Location; Invalidate();
    }
    protected override void OnPaint(PaintEventArgs e) { base.OnPaint(e); e.Graphics.DrawImage(drawing, 0, 0); }
    public void ClearCanvas() { using var g = Graphics.FromImage(drawing); g.Clear(Color.White); Invalidate(); }
    public void Save(string path) => drawing.Save(path, ImageFormat.Png);
}