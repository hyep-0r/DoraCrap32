using System.Drawing;
using System.Windows.Forms;

namespace DoraCrap32;

public sealed class DesktopForm : Form
{
    private readonly FlowLayoutPanel icons=new();
    private readonly Label status=new();
    private readonly DoraAvatar dora=new();
    private bool speechEnabled=true,dragging;
    private Point dragScreenStart,doraStart;

    public DesktopForm()
    {
        Text="DoraCrap32 — Bk Personal Edition";StartPosition=FormStartPosition.CenterScreen;ClientSize=new Size(1100,680);
        MinimumSize=new Size(850,540);BackColor=Color.FromArgb(0,105,164);Font=new Font("Segoe UI",10);KeyPreview=true;
        Controls.Add(new Label{Text="DoraCrap32",AutoSize=true,ForeColor=Color.White,Font=new Font("Segoe UI",25,FontStyle.Bold),Location=new Point(28,22)});
        Controls.Add(new Label{Text="The operating system that barely operates.",AutoSize=true,ForeColor=Color.White,Location=new Point(32,68)});
        icons.Location=new Point(28,125);icons.Size=new Size(780,440);icons.BackColor=Color.FromArgb(0,105,164);icons.WrapContents=true;icons.FlowDirection=FlowDirection.TopDown;icons.Padding=new Padding(4);Controls.Add(icons);
        AddApp("🌐","Dora Browse",()=>new BrowserWindow().Show(this));
        AddApp("🎨","Dora Paint",()=>new DoraPaintWindow().Show(this));
        AddApp("🎮","Dora Games",()=>new GameHubWindow().Show(this));
        AddApp("🌦","Weather",OpenWeather);AddApp("📝","Notes",OpenNotes);
        AddApp("🗺","Maps",()=>FakeCrash("maps.exe is not a valid DoraCrap32 application."));
        AddApp("🛡","Virus Protection",()=>DoraSays("Your computer is 100% safe. I checked by looking at it."));
        AddApp("⚙","Preferences",OpenPreferences);AddApp("📁","File Explorer",()=>DoraSays("Files? What files? I don't see any files."));
        AddApp("❌","Uninstall Dora",()=>DoraSays("No. I live here now."));
        dora.Size=new Size(210,280);dora.Location=new Point(850,130);dora.Cursor=Cursors.SizeAll;
        dora.MouseDown+=DoraMouseDown;dora.MouseMove+=DoraMouseMove;dora.MouseUp+=(_,_)=>dragging=false;
        dora.Click+=(_,_)=>DoraSays("I'm Dora. Yes, a woman. No, you cannot uninstall me.");Controls.Add(dora);
        var taskbar=new Panel{Dock=DockStyle.Bottom,Height=42,BackColor=Color.FromArgb(28,28,38)};Controls.Add(taskbar);
        var start=new Button{Text="Dora",FlatStyle=FlatStyle.Flat,ForeColor=Color.White,BackColor=Color.FromArgb(55,55,70),Location=new Point(5,5),Size=new Size(80,32)};
        start.FlatAppearance.BorderSize=0;start.Click+=(_,_)=>DoraSays("You pressed the start button. Congratulations.");taskbar.Controls.Add(start);
        status.Text="DoraWifi: connected (fake)";status.ForeColor=Color.White;status.AutoSize=true;status.Location=new Point(100,11);taskbar.Controls.Add(status);
        taskbar.Controls.Add(new Label{Text="12:00 PM",ForeColor=Color.White,AutoSize=true,Anchor=AnchorStyles.Top|AnchorStyles.Right,Location=new Point(1000,11)});
        KeyDown+=(_,e)=>{if(e.Control&&e.Shift&&e.KeyCode==Keys.Escape)DoraSays("YOU DON'T TRUST ME? WHY ARE YOU OPENING TASK MANAGER?");};
        Shown+=(_,_)=>{status.Text="Dora: Welcome. Do not touch anything.";Speak("Hi! I am Dora. Welcome to my operating system. Do not change anything.");};
    }
    private void DoraMouseDown(object? s,MouseEventArgs e){if(e.Button!=MouseButtons.Left)return;dragging=true;dragScreenStart=Cursor.Position;doraStart=dora.Location;dora.BringToFront();}
    private void DoraMouseMove(object? s,MouseEventArgs e){if(!dragging)return;var p=doraStart;var c=Cursor.Position;p.Offset(c.X-dragScreenStart.X,c.Y-dragScreenStart.Y);p.X=Math.Clamp(p.X,0,ClientSize.Width-dora.Width);p.Y=Math.Clamp(p.Y,0,ClientSize.Height-dora.Height-42);dora.Location=p;}
    private void AddApp(string symbol,string name,Action action){var b=new Button{Text=symbol+Environment.NewLine+name,TextAlign=ContentAlignment.MiddleCenter,Size=new Size(125,88),Margin=new Padding(4),BackColor=Color.FromArgb(240,245,255),FlatStyle=FlatStyle.Flat,Font=new Font("Segoe UI",9)};b.Click+=(_,_)=>action();icons.Controls.Add(b);}
    private void DoraSays(string message){status.Text="Dora has something to say.";Speak(message);using var dlg=new DoraDialog(message);dlg.ShowDialog(this);}
    private void FakeCrash(string reason){using var crash=new Form{Text="DoraCrap32 — CRITICAL DORA ERROR",StartPosition=FormStartPosition.Manual,Bounds=Screen.FromControl(this).Bounds,FormBorderStyle=FormBorderStyle.None,WindowState=FormWindowState.Maximized,BackColor=Color.DarkRed,ForeColor=Color.White,KeyPreview=true};var msg=new Label{Dock=DockStyle.Fill,Padding=new Padding(70),TextAlign=ContentAlignment.MiddleLeft,Font=new Font("Consolas",20,FontStyle.Bold),Text=": (\r\n\r\nYOUR DORACRAP32 SESSION HAS BEEN OFFENDED\r\n\r\n"+reason+"\r\n\r\nError code: DORA_000000_NOT_MY_FAULT"};var restart=new Button{Text="Restart Dora (not Windows)",Dock=DockStyle.Bottom,Height=64};restart.Click+=(_,_)=>crash.Close();crash.Controls.Add(msg);crash.Controls.Add(restart);crash.KeyDown+=(_,e)=>{if(e.KeyCode==Keys.Escape)crash.Close();};Speak("A fatal error occurred. And it's your fault.");crash.ShowDialog(this);}
    private void Speak(string message){if(!speechEnabled)return;_ = Task.Run(()=>{try{var t=Type.GetTypeFromProgID("SAPI.SpVoice");if(t is null)return;dynamic v=Activator.CreateInstance(t)!;v.Volume=100;v.Rate=0;v.Speak(message,0);System.Runtime.InteropServices.Marshal.FinalReleaseComObject(v);}catch{}});}
    private void OpenWeather(){using var f=MakeWindow("Dora Weather",430,260);var l=new Label{Dock=DockStyle.Top,Height=90,TextAlign=ContentAlignment.MiddleCenter,Text="Weather: Sunny\r\nTemperature: 72°F\r\nBecause Fahrenheit is better."};var c=new Button{Text="Show Celsius",Dock=DockStyle.Top,Height=45};c.Click+=(_,_)=>{f.Close();FakeCrash("Celsius is not supported in this household.");};f.Controls.Add(c);f.Controls.Add(l);f.ShowDialog(this);}
    private void OpenNotes(){using var f=MakeWindow("Dora Notes",500,330);var input=new TextBox{Dock=DockStyle.Top};var save=new Button{Text="Save one word",Dock=DockStyle.Top,Height=40};var output=new Label{Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleCenter,Text="You may write exactly one word."};save.Click+=(_,_)=>{if(input.Text.Trim().Split(' ',StringSplitOptions.RemoveEmptyEntries).Length>1){f.Hide();FakeCrash("Dora Notes detected more than one word.");f.Show();}else output.Text="Saved: "+input.Text.Trim();};f.Controls.Add(output);f.Controls.Add(save);f.Controls.Add(input);f.ShowDialog(this);}
    private void OpenPreferences(){using var f=MakeWindow("Dora Preferences",430,250);var speech=new CheckBox{Text="Dora is allowed to speak (Windows SAPI)",Checked=speechEnabled,Dock=DockStyle.Top,Height=48,Padding=new Padding(12)};speech.CheckedChanged+=(_,_)=>speechEnabled=speech.Checked;var test=new Button{Text="Test voice",Dock=DockStyle.Top,Height=48};test.Click+=(_,_)=>Speak("Testing. I sound amazing.");var wallpaper=new Button{Text="Change wallpaper",Dock=DockStyle.Top,Height=48};wallpaper.Click+=(_,_)=>DoraSays("No. This wallpaper is my brand.");f.Controls.Add(wallpaper);f.Controls.Add(test);f.Controls.Add(speech);f.ShowDialog(this);}
    private static Form MakeWindow(string title,int w,int h)=>new(){Text=title,StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(w,h),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false};
}
internal sealed class DoraAvatar:Control
{
    public DoraAvatar(){DoubleBuffered=true;BackColor=Color.FromArgb(0,105,164);}
    protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var hair=new SolidBrush(Color.FromArgb(65,35,25));using var skin=new SolidBrush(Color.FromArgb(232,174,133));using var shirt=new SolidBrush(Color.FromArgb(235,75,105));using var shorts=new SolidBrush(Color.FromArgb(255,210,60));using var white=new SolidBrush(Color.White);using var dark=new SolidBrush(Color.FromArgb(45,30,25));
        g.FillEllipse(hair,48,8,118,125);g.FillEllipse(skin,63,28,88,100);g.FillEllipse(hair,45,35,38,95);g.FillEllipse(hair,132,35,38,95);
        g.FillEllipse(white,82,65,18,22);g.FillEllipse(white,115,65,18,22);g.FillEllipse(dark,89,72,7,10);g.FillEllipse(dark,121,72,7,10);g.DrawArc(Pens.DarkRed,92,94,32,18,10,160);
        g.FillEllipse(shirt,53,135,110,100);g.FillRectangle(shirt,68,165,80,65);g.FillRectangle(shorts,62,222,42,28);g.FillRectangle(shorts,112,222,42,28);
        g.DrawString("DORA",new Font("Segoe UI",13,FontStyle.Bold),Brushes.White,76,177);g.DrawString("I OWN THIS PC",new Font("Segoe UI",10,FontStyle.Bold),Brushes.DarkRed,45,258);
    }
}
internal sealed class DoraDialog:Form
{
    public DoraDialog(string message){Text="Dora says";StartPosition=FormStartPosition.CenterParent;ClientSize=new Size(440,190);FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;var l=new Label{Dock=DockStyle.Fill,Padding=new Padding(22),TextAlign=ContentAlignment.MiddleCenter,Font=new Font("Segoe UI",12,FontStyle.Bold),Text=message};var b=new Button{Text="OK",Dock=DockStyle.Bottom,Height=38};b.Click+=(_,_)=>Close();Controls.Add(l);Controls.Add(b);}
}