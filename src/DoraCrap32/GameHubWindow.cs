using System.Drawing;
using System.Windows.Forms;

namespace DoraCrap32;

public sealed class GameHubWindow : Form
{
    public GameHubWindow()
    {
        Text = "Dora Games";
        Size = new Size(620, 420);
        StartPosition = FormStartPosition.CenterParent;
        var title = new Label { Text = "DORA GAMES", Dock = DockStyle.Top, Height = 70,
            TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 24, FontStyle.Bold) };
        var minecraft = new Button { Text = "Minecraft 2\r\nMine blocks. Place blocks. Sue Mojang.", Dock = DockStyle.Top, Height = 105 };
        var roll = new Button { Text = "Dora Roll\r\nA rolling ball game. Dora claims she invented gravity.", Dock = DockStyle.Top, Height = 105 };
        minecraft.Click += (_, _) => new MinecraftTwoWindow().Show(this);
        roll.Click += (_, _) => new DoraRollWindow().Show(this);
        Controls.Add(roll); Controls.Add(minecraft); Controls.Add(title);
    }
}

internal sealed class MinecraftTwoWindow : Form
{
    private readonly WorldPanel world = new() { Dock = DockStyle.Fill };
    public MinecraftTwoWindow()
    {
        Text = "Minecraft 2 — legally distinct block game";
        Size = new Size(720, 620); StartPosition = FormStartPosition.CenterParent;
        Controls.Add(world);
        KeyPreview = true;
        KeyDown += (_, e) => {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) world.Move(-1, 0);
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) world.Move(1, 0);
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W) world.Move(0, -1);
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S) world.Move(0, 1);
        };
    }
}

internal sealed class WorldPanel : Panel
{
    private readonly int[,] blocks = new int[22, 17];
    private int px = 8, py = 6;
    public WorldPanel() { DoubleBuffered = true; for (int x=0;x<22;x++) for (int y=0;y<17;y++) blocks[x,y] = y > 11 ? 1 : 0; MouseClick += (_, e) => { int x=e.X/30, y=e.Y/30; if(x>=0&&x<22&&y>=0&&y<17) { blocks[x,y] = blocks[x,y] == 0 ? 1 : 0; Invalidate(); } }; }
    public void Move(int x, int y) { px=Math.Clamp(px+x,0,21); py=Math.Clamp(py+y,0,16); Invalidate(); }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e); var g=e.Graphics;
        for(int x=0;x<22;x++) for(int y=0;y<17;y++) { var r=new Rectangle(x*30,y*30,30,30); using var b=new SolidBrush(blocks[x,y]==1?Color.ForestGreen:Color.LightSkyBlue); g.FillRectangle(b,r); g.DrawRectangle(Pens.Gray,r); }
        using var player=new SolidBrush(Color.OrangeRed); g.FillEllipse(player,px*30+4,py*30+4,22,22);
        g.DrawString("WASD / arrows to move • click blocks to mine/place • Dora says this is Minecraft 2", SystemFonts.DefaultFont, Brushes.Black, 8, 8);
    }
}

internal sealed class DoraRollWindow : Form
{
    private readonly RollPanel game = new() { Dock = DockStyle.Fill };
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 25 };
    public DoraRollWindow()
    {
        Text = "Dora Roll"; Size = new Size(760, 420); StartPosition = FormStartPosition.CenterParent;
        Controls.Add(game); KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Space) game.Jump(); };
        timer.Tick += (_, _) => game.Step(); timer.Start();
        FormClosed += (_, _) => timer.Stop();
    }
}

internal sealed class RollPanel : Panel
{
    private float ballY=230, velocity=0, obstacleX=700;
    private bool jumping;
    private int score;
    public RollPanel() { DoubleBuffered=true; BackColor=Color.LightSkyBlue; }
    public void Jump() { if(!jumping) { velocity=-12; jumping=true; } }
    public void Step() { velocity+=0.55f; ballY+=velocity; if(ballY>=230){ballY=230;velocity=0;jumping=false;} obstacleX-=7; if(obstacleX< -30){obstacleX=Width+30;score++;} if(obstacleX<105&&obstacleX>55&&ballY>185){obstacleX=Width+30;score=0;} Invalidate(); }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e); var g=e.Graphics; g.FillRectangle(Brushes.ForestGreen,0,260,Width,Height-260);
        g.FillEllipse(Brushes.DarkOrange,65,(int)ballY,42,42); g.FillRectangle(Brushes.DarkRed,(int)obstacleX,220,28,40);
        g.DrawString("SPACE = jump   •   Avoid the Dora-shaped obstacles   •   Score: "+score, new Font("Segoe UI",12,FontStyle.Bold), Brushes.Black, 18, 18);
        g.DrawString("DORA ROLL", new Font("Segoe UI",22,FontStyle.Bold), Brushes.DarkRed, 18, 55);
    }
}