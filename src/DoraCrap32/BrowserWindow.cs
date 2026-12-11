using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace DoraCrap32;

public sealed class BrowserWindow : Form
{
    private readonly WebView2 browser = new() { Dock = DockStyle.Fill };
    private readonly TextBox address = new() { Dock = DockStyle.Fill };
    private readonly Label status = new() { AutoSize = true, Text = "Dora Browse is loading..." };

    public BrowserWindow()
    {
        Text = "Dora Browse — The Internet, unfortunately";
        StartPosition = FormStartPosition.CenterParent;
        Width = 1100;
        Height = 760;
        MinimumSize = new Size(650, 420);

        var toolbar = new TableLayoutPanel { Dock = DockStyle.Top, Height = 42,
            ColumnCount = 5, RowCount = 1, Padding = new Padding(4) };
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 74));

        var back = MakeButton("←");
        var forward = MakeButton("→");
        var reload = MakeButton("⟳");
        var go = MakeButton("Go");
        toolbar.Controls.Add(back, 0, 0);
        toolbar.Controls.Add(forward, 1, 0);
        toolbar.Controls.Add(reload, 2, 0);
        toolbar.Controls.Add(address, 3, 0);
        toolbar.Controls.Add(go, 4, 0);

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 24 };
        bottom.Controls.Add(status);
        Controls.Add(browser);
        Controls.Add(bottom);
        Controls.Add(toolbar);

        back.Click += (_, _) => { if (browser.CoreWebView2?.CanGoBack == true) browser.CoreWebView2.GoBack(); };
        forward.Click += (_, _) => { if (browser.CoreWebView2?.CanGoForward == true) browser.CoreWebView2.GoForward(); };
        reload.Click += (_, _) => browser.Reload();
        go.Click += (_, _) => NavigateFromAddress();
        address.KeyDown += (_, e) => {
            if (e.KeyCode == Keys.Enter) { NavigateFromAddress(); e.SuppressKeyPress = true; }
        };
        Shown += async (_, _) => await InitializeBrowser();
    }

    private static Button MakeButton(string text) => new() { Text = text, Dock = DockStyle.Fill, Margin = new Padding(2) };

    private async Task InitializeBrowser()
    {
        try
        {
            await browser.EnsureCoreWebView2Async();
            browser.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
            browser.CoreWebView2.Settings.IsStatusBarEnabled = true;
            browser.CoreWebView2.NavigationStarting += (_, e) => {
                address.Text = e.Uri;
                status.Text = "Dora is reluctantly loading a website...";
            };
            browser.CoreWebView2.NavigationCompleted += (_, e) => {
                address.Text = browser.Source?.ToString() ?? "";
                status.Text = e.IsSuccess ? "Loaded. Dora takes partial credit." : "Navigation failed. Blame the internet.";
            };
            browser.Source = new Uri("https://www.google.com");
        }
        catch (Exception ex)
        {
            status.Text = "WebView2 could not start.";
            MessageBox.Show(this, "Dora Browse needs the Microsoft Edge WebView2 Runtime.\r\n\r\n" + ex.Message,
                "Dora Browse — missing browser engine", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            try { Process.Start(new ProcessStartInfo("https://www.google.com") { UseShellExecute = true }); }
            catch { }
        }
    }

    private void NavigateFromAddress()
    {
        var input = address.Text.Trim();
        if (string.IsNullOrWhiteSpace(input)) return;

        string destination;
        if (Uri.TryCreate(input, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            destination = uri.ToString();
        else if (!input.Contains(' ') && input.Contains('.') &&
                 Uri.TryCreate("https://" + input, UriKind.Absolute, out var hostUri))
            destination = hostUri.ToString();
        else
            destination = "https://www.google.com/search?q=" + Uri.EscapeDataString(input);

        browser.CoreWebView2?.Navigate(destination);
    }
}
