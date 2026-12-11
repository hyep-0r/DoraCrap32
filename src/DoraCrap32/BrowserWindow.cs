using System.Drawing;
using System.Windows.Forms;

namespace DoraCrap32;

// A completely fictional, offline browser. It never joins a network.
public sealed class BrowserWindow : Form
{
    private readonly TextBox address = new() { Dock = DockStyle.Fill, Text = "dorawifi://home" };
    private readonly Panel page = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };
    private readonly Label status = new() { Dock = DockStyle.Bottom, Height = 24, Text = "Connected to DoraWifi (fictional). Internet not included." };
    private readonly List<string> history = new();
    private int historyIndex = -1;

    public BrowserWindow()
    {
        Text = "Dora Browse — DoraWifi edition"; StartPosition = FormStartPosition.CenterParent; Size = new Size(1000,700);
        var bar = new TableLayoutPanel { Dock=DockStyle.Top, Height=42, ColumnCount=4, Padding=new Padding(4) };
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,42)); bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,42));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,70));
        var back=new Button{Text="←",Dock=DockStyle.Fill}; var home=new Button{Text="⌂",Dock=DockStyle.Fill}; var go=new Button{Text="Go",Dock=DockStyle.Fill};
        bar.Controls.Add(back,0,0);bar.Controls.Add(home,1,0);bar.Controls.Add(address,2,0);bar.Controls.Add(go,3,0);
        Controls.Add(page);Controls.Add(status);Controls.Add(bar);
        back.Click+=(_,_)=>{if(historyIndex>0){historyIndex--;ShowPage(history[historyIndex]);}};
        home.Click+=(_,_)=>Navigate("dorawifi://home");go.Click+=(_,_)=>Navigate(address.Text);
        address.KeyDown+=(_,e)=>{if(e.KeyCode==Keys.Enter){Navigate(address.Text);e.SuppressKeyPress=true;}};
        Navigate("dorawifi://home");
    }
    private void Navigate(string input)
    {
        var query=input.Trim();if(query.Length==0)return;
        if(!query.StartsWith("dorawifi://",StringComparison.OrdinalIgnoreCase))query="dorawifi://search/"+Uri.EscapeDataString(query);
        if(historyIndex+1<history.Count)history.RemoveRange(historyIndex+1,history.Count-historyIndex-1);
        history.Add(query);historyIndex=history.Count-1;ShowPage(query);
    }
    private void ShowPage(string uri)
    {
        address.Text=uri;page.Controls.Clear();
        page.Controls.Add(new Label{Text="DORAWIFI  •  THE INTERNET, BUT CHEAPER",AutoSize=true,Font=new Font("Segoe UI",18,FontStyle.Bold),ForeColor=Color.DarkRed,Location=new Point(28,24)});
        if(uri=="dorawifi://home")
        {
            AddText("Welcome to Dora Browse",28,85,24,true);
            AddText("DoraWifi is connected. It costs 0 pesos because it does absolutely nothing.",28,130,12);
            AddLink("Search the web (fake)",28,180,()=>Navigate("Dora"));
            AddLink("Dora's official totally real website",28,220,()=>Navigate("dorawifi://dora"));
            AddLink("Weather",28,260,()=>Navigate("dorawifi://weather"));
            AddLink("DoraWiki",28,300,()=>Navigate("dorawifi://wiki"));
        }
        else if(uri.StartsWith("dorawifi://search/",StringComparison.OrdinalIgnoreCase))
        {
            var term=Uri.UnescapeDataString(uri["dorawifi://search/".Length..]);AddText("Search results for: "+term,28,90,21,true);
            AddResult("DoraWiki","An encyclopedia edited exclusively by Dora. All pages say Dora is right.",150);
            AddResult("DoraTube","Videos are unavailable because Dora forgot to pay the bandwidth bill.",245);
            AddResult("Ask Dora","The answer is probably no.",340);
            AddText("0 real results • 3 extremely questionable results",28,450,11);
        }
        else if(uri=="dorawifi://dora"){AddText("Dora's Official Website",28,90,25,true);AddText("About me: I'm Dora. I own this browser, this computer, and apparently your patience.",28,145,14);AddText("Latest announcement: Stop trying to change the wallpaper.",28,205,14);}
        else if(uri=="dorawifi://weather"){AddText("Dora Weather",28,90,25,true);AddText("Sunny • 72°F • Celsius is still banned.",28,145,16);}
        else if(uri=="dorawifi://wiki"){AddText("DoraWiki",28,90,25,true);AddText("Dora is always correct. This article is locked. Editing privileges: Dora only.",28,145,14);}
        else {AddText("404 — DORA COULD NOT FIND THAT PAGE",28,100,23,true);AddText("Maybe the website moved. Maybe Dora deleted it. She won't tell you.",28,155,13);}
        status.Text="DoraWifi • Offline simulation • No real Wi-Fi or internet connection";
    }
    private void AddText(string t,int x,int y,int size,bool bold=false)=>page.Controls.Add(new Label{Text=t,AutoSize=true,Location=new Point(x,y),Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular)});
    private void AddLink(string t,int x,int y,Action a){var l=new LinkLabel{Text=t,AutoSize=true,Location=new Point(x,y),Font=new Font("Segoe UI",13)};l.Click+=(_,_)=>a();page.Controls.Add(l);}
    private void AddResult(string title,string desc,int y){AddLink(title,28,y,()=>Navigate("dorawifi://404"));AddText(desc,28,y+30,12);}
}