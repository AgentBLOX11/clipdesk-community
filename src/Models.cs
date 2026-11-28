using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace ClipDesk {
    public class Channel {
        public string id = Guid.NewGuid().ToString("N");
        public string name = "";
        public string platform = "YouTube";
        public string campaign = "";
        public string campaignUrl = "";
        public int submissionWindowMinutes = 30;
        public bool notifications = true;
        public override string ToString() { return name; }
    }
    public class Clip {
        public string id = Guid.NewGuid().ToString("N");
        public string channelId = "";
        public string title = "";
        public string publishAt = "";
        public string videoUrl = "";
        public string studioUrl = "";
        public string status = "planned";
        public bool notifications = true;
        [ScriptIgnore] public DateTimeOffset When { get { return DateTimeOffset.Parse(publishAt,CultureInfo.InvariantCulture); } }
        [ScriptIgnore] public string Key { get { return id+"@"+When.ToUniversalTime().ToString("o"); } }
    }
    public class PersonalReminder {
        public string id = Guid.NewGuid().ToString("N");
        public string title = "";
        public string channelId = "";
        public string due = "";
        public string url = "";
        public bool completed;
        [ScriptIgnore] public DateTimeOffset When { get { return DateTimeOffset.Parse(due,CultureInfo.InvariantCulture); } }
    }
    public class Preferences {
        public bool enabled = true;
        public bool extraSound;
        public bool startMinimized = true;
        public bool atPublication = true;
        public bool after10 = true;
        public bool after25 = true;
        public bool expired = true;
        public int beforeMinutes = 5;
        public string timeZoneId = TimeZoneInfo.Local.Id;
    }
    public class Calendar {
        public int schemaVersion = 1;
        public List<Channel> channels = new List<Channel>();
        public List<Clip> clips = new List<Clip>();
        public List<PersonalReminder> reminders = new List<PersonalReminder>();
        public Preferences preferences = new Preferences();
    }
    public class AlertState {
        public List<string> notified = new List<string>();
    }
    public class DesktopAlert {
        public string key, title, body;
        public bool warning;
    }
    public static class Store {
        public static JavaScriptSerializer Json() { return new JavaScriptSerializer { MaxJsonLength=8*1024*1024,RecursionLimit=64 }; }
        public static void Write<T>(string path,T value) {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            string temp=path+".tmp";
            File.WriteAllText(temp,Json().Serialize(value));
            if(File.Exists(path)) File.Replace(temp,path,path+".backup"); else File.Move(temp,path);
        }
        public static T Read<T>(string path,Func<T> empty) {
            if(!File.Exists(path)) return empty();
            T value=Json().Deserialize<T>(File.ReadAllText(path));
            if(value==null)throw new InvalidDataException("Fișierul nu conține date valide: "+Path.GetFileName(path));
            return value;
        }
        public static Calendar LoadCalendar(string path) {
            var value=Read(path,()=>new Calendar());Validate(value);return value;
        }
        public static void Validate(Calendar value) {
            if(value.schemaVersion!=1)throw new InvalidDataException("Versiune de calendar neacceptată.");
            if(value.channels==null||value.clips==null||value.reminders==null||value.preferences==null)throw new InvalidDataException("Lipsesc secțiuni din calendar.");
            if(value.channels.Count>200||value.clips.Count>10000||value.reminders.Count>10000)throw new InvalidDataException("Calendarul depășește limitele aplicației.");
            TimeZoneInfo.FindSystemTimeZoneById(value.preferences.timeZoneId);
            if(value.preferences.beforeMinutes<0||value.preferences.beforeMinutes>60)throw new InvalidDataException("Avansul notificărilor trebuie să fie între 0 și 60 minute.");
            var ids=new HashSet<string>(StringComparer.Ordinal);
            foreach(var c in value.channels) {
                Id(c.id,ids);Text(c.name,80,"Nume canal");Text(c.platform,40,"Platformă");
                Url(c.campaignUrl);if(c.submissionWindowMinutes<0||c.submissionWindowMinutes>1440)throw new InvalidDataException("Termenul trebuie să fie între 0 și 1440 minute.");
            }
            var names=new HashSet<string>(StringComparer.CurrentCultureIgnoreCase);
            foreach(var c in value.channels)if(!names.Add(c.name.Trim()))throw new InvalidDataException("Numele canalelor trebuie să fie diferite.");
            ids.Clear();
            foreach(var c in value.clips) {
                Id(c.id,ids);Text(c.title,180,"Titlu clip");
                if(!value.channels.Any(x=>x.id==c.channelId))throw new InvalidDataException("Canal necunoscut pentru un clip.");
                Date(c.publishAt);Url(c.videoUrl);Url(c.studioUrl);
                if(!new[]{"draft","planned","published","submitted"}.Contains(c.status))throw new InvalidDataException("Stare de clip necunoscută.");
            }
            ids.Clear();
            foreach(var r in value.reminders) {
                Id(r.id,ids);Text(r.title,180,"Titlu memento");Date(r.due);Url(r.url);
                if(!String.IsNullOrEmpty(r.channelId)&&!value.channels.Any(x=>x.id==r.channelId))throw new InvalidDataException("Canal necunoscut pentru memento.");
            }
        }
        static void Id(string id,HashSet<string> ids) { if(String.IsNullOrWhiteSpace(id)||id.Length>100||!ids.Add(id))throw new InvalidDataException("Identificator lipsă sau duplicat."); }
        public static void Text(string text,int limit,string field) { if(String.IsNullOrWhiteSpace(text)||text.Length>limit)throw new InvalidDataException(field+": completează între 1 și "+limit+" caractere."); }
        public static void Date(string value) {
            DateTimeOffset result;
            if(String.IsNullOrWhiteSpace(value)||!System.Text.RegularExpressions.Regex.IsMatch(value,@"(Z|[+-]\d{2}:\d{2})$")||!DateTimeOffset.TryParse(value,CultureInfo.InvariantCulture,DateTimeStyles.None,out result))
                throw new InvalidDataException("Data trebuie să fie ISO 8601 cu fus orar explicit.");
        }
        public static void Url(string value) {
            if(String.IsNullOrEmpty(value))return;Uri u;
            if(value.Length>2048||!Uri.TryCreate(value,UriKind.Absolute,out u)||u.Scheme!="https"||String.IsNullOrEmpty(u.Host)||!String.IsNullOrEmpty(u.UserInfo))throw new InvalidDataException("Linkurile trebuie să fie HTTPS valide, fără credențiale în adresă.");
        }
        public static void Import(Calendar target,Calendar incoming) {
            Validate(incoming);
            // Imports merge by stable IDs. All changes are validated before modifying the live document.
            var copy=Json().Deserialize<Calendar>(Json().Serialize(target));
            foreach(var c in incoming.channels){copy.channels.RemoveAll(x=>x.id==c.id);copy.channels.Add(c);}
            foreach(var c in incoming.clips){copy.clips.RemoveAll(x=>x.id==c.id);copy.clips.Add(c);}
            foreach(var r in incoming.reminders){copy.reminders.RemoveAll(x=>x.id==r.id);copy.reminders.Add(r);}
            Validate(copy);target.channels=copy.channels;target.clips=copy.clips;target.reminders=copy.reminders;
        }
    }
    public static class Rules {
        public static TimeZoneInfo Zone(Calendar c) { return TimeZoneInfo.FindSystemTimeZoneById(c.preferences.timeZoneId); }
        public static DateTime Local(DateTimeOffset date,Calendar c) { return TimeZoneInfo.ConvertTime(date,Zone(c)).DateTime; }
        public static DateTimeOffset FromLocal(DateTime date,Calendar c) {
            date=DateTime.SpecifyKind(date,DateTimeKind.Unspecified);var zone=Zone(c);
            if(zone.IsInvalidTime(date))throw new InvalidDataException("Această oră nu există la schimbarea orei de vară.");
            if(zone.IsAmbiguousTime(date))throw new InvalidDataException("Această oră apare de două ori la schimbarea orei. Alege o oră neambiguă sau importă data cu offset explicit.");
            return new DateTimeOffset(date,zone.GetUtcOffset(date));
        }
        public static List<DesktopAlert> Due(Calendar calendar,AlertState state,DateTimeOffset now) {
            var result=new List<DesktopAlert>();var p=calendar.preferences;if(!p.enabled)return result;
            foreach(var clip in calendar.clips) {
                var ch=calendar.channels.First(x=>x.id==clip.channelId);
                if(!ch.notifications||!clip.notifications||clip.status=="draft"||clip.status=="submitted")continue;
                double age=(now-clip.When).TotalMinutes;
                if(age>=1440)continue;
                string stage;
                if(age<0) { if(p.beforeMinutes<=0||-age>p.beforeMinutes)continue;stage="before:"+p.beforeMinutes; }
                else if(ch.submissionWindowMinutes>0&&age>ch.submissionWindowMinutes){if(!p.expired)continue;stage="expired";}
                else if(age>=25&&p.after25)stage="25";
                else if(age>=10&&p.after10)stage="10";
                else { if(!p.atPublication)continue;stage="0"; }
                string key="clip:"+clip.Key+":"+stage;if(state.notified.Contains(key))continue;
                bool before=stage.StartsWith("before:"),late=stage=="expired";
                string title=before?"În curând · "+ch.name:late?"Termen planificat depășit":"Verifică publicarea · "+ch.name;
                string body=clip.title+"\n"+(before?"Ora din calendar: "+Local(clip.When,calendar).ToString("HH:mm")+".":late?"Verifică publicarea și depunerea în campanie.":ch.submissionWindowMinutes>0?"Verifică postarea. Termen planificat: "+Local(clip.When.AddMinutes(ch.submissionWindowMinutes),calendar).ToString("HH:mm")+".":"Este ora aleasă în calendar. Verifică sau publică videoclipul.");
                result.Add(new DesktopAlert{key=key,title=title,body=body,warning=late});
            }
            foreach(var r in calendar.reminders) {
                var ch=calendar.channels.FirstOrDefault(x=>x.id==r.channelId);
                if(r.completed||(ch!=null&&!ch.notifications)||now<r.When||now>=r.When.AddDays(1))continue;
                string key="personal:"+r.id+":"+r.When.ToUniversalTime().ToString("o");
                if(!state.notified.Contains(key))result.Add(new DesktopAlert{key=key,title="Memento · "+(ch==null?"General":ch.name),body=r.title});
            }
            return result;
        }
    }
    public static class Startup {
        public static string Link { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup),"ClipDesk Community.lnk"); } }
        const string RegistryPath="Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\StartupFolder";
        public static bool Enabled { get { if(!File.Exists(Link))return false;using(var k=Registry.CurrentUser.OpenSubKey(RegistryPath)){var b=k==null?null:k.GetValue(Path.GetFileName(Link)) as byte[];return b==null||b.Length==0||b[0]!=3;} } }
        public static void Set(bool enable,string exe,string data=null) {
            if(!enable){if(File.Exists(Link))File.Delete(Link);return;}
            object shell=null,link=null;
            try {
                shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));link=shell.GetType().InvokeMember("CreateShortcut",BindingFlags.InvokeMethod,null,shell,new object[]{Link});
                string arguments="--background"+(data==null?"":" --data-dir \""+Path.GetFullPath(data)+"\"");
                foreach(var item in new Dictionary<string,string>{{"TargetPath",exe},{"Arguments",arguments},{"WorkingDirectory",Path.GetDirectoryName(exe)},{"Description","ClipDesk Community · calendar și notificări"},{"IconLocation",exe+",0"}})
                    link.GetType().InvokeMember(item.Key,BindingFlags.SetProperty,null,link,new object[]{item.Value});
                link.GetType().InvokeMember("Save",BindingFlags.InvokeMethod,null,link,null);
            }finally{if(link!=null)Marshal.FinalReleaseComObject(link);if(shell!=null)Marshal.FinalReleaseComObject(shell);}
            using(var k=Registry.CurrentUser.OpenSubKey(RegistryPath,true))if(k!=null&&k.GetValue(Path.GetFileName(Link))!=null)k.SetValue(Path.GetFileName(Link),new byte[]{2,0,0,0,0,0,0,0,0,0,0,0},RegistryValueKind.Binary);
        }
    }
}
