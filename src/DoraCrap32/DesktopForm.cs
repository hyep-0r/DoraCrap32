using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;

namespace DoraCrap32;

public sealed class DesktopForm : Form
{
    private readonly FlowLayoutPanel icons = new();
    private readonly Label clock = new();
    private readonly Label status = new();
    private readonly System.Windows.Forms.Timer clockTimer = new();
    private readonly HashSet<string> rudeWords = new(StringComparer.OrdinalIgnoreCase)
        { "sucks", "stupid", "idiot", "hate", "trash", "crap", "terrible", "bad" };
    private bool doraIsTalking;

    public DesktopForm()
    {
        Text = "DoraCrap32 — Bk Personal Edition";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1100, 680);
        MinimumSize = new Size(850, 540);
        BackColor = Color.FromArgb(0, 105, 164);
        Font = new Font("Segoe UI", 10);
        KeyPreview = true;

        var title = new Label {
            Text = "DoraCrap32", AutoSize = true, ForeColor = Color.White,
            Font = new Font("Segoe UI", 25, FontStyle.Bold), Location = new Point(28, 22)
        };
        Controls.Add(title);

        var subtitle = new Label {
            Text = "The operating system that barely operates.", AutoSize = true,
            ForeColor = Color.White, Location = new Point(32, 68)
        };
        Controls.Add(subtitle);

        icons.Location = new Point(28, 125);
        icons.Size = new Size(780, 440);
        icons.BackColor = Color.Transparent;
        icons.WrapContents = true;
        icons.FlowDirection = FlowDirection.TopDown;
        icons.Padding = new Padding(4);
        Controls.Add(icons);

        AddApp("🌐", "Dora Browse", () => OpenBrowser());
        AddApp("🌦", "Weather", () => OpenWeather());
        AddApp("📝", "Notes", () => OpenNotes());
        AddApp("🗺", "Maps", () => FakeCrash("maps.exe is not a valid DoraCrap32 application."));
        AddApp("🎨", "Paint", () => LaunchPaint());
        AddApp("🛡", "Virus Protection", () => DoraSays("Your computer is 100% safe. I checked by looking at it."));
        AddApp("⚙", "Preferences", () => OpenPreferences());
        AddApp("📁", "File Explorer", () => DoraSays("Files? What files? I don't see any files."));
        AddApp("❌", "Uninstall Dora", () => DoraSays("No. I live here now."));

        var dora = new Label {
            Text = "DORA\n(ADMINISTRATOR\nOF EVERYTHING)", AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.FromArgb(235, 255, 214),
            ForeColor = Color.DarkRed, Font = new Font("Segoe UI", 15, FontStyle.Bold),
            Size = new Size(240, 150), Location = new Point(825, 150),
            BorderStyle = BorderStyle.FixedSingle
        };
        Controls.Add(dora);

        var taskbar = new Panel {
            Dock = DockStyle.Bottom, Height = 42, BackColor = Color.FromArgb(28, 28, 38)
        };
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

        clock.Text = "12:00 PM";
        clock.ForeColor = Color.White;
        clock.AutoSize = true;
        clock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        clock.Location = new Point(1000, 11);
        taskbar.Controls.Add(clock);

        // Intentionally frozen clock, because Dora considers time optional.
        clockTimer.Interval = 1000;
        clockTimer.Tick += (_, _) => { };
        clockTimer.Start();

        KeyDown += (_, e) => {
            if (e.Control && e.Shift && e.KeyCode == Keys.Escape)
                DoraSays("YOU DON'T TRUST ME? WHY ARE YOU OPENING TASK MANAGER?");
        };
        Shown += (_, _) => DoraSays("Hi! I'm Dora. Welcome to my operating system. Don't change anything.");
    }

    private void AddApp(string symbol, string name, Action action)
    {
        var button = new Button {
            Text = symbol + Environment.NewLine + name,
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(125, 88), Margin = new Padding(4),
            BackColor = Color.FromArgb(240, 245, 255),
            FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9)
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(30, 75, 120);
        button.Click += (_, _) => action();
        icons.Controls.Add(button);
    }

    private void DoraSays(string message)
    {
        status.Text = "Dora has something to say.";
        using var dialog = new DoraDialog(message);
        dialog.ShowDialog(this);
        Speak(message);
    }

    private void FakeCrash(string reason)
    {
        using var crash = new Form {
            Text = "DoraCrap32 — CRITICAL DORA ERROR",
            StartPosition = FormStartPosition.CenterParent,
            ClientSize = new Size(620, 300), BackColor = Color.DarkRed,
            ForeColor = Color.White, FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false
        };
        var text = new Label {
            Dock = DockStyle.Fill, Padding = new Padding(28),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Consolas", 14, FontStyle.Bold),
            Text = ":(\r\n\r\nYOUR DORACRAP32 SESSION HAS BEEN OFFENDED\r\n\r\n" + reason +
                   "\r\n\r\nError code: DORA_000000_NOT_MY_FAULT"
        };
        var ok = new Button { Text = "Restart Dora (not Windows)", Dock = DockStyle.Bottom, Height = 45 };
        ok.Click += (_, _) => crash.Close();
        crash.Controls.Add(text);
        crash.Controls.Add(ok);
        crash.ShowDialog(this);
        Speak("A fatal error occurred. And it's your fault.");
    }

    private void Speak(string message)
    {
        if (doraIsTalking) return;
        try
        {
            doraIsTalking = true;
            var type = Type.GetTypeFromProgID("SAPI.SpVoice");
            if (type is null) return;
            dynamic voice = Activator.CreateInstance(type)!;
            voice.Speak(message, 1);
            Marshal.FinalReleaseComObject(voice);
        }
        catch { /* Speech is optional; the app remains usable without it. */ }
        finally { doraIsTalking = false; }
    }

    private void OpenBrowser()
    {
        using var form = MakeWindow("Dora Browse", 650, 420);
        var address = new TextBox { Dock = DockStyle.Top, Text = "https://www.google.com" };
        var go = new Button { Text = "Go (I guess)", Dock = DockStyle.Top, Height = 38 };
        var note = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
            Text = "Dora Browse has no back button.\r\nIt barely has a front button." };
        go.Click += (_, _) => {
            try { Process.Start(new ProcessStartInfo(address.Text) { UseShellExecute = true }); }
            catch { DoraSays("That internet address is probably illegal."); }
        };
        form.Controls.Add(note); form.Controls.Add(go); form.Controls.Add(address);
        form.ShowDialog(this);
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
            if (entry.Text.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).Length > 1)
                FakeCrash("Dora Notes detected more than one word. Unacceptable.");
            else output.Text = "Saved: " + entry.Text.Trim();
        };
        form.Controls.Add(output); form.Controls.Add(save); form.Controls.Add(entry); form.ShowDialog(this);
    }

    private void OpenPreferences()
    {
        using var form = MakeWindow("Dora Preferences", 430, 250);
        var wallpaper = new Button { Text = "Change wallpaper", Dock = DockStyle.Top, Height = 48 };
        var sound = new Button { Text = "Turn Dora voice off", Dock = DockStyle.Top, Height = 48 };
        wallpaper.Click += (_, _) => DoraSays("No. This wallpaper is my brand.");
        sound.Click += (_, _) => DoraSays("I'M SORRY, DID YOU SAY SOMETHING?");
        form.Controls.Add(sound); form.Controls.Add(wallpaper); form.ShowDialog(this);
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
