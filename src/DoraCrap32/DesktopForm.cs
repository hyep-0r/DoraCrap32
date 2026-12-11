using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace DoraCrap32;

public sealed class DesktopForm : Form
{
    private readonly FlowLayoutPanel icons = new();
    private readonly Label status = new();
    private readonly Label dora = new();
    private bool speechEnabled = true;
    private Point dragScreenStart;
    private Point doraStart;
    private bool dragging;

    public DesktopForm()
    {
        Text = "DoraCrap32 — Bk Personal Edition";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1100, 680);
        MinimumSize = new Size(850, 540);
        BackColor = Color.FromArgb(0, 105, 164);
        Font = new Font("Segoe UI", 10);
        KeyPreview = true;

        Controls.Add(new Label { Text = "DoraCrap32", AutoSize = true, ForeColor = Color.White,
            Font = new Font("Segoe UI", 25, FontStyle.Bold), Location = new Point(28, 22) });
        Controls.Add(new Label { Text = "The operating system that barely operates.", AutoSize = true,
            ForeColor = Color.White, Location = new Point(32, 68) });

        icons.Location = new Point(28, 125);
        icons.Size = new Size(780, 440);
        icons.BackColor = Color.Transparent;
        icons.WrapContents = true;
        icons.FlowDirection = FlowDirection.TopDown;
        icons.Padding = new Padding(4);
        Controls.Add(icons);

        AddApp("🌐", "Dora Browse", () => new BrowserWindow().Show(this));
        AddApp("🌦", "Weather", OpenWeather);
        AddApp("📝", "Notes", OpenNotes);
        AddApp("🗺", "Maps", () => FakeCrash("maps.exe is not a valid DoraCrap32 application."));
        AddApp("🎨", "Paint", LaunchPaint);
        AddApp("🛡", "Virus Protection", () => DoraSays("Your computer is 100% safe. I checked by looking at it."));
        AddApp("⚙", "Preferences", OpenPreferences);
        AddApp("📁", "File Explorer", () => DoraSays("Files? What files? I don't see any files."));
        AddApp("❌", "Uninstall Dora", () => DoraSays("No. I live here now."));

        dora.Text = "DORA\n(DRAG ME AROUND)\nADMINISTRATOR OF EVERYTHING";
        dora.AutoSize = false;
        dora.TextAlign = ContentAlignment.MiddleCenter;
        dora.BackColor = Color.FromArgb(235, 255, 214);
        dora.ForeColor = Color.DarkRed;
        dora.Font = new Font("Segoe UI", 13, FontStyle.Bold);
        dora.Size = new Size(240, 150);
        dora.Location = new Point(825, 150);
        dora.BorderStyle = BorderStyle.FixedSingle;
        dora.Cursor = Cursors.SizeAll;
        dora.MouseDown += DoraMouseDown;
        dora.MouseMove += DoraMouseMove;
        dora.MouseUp += (_, _) => dragging = false;
        Controls.Add(dora);

        var taskbar = new Panel { Dock = DockStyle.Bottom, Height = 42, BackColor = Color.FromArgb(28, 28, 38) };
        Controls.Add(taskbar);
        var start = new Button { Text = "Dora", FlatStyle = FlatStyle.Flat, ForeColor = Color.White,
            BackColor = Color.FromArgb(55, 55, 70), Location = new Point(5, 5), Size = new Size(80, 32) };
        start.FlatAppearance.BorderSize = 0;
        start.Click += (_, _) => DoraSays("You pressed the start button. Congratulations.");
        taskbar.Controls.Add(start);

        status.Text = "Everything is working (probably)";
        status.ForeColor = Color.White;
        status.AutoSize = true;
        status.Location = new Point(100, 11);
        taskbar.Controls.Add(status);

        var clock = new Label { Text = "12:00 PM", ForeColor = Color.White, AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(1000, 11) };
        taskbar.Controls.Add(clock);

        KeyDown += (_, e) => {
            if (e.Control && e.Shift && e.KeyCode == Keys.Escape)
                DoraSays("YOU DON'T TRUST ME? WHY ARE YOU OPENING TASK MANAGER?");
        };
        Shown += (_, _) => DoraSays("Hi! I'm Dora. Welcome to my operating system. Don't change anything.");
    }

    private void DoraMouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        dragging = true;
        dragScreenStart = Cursor.Position;
        doraStart = dora.Location;
        dora.BringToFront();
    }

    private void DoraMouseMove(object? sender, MouseEventArgs e)
    {
        if (!dragging) return;
        var cursor = Cursor.Position;
        var next = doraStart;
        next.Offset(cursor.X - dragScreenStart.X, cursor.Y - dragScreenStart.Y);
        next.X = Math.Clamp(next.X, 0, ClientSize.Width - dora.Width);
        next.Y = Math.Clamp(next.Y, 0, ClientSize.Height - dora.Height - 42);
        dora.Location = next;
    }

    private void AddApp(string symbol, string name, Action action)
    {
        var button = new Button { Text = symbol + Environment.NewLine + name,
            TextAlign = ContentAlignment.MiddleCenter, Size = new Size(125, 88),
            Margin = new Padding(4), BackColor = Color.FromArgb(240, 245, 255),
            FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9) };
        button.FlatAppearance.BorderColor = Color.FromArgb(30, 75, 120);
        button.Click += (_, _) => action();
        icons.Controls.Add(button);
    }

    private void DoraSays(string message)
    {
        status.Text = "Dora has something to say.";
        Speak(message);
        using var dialog = new DoraDialog(message);
        dialog.ShowDialog(this);
    }

    private void FakeCrash(string reason)
    {
        using var crash = new Form {
            Text = "DoraCrap32 — CRITICAL DORA ERROR",
            StartPosition = FormStartPosition.Manual,
            Bounds = Screen.FromControl(this).Bounds,
            FormBorderStyle = FormBorderStyle.None,
            WindowState = FormWindowState.Maximized,
            BackColor = Color.DarkRed, ForeColor = Color.White,
            KeyPreview = true, ShowInTaskbar = true
        };
        var message = new Label { Dock = DockStyle.Fill, Padding = new Padding(70),
            TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Consolas", 20, FontStyle.Bold),
            Text = ": (\r\n\r\nYOUR DORACRAP32 SESSION HAS BEEN OFFENDED\r\n\r\n" + reason +
                   "\r\n\r\nError code: DORA_000000_NOT_MY_FAULT" };
        var restart = new Button { Text = "Restart Dora (not Windows)", Dock = DockStyle.Bottom, Height = 64,
            Font = new Font("Segoe UI", 13, FontStyle.Bold) };
        restart.Click += (_, _) => crash.Close();
        crash.Controls.Add(message);
        crash.Controls.Add(restart);
        crash.KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) crash.Close(); };
        Speak("A fatal error occurred. And it's your fault.");
        crash.ShowDialog(this);
    }

    private void Speak(string message)
    {
        if (!speechEnabled) return;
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
            catch { /* SAPI is optional; text dialogue still works. */ }
        });
    }

    private void OpenWeather()
    {
        using var form = MakeWindow("Dora Weather", 430, 260);
        var label = new Label { Dock = DockStyle.Top, Height = 90, TextAlign = ContentAlignment.MiddleCenter,
            Text = "Weather: Sunny\r\nTemperature: 72°F\r\nBecause Fahrenheit is better. Probably." };
        var celsius = new Button { Text = "Show Celsius", Dock = DockStyle.Top, Height = 45 };
        celsius.Click += (_, _) => { form.Close(); FakeCrash("Celsius is not supported in this household."); };
        form.Controls.Add(celsius); form.Controls.Add(label); form.ShowDialog(this);
    }

    private void OpenNotes()
    {
        using var form = MakeWindow("Dora Notes", 500, 330);
        var entry = new TextBox { Dock = DockStyle.Top };
        var save = new Button { Text = "Save one word", Dock = DockStyle.Top, Height = 40 };
        var output = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
            Text = "You may write exactly one word. Don't get ambitious." };
        save.Click += (_, _) => {
            if (entry.Text.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).Length > 1) {
                form.Hide();
                FakeCrash("Dora Notes detected more than one word. Unacceptable.");
                form.Show();
            } else output.Text = "Saved: " + entry.Text.Trim();
        };
        form.Controls.Add(output); form.Controls.Add(save); form.Controls.Add(entry); form.ShowDialog(this);
    }

    private void OpenPreferences()
    {
        using var form = MakeWindow("Dora Preferences", 430, 250);
        var speech = new CheckBox { Text = "Dora is allowed to speak (Windows SAPI)",
            Checked = speechEnabled, Dock = DockStyle.Top, Height = 48, Padding = new Padding(12) };
        speech.CheckedChanged += (_, _) => speechEnabled = speech.Checked;
        var test = new Button { Text = "Test voice", Dock = DockStyle.Top, Height = 48 };
        test.Click += (_, _) => Speak("Testing. I sound amazing. You're welcome.");
        var wallpaper = new Button { Text = "Change wallpaper", Dock = DockStyle.Top, Height = 48 };
        wallpaper.Click += (_, _) => DoraSays("No. This wallpaper is my brand.");
        form.Controls.Add(wallpaper); form.Controls.Add(test); form.Controls.Add(speech);
        form.ShowDialog(this);
    }

    private void LaunchPaint()
    {
        try { Process.Start(new ProcessStartInfo("mspaint.exe") { UseShellExecute = true }); }
        catch { DoraSays("Paint has gone missing. Skill issue."); }
    }

    private static Form MakeWindow(string title, int width, int height) => new() {
        Text = title, StartPosition = FormStartPosition.CenterParent,
        ClientSize = new Size(width, height), FormBorderStyle = FormBorderStyle.FixedDialog,
        MaximizeBox = false, MinimizeBox = false
    };
}

internal sealed class DoraDialog : Form
{
    public DoraDialog(string message)
    {
        Text = "Dora says";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(440, 190);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        var label = new Label { Dock = DockStyle.Fill, Padding = new Padding(22),
            TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 12, FontStyle.Bold),
            Text = message };
        var close = new Button { Text = "OK", Dock = DockStyle.Bottom, Height = 38 };
        close.Click += (_, _) => Close();
        Controls.Add(label); Controls.Add(close);
    }
}
