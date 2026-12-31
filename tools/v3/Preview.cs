using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ac.Remix;

namespace Ac.Preview
{
    // Present only in the standalone preview. The signed updater and the
    // installed game never need an additional launcher or network service.
    internal sealed class Lobby : Form
    {
        readonly string folder;
        readonly string player;
        readonly Label message;
        readonly TextBox address;
        readonly ComboBox local;
        readonly Button host,join,solo;
        readonly Timer check=new Timer {Interval=1000};
        readonly Color sun=Color.FromArgb(255,204,57), aqua=Color.FromArgb(86,233,205);
        Process service;
        bool starting;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using(var lobby=new Lobby(AppDomain.CurrentDomain.BaseDirectory)) Application.Run(lobby);
        }

        internal static bool PrivateV4(string text,out IPAddress ip)
        {
            ip=null;
            if(string.IsNullOrWhiteSpace(text) || !IPAddress.TryParse(text.Trim(),out var parsed) ||
                parsed.AddressFamily!=AddressFamily.InterNetwork || text.Trim()!=parsed.ToString()) return false;
            var bytes=parsed.GetAddressBytes();
            if(bytes[0]!=10 && bytes[0]!=127 && !(bytes[0]==192 && bytes[1]==168) &&
                !(bytes[0]==172 && bytes[1]>=16 && bytes[1]<=31) &&
                !(bytes[0]==169 && bytes[1]==254)) return false;
            ip=parsed;return true;
        }
        static IEnumerable<string> Addresses()
        {
            try {
                return NetworkInterface.GetAllNetworkInterfaces().Where(n=>n.OperationalStatus==OperationalStatus.Up)
                    .SelectMany(n=>n.GetIPProperties().UnicastAddresses).Select(u=>u.Address)
                    .Where(ip=>!IPAddress.IsLoopback(ip) && PrivateV4(ip.ToString(),out _))
                    .Select(ip=>ip.ToString()).Distinct().ToArray();
            } catch(NetworkInformationException) {return Array.Empty<string>();}
        }
        internal Lobby(string root)
        {
            folder=Path.Combine(root,"player");
            player=Path.Combine(folder,Edition.Title+".exe");
            Text=Edition.Title+"   ·   "+Edition.Version+"  独立预览";
            if(File.Exists(player)) Icon=Icon.ExtractAssociatedIcon(player);
            BackColor=Color.FromArgb(21,26,46); ForeColor=Color.White;
            Font=new Font("Microsoft YaHei UI",10);
            StartPosition=FormStartPosition.CenterScreen;
            FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
            AutoScaleMode=AutoScaleMode.Dpi;AutoScaleDimensions=new SizeF(96,96);
            ClientSize=new Size(620,404);
            var ink=Color.FromArgb(187,199,218);
            Label Caption(string text,int x,int y,int width,int height,Color color,int size=10,bool bold=false)
            {
                var line=new Label {Text=text,Bounds=new Rectangle(x,y,width,height),ForeColor=color,
                    BackColor=Color.Transparent,TextAlign=ContentAlignment.MiddleLeft,
                    Font=new Font(Font.FontFamily,size,bold?FontStyle.Bold:FontStyle.Regular)};
                Controls.Add(line);
                return line;
            }
            Button Action(string text,int x,int y,int width,Color fill,EventHandler click)
            {
                var btn=new Button {Text=text,Bounds=new Rectangle(x,y,width,46),
                    FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,BackColor=fill,
                    ForeColor=BackColor,Font=new Font(Font,FontStyle.Bold)};
                btn.FlatAppearance.BorderSize=0;
                btn.Click+=click;Controls.Add(btn);return btn;
            }
            Caption("长街远战",30,17,230,48,sun,24,true);
            Caption("团队击杀赛   /   1v1 – 4v4",213,27,224,36,Color.White,11,true);
            solo=Action("单人试玩",449,20,140,ink,(s,e)=>Play("127.0.0.1"));
            Caption("在可信局域网中使用，直连不加密。请勿把 UDP 8788 暴露到公网。",32,72,576,30,ink);
            Caption("我来开服",33,119,112,26,sun,11,true);
            Caption("把本机地址和游戏里的四位房码告诉好友。",150,119,430,26,ink);
            local=new ComboBox {Bounds=new Rectangle(34,159,335,28),
                Font=new Font(Font.FontFamily,12),DropDownStyle=ComboBoxStyle.DropDownList};
            local.Items.AddRange(Addresses().ToArray());
            local.Items.Add("127.0.0.1");local.SelectedIndex=0;
            Controls.Add(local);
            host=Action("开启服务并进入",390,150,198,sun,Host);
            Caption("加入好友",33,217,112,26,aqua,11,true);
            Caption("填入开服电脑的 IPv4 地址，进入游戏后再填房码。",150,217,444,26,ink);
            address=new TextBox {Bounds=new Rectangle(34,256,335,32),MaxLength=15,
                Font=new Font(Font.FontFamily,12),Text="127.0.0.1"};
            Controls.Add(address);
            join=Action("连接好友",390,246,198,aqua,(s,e)=>Play(address.Text));
            Controls.Add(new Panel {BackColor=Color.FromArgb(59,68,95),Bounds=new Rectangle(33,312,554,1)});
            message=Caption("选「多人对战」创建或加入房间。也可以选「联机组队」一起打羊。",32,321,554,66,ink);
            check.Tick+=(s,e)=>{
                if(service==null || !service.HasExited) return;
                StopServer();
                message.Text="本机服务已结束，可以重新开服。";
                host.Text="开启服务并进入";
            };
            FormClosing+=(s,e)=>{
                if(starting) {e.Cancel=true;return;}
                if(e.CloseReason==CloseReason.UserClosing && service!=null && !service.HasExited)
                    e.Cancel=MessageBox.Show(this,"关闭启动器会断开这台电脑上的所有房间。确定要结束服务吗？",
                        "仍在开服",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes;
            };
            FormClosed+=(s,e)=>StopServer();
        }
        internal static ProcessStartInfo Game(string file,string ip)
        {
            if(!PrivateV4(ip,out var parsed)) throw new ArgumentException("请填写本机或局域网内的 IPv4 地址。");
            if(!File.Exists(file)) throw new FileNotFoundException("找不到游戏，请保留启动器旁边的 player 文件夹。");
            return new ProcessStartInfo(file,"-acserver "+parsed+":8788") {
                WorkingDirectory=Path.GetDirectoryName(file),UseShellExecute=false
            };
        }
        void Play(string ip)
        {
            try {
                using(var child=Process.Start(Game(player,ip))) { }
                WindowState=FormWindowState.Minimized;
            } catch(Exception ex) {message.Text=ex.Message;}
        }
        internal async Task StartServer(bool loopback)
        {
            var launch=new ProcessStartInfo(Path.Combine(folder,"ac_server.exe"),
                "--v3 --udp-port=8788"+(loopback?" --loopback":"")) {
                CreateNoWindow=true,UseShellExecute=false,WorkingDirectory=folder,RedirectStandardOutput=true
            };
            service=Process.Start(launch);
            var hello=service.StandardOutput.ReadLineAsync();
            if(await Task.WhenAny(hello,Task.Delay(6000))!=hello || service.HasExited ||
                await hello!="AC4 8788 "+Package.Content)
                throw new IOException("开服失败，请检查 UDP 8788 是否被占用，并确认客户端和服务端来自同一包。");
        }
        async void Host(object sender,EventArgs e)
        {
            if(starting) return;
            if(service!=null && !service.HasExited) {Play("127.0.0.1");return;}
            StopServer();
            starting=true;
            solo.Enabled=join.Enabled=host.Enabled=false;
            try {
                await StartServer(local.Text=="127.0.0.1");
                message.Text=local.Text=="127.0.0.1"?"仅此电脑可加入，结束后请关闭启动器。":
                    "服务已开启。开服电脑可退出游戏，请保持本窗口运行，待所有人结束后再关闭。";
                host.Text="再次进入本机服务";
                local.Enabled=false;
                check.Start();
                Play("127.0.0.1");
            } catch(Exception ex) {StopServer();message.Text=ex.Message;}
            finally {starting=false;solo.Enabled=join.Enabled=host.Enabled=true;}
        }
        internal void StopServer()
        {
            check.Stop();
            local.Enabled=true;
            if(service==null) return;
            try {if(!service.HasExited) {service.Kill();service.WaitForExit(1500);}}
            catch(InvalidOperationException) { }
            finally {service.Dispose();service=null;}
        }
        protected override void Dispose(bool disposing)
        {
            if(disposing) {StopServer();check.Dispose();}
            base.Dispose(disposing);
        }
    }
}
