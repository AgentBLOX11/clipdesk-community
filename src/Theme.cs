using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace ClipDesk {
    public static class Theme {
        public static readonly Color Background=Color.FromArgb(14,19,29), Sidebar=Color.FromArgb(18,25,38), Surface=Color.FromArgb(23,32,47), Line=Color.FromArgb(41,54,73), Text=Color.FromArgb(236,242,249), Muted=Color.FromArgb(153,170,191), Mint=Color.FromArgb(123,232,198), Blue=Color.FromArgb(133,174,255), Amber=Color.FromArgb(245,192,112);
        public static GraphicsPath Rounded(Rectangle r,int radius) {
            var p=new GraphicsPath();int d=radius*2;p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;
        }
        public static Label Label(string text,int size,Color color,bool bold) { return new Label {Text=text,ForeColor=color,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),AutoSize=false,BackColor=Color.Transparent}; }
        public static void Open(string url) {
            Uri u;if(!Uri.TryCreate(url,UriKind.Absolute,out u)||u.Scheme!="https")throw new InvalidOperationException("Folosește un link HTTPS valid.");
            Process.Start(new ProcessStartInfo(url){UseShellExecute=true});
        }
        public static Icon CreateIcon() {
            using(var bmp=new Bitmap(64,64))using(var g=Graphics.FromImage(bmp)) {
                g.Clear(Color.Transparent);g.SmoothingMode=SmoothingMode.AntiAlias;
                using(var p=Rounded(new Rectangle(2,2,60,60),16))using(var brush=new SolidBrush(Mint))g.FillPath(brush,p);
                using(var pen=new Pen(Background,7))g.DrawArc(pen,17,16,31,32,47,267);
                IntPtr handle=bmp.GetHicon();try{return (Icon)Icon.FromHandle(handle).Clone();}finally{DestroyIcon(handle);}
            }
        }
        [DllImport("user32.dll")]static extern bool DestroyIcon(IntPtr icon);
    }
    public class Surface : Panel {
        public Color Fill=Theme.Surface;
        public Surface(){DoubleBuffered=true;BackColor=Theme.Background;Padding=new Padding(20);}
        protected override void OnPaint(PaintEventArgs e){e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;using(var p=Theme.Rounded(new Rectangle(0,0,Width-1,Height-1),14))using(var b=new SolidBrush(Fill))using(var pen=new Pen(Theme.Line)){e.Graphics.FillPath(b,p);e.Graphics.DrawPath(pen,p);} }
    }
    public class DeskButton : Button {
        public bool Primary,Selected;
        bool hover;
        public DeskButton(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;Cursor=Cursors.Hand;Height=38;Font=new Font("Segoe UI",10);Padding=new Padding(12,0,12,0);BackColor=Theme.Surface;ForeColor=Theme.Text;MouseEnter+=delegate{hover=true;Invalidate();};MouseLeave+=delegate{hover=false;Invalidate();};}
        protected override void OnPaint(PaintEventArgs e){e.Graphics.Clear(Parent==null?Theme.Background:Parent.BackColor);e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;Color fill=Primary?Theme.Mint:Selected?Color.FromArgb(38,67,67):hover?Color.FromArgb(45,59,78):BackColor;using(var p=Theme.Rounded(new Rectangle(0,0,Width-1,Height-1),8))using(var b=new SolidBrush(fill))e.Graphics.FillPath(b,p);TextRenderer.DrawText(e.Graphics,Text,Font,ClientRectangle,!Enabled?Theme.Muted:Primary?Theme.Background:Selected?Theme.Mint:ForeColor,TextFormatFlags.VerticalCenter|TextFormatFlags.HorizontalCenter|TextFormatFlags.EndEllipsis);if(Focused)ControlPaint.DrawFocusRectangle(e.Graphics,new Rectangle(4,4,Width-8,Height-8),Theme.Mint,fill);}
    }
}
