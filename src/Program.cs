using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("ClipDesk Community")]
[assembly: AssemblyDescription("Local clipping calendar and desktop reminders")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
namespace ClipDesk {
    static class Program {
        [STAThread] static int Main(string[] args) {
            Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            string app=AppDomain.CurrentDomain.BaseDirectory;
            string data=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ClipDeskCommunity","Data");
            try {
                int index=Array.IndexOf(args,"--data-dir");
                if(index>=0){if(index+1==args.Length)throw new ArgumentException("--data-dir requires a folder");data=Path.GetFullPath(args[index+1]);}
                if(args.Contains("--portable"))data=Path.Combine(app,"user-data");
                Directory.CreateDirectory(data);
                if(args.Contains("--self-test"))return SelfTests.Run(data);
                if(args.Contains("--export-icon")){using(var i=Theme.CreateIcon())using(var f=File.Create(Path.Combine(app,"ClipDesk.ico")))i.Save(f);return 0;}
                if(args.Contains("--install-startup")){Startup.Set(true,Application.ExecutablePath,data);return 0;}
                if(args.Contains("--remove-startup")){Startup.Set(false,Application.ExecutablePath);return 0;}
                string hash;using(var sha=SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(data.ToUpperInvariant()))).Replace("-","").Substring(0,20);
                bool created;using(var mutex=new Mutex(true,"Local\\ClipDeskCommunity_"+hash,out created)) {
                    if(!created){File.WriteAllText(Path.Combine(data,"open.request"),"open");return 0;}
                    Application.Run(new MainForm(app,data,args.Contains("--background")));return 0;
                }
            }catch(Exception ex) {
                try{File.AppendAllText(Path.Combine(data,"errors.log"),DateTimeOffset.UtcNow.ToString("o")+" "+ex.Message+Environment.NewLine);}catch{}
                MessageBox.Show("ClipDesk nu a putut porni. Datele existente nu au fost înlocuite.\n\n"+ex.Message,"ClipDesk",MessageBoxButtons.OK,MessageBoxIcon.Error);return 1;
            }
        }
    }
}
