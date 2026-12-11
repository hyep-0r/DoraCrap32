using System.Drawing;
using System.Windows.Forms;

namespace DoraCrap32;

public sealed class GameHubWindow : Form
{
    public GameHubWindow()
    {
        Text = "Dora Games";
        ClientSize = new Size(620, 520);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(255, 245, 220);

        var title = new Label
        {
            Text = "DORA GAMES\r\nFour games. Zero quality assurance.",
            Dock = DockStyle.Top, Height = 92, TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 20, FontStyle.Bold)
        };
        Controls.Add(title);

        var list = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(18),
            FlowDirection = FlowDirection.TopDown, WrapContents = false,
            AutoScroll = true
        };
        Controls.Add(list);
        list.BringToFront();

        AddGame("Minecraft 2", "The sequel nobody asked for. Definitely real.", () => new DoraRollWindow().Show(this));
        AddGame("Dora Roll", "Click here for a totally normal game. Trust me.", () => new DoraRollWindow().Show(this));
        AddGame("Boots Clicker", "Click Boots. That's the entire game.", () => new BootsClickerWindow().Show(this));
        AddGame("Find the Backpack", "Find Dora's backpack. It is probably not where you left it.", () => new BackpackHuntWindow().Show(this));
        AddGame("Swiper Says", "A reaction game made by someone who hates reaction games.", () => new SwiperSaysWindow().Show(this));
        
        void AddGame(string name, string description, Action launch)
        {
            var button = new Button
            {
                Text = name + Environment.NewLine + description,
                Width = 550, Height = 68, TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10, FontStyle.Bold), Margin = new Padding(4)
            };
            button.Click += (_, _) => launch();
            list.Controls.Add(button);
        }
    }
}

// Minecraft 2 is a fake listing. Launching it sends the user straight into Dora Roll.
internal sealed class DoraRollWindow : Form
{
    private readonly System.Windows.Forms.Timer revealTimer = new() { Interval = 900 };
    private readonly Label headline = new();
    private readonly DoraAvatar dora = new();
    private bool revealed;

    public DoraRollWindow()
    {
        Text = "Dora Roll";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(820, 560);
        BackColor = Color.Black;
        ForeColor = Color.White;

        headline.Dock = DockStyle.Top;
        headline.Height = 100;
        headline.TextAlign = ContentAlignment.MiddleCenter;
        headline.Font = new Font("Segoe UI", 25, FontStyle.Bold);
        headline.Text = "Loading Dora Roll...";
        Controls.Add(headline);

        dora.Size = new Size(320, 360);
        dora.Location = new Point(250, 110);
        dora.Visible = false;
        Controls.Add(dora);

        var footer = new Label
        {
            Text = "DoraWifi Premium • 0 Mbps • 100% Dora",
            Dock = DockStyle.Bottom, Height = 38,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.LightGray
        };
        Controls.Add(footer);

        revealTimer.Tick += (_, _) => Reveal();
        revealTimer.Start();
        Shown += (_, _) => revealTimer.Start();
        FormClosed += (_, _) => revealTimer.Stop();
    }

    private void Reveal()
    {
        if (revealed) return;
        revealed = true;
        revealTimer.Stop();
        BackColor = Color.FromArgb(45, 0, 65);
        headline.Text = "YOU'VE BEEN DORA-ROLLED";
        dora.Visible = true;
        dora.BringToFront();
        Speak("Surprise. You've been Dora rolled. Did you really think Minecraft 2 was real?");
    }

    private static void Speak(string message)
    {
        _ = Task.Run(() =>
        {
            try
            {
                var type = Type.GetTypeFromProgID("SAPI.SpVoice");
                if (type is null) return;
                dynamic voice = Activator.CreateInstance(type)!;
                voice.Volume = 100;
                voice.Rate = 0;
                voice.Speak(message, 0);
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(voice);
            }
            catch { }
        });
    }
}

internal sealed class BootsClickerWindow : Form
{
    private int clicks;
    private readonly Label count = new() { Dock = DockStyle.Top, Height = 70, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 18, FontStyle.Bold) };

    public BootsClickerWindow()
    {
        Text = "Boots Clicker";
        ClientSize = new Size(420, 300);
        StartPosition = FormStartPosition.CenterParent;
        count.Text = "Boots has been clicked 0 times";
        var click = new Button { Text = "CLICK BOOTS", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 22, FontStyle.Bold), BackColor = Color.Orange };
        click.Click += (_, _) => { clicks++; count.Text = $"Boots has been clicked {clicks} times"; click.Text = clicks % 10 == 0 ? "STOP CLICKING ME" : "CLICK BOOTS"; };
        Controls.Add(click);
        Controls.Add(count);
    }
}

internal sealed class BackpackHuntWindow : Form
{
    private readonly Random random = new();
    private int target;
    private int attempts;
    private readonly Label info = new() { Dock = DockStyle.Top, Height = 55, TextAlign = ContentAlignment.MiddleCenter, Text = "Dora lost her backpack. Find it." };

    public BackpackHuntWindow()
    {
        Text = "Find the Backpack";
        ClientSize = new Size(500, 430);
        StartPosition = FormStartPosition.CenterParent;
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 3, Padding = new Padding(12) };
        for (int i = 0; i < 3; i++) { grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f)); grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f)); }
        target = random.Next(9);
        for (int i = 0; i < 9; i++)
        {
            int cell = i;
            var b = new Button { Text = "?", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 20, FontStyle.Bold), Margin = new Padding(5) };
            b.Click += (_, _) =>
            {
                if (cell == target) { b.Text = "🎒"; info.Text = $"You found it in {attempts + 1} tries. Dora claims she put it there."; foreach (Control c in grid.Controls) c.Enabled = false; }
                else { attempts++; b.Text = "❌"; b.Enabled = false; info.Text = $"Not there. Attempts: {attempts}"; }
            };
            grid.Controls.Add(b, i % 3, i / 3);
        }
        Controls.Add(grid);
        Controls.Add(info);
    }
}

internal sealed class SwiperSaysWindow : Form
{
    private readonly Label prompt = new() { Dock = DockStyle.Top, Height = 90, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 16, FontStyle.Bold), Text = "Wait for SWIPE!" };
    private readonly Button swipe = new() { Text = "SWIPE", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 25, FontStyle.Bold) };
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 1800 };
    private bool ready;
    private int score;

    public SwiperSaysWindow()
    {
        Text = "Swiper Says";
        ClientSize = new Size(420, 300);
        StartPosition = FormStartPosition.CenterParent;
        Controls.Add(swipe);
        Controls.Add(prompt);
        swipe.Click += (_, _) =>
        {
            if (!ready) { score = 0; prompt.Text = "TOO EARLY. SWIPER GOT YOU."; }
            else { score++; prompt.Text = $"Good. Score: {score}. Wait again..."; }
            ready = false;
            timer.Stop();
            timer.Start();
        };
        timer.Tick += (_, _) => { timer.Stop(); ready = true; prompt.Text = "NOW! SWIPE!"; };
        Shown += (_, _) => timer.Start();
        FormClosed += (_, _) => timer.Stop();
    }
}