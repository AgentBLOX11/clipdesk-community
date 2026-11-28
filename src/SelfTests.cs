using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace ClipDesk {
    public static class SelfTests {
        public static int Run(string output) {
            var results=new List<string>();
            Action<bool,string> check=(ok,name)=>{if(!ok)throw new Exception(name);results.Add("PASS: "+name);};
            Action<Action,string> rejects=(action,name)=>{bool failed=false;try{action();}catch{failed=true;}check(failed,name);};
            string temp=Path.Combine(output,"self-test-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
            try {
                var empty=new Calendar();check(empty.channels.Count==0&&empty.clips.Count==0,"First run contains no personal channels or clips");Store.Validate(empty);
                var t=DateTimeOffset.Parse("2030-07-10T21:00:00+03:00",CultureInfo.InvariantCulture);
                var doc=new Calendar();doc.preferences.timeZoneId="GTB Standard Time";doc.channels.Add(new Channel{id="demo",name="Demo channel",platform="TikTok",submissionWindowMinutes=30});doc.clips.Add(new Clip{id="demo-clip",channelId="demo",title="Example clip",publishAt=t.ToString("o")});Store.Validate(doc);
                var state=new AlertState();check(Rules.Due(doc,state,t.AddMinutes(-6)).Count==0,"No early notification");var alerts=Rules.Due(doc,state,t.AddMinutes(-5));check(alerts.Count==1&&alerts[0].key.Contains("before:5"),"Advance notification honors configured minutes");state.notified.Add(alerts[0].key);check(Rules.Due(doc,state,t.AddMinutes(-4)).Count==0,"Advance notification is deduplicated");
                alerts=Rules.Due(doc,state,t);check(alerts.Count==1&&alerts[0].key.EndsWith(":0"),"Notification at planned publication time");state.notified.Add(alerts[0].key);check(Rules.Due(doc,state,t.AddMinutes(1)).Count==0,"Publication notification is deduplicated");check(Rules.Due(doc,state,t.AddMinutes(10))[0].key.EndsWith(":10"),"10 minute follow-up");check(Rules.Due(doc,state,t.AddMinutes(25))[0].key.EndsWith(":25"),"25 minute follow-up");check(Rules.Due(doc,state,t.AddMinutes(31))[0].warning,"Campaign deadline warning");check(Rules.Due(doc,state,t.AddDays(1)).Count==0,"Stale alerts older than 24h ignored");
                doc.preferences.enabled=false;check(Rules.Due(doc,state,t.AddMinutes(10)).Count==0,"Master notification switch");doc.preferences.enabled=true;doc.channels[0].notifications=false;check(Rules.Due(doc,state,t.AddMinutes(10)).Count==0,"Per-channel notification switch");doc.channels[0].notifications=true;doc.clips[0].notifications=false;check(Rules.Due(doc,state,t.AddMinutes(10)).Count==0,"Per-clip notification switch");doc.clips[0].notifications=true;
                doc.clips[0].status="draft";check(Rules.Due(doc,state,t.AddMinutes(10)).Count==0,"Draft clips do not notify");doc.clips[0].status="submitted";check(Rules.Due(doc,state,t.AddMinutes(10)).Count==0,"Submitted clips do not notify");doc.clips[0].status="planned";
                doc.channels[0].submissionWindowMinutes=0;check(!Rules.Due(doc,state,t.AddMinutes(40))[0].warning,"Zero deadline disables expiry warnings");doc.channels[0].submissionWindowMinutes=5;check(Rules.Due(doc,state,t.AddMinutes(6))[0].warning,"Custom per-channel deadline");doc.channels[0].submissionWindowMinutes=30;
                doc.preferences.after10=false;doc.preferences.after25=false;doc.preferences.atPublication=false;check(Rules.Due(doc,state,t.AddMinutes(25)).Count==0,"Optional follow-ups can all be disabled");doc.preferences.atPublication=true;
                doc.reminders.Add(new PersonalReminder{id="reminder",title="Personal example",due=t.ToString("o")});check(Rules.Due(doc,state,t).Any(a=>a.key.StartsWith("personal:")),"Personal reminder at chosen time");doc.reminders[0].completed=true;check(!Rules.Due(doc,state,t).Any(a=>a.key.StartsWith("personal:")),"Completed personal reminders remain quiet");
                var offset=DateTimeOffset.Parse("2030-07-10T18:00:00Z");check(doc.clips[0].When==offset,"ISO offset conversion preserves the instant");check(Rules.Local(t,doc).Hour==21,"Calendar uses selected timezone");rejects(()=>Rules.FromLocal(new DateTime(2030,3,31,3,30,0),doc),"Reject nonexistent daylight-saving time");rejects(()=>Rules.FromLocal(new DateTime(2030,10,27,3,30,0),doc),"Reject ambiguous daylight-saving time");
                string path=Path.Combine(temp,"calendar.json");Store.Write(path,doc);var restored=Store.LoadCalendar(path);check(restored.channels.Count==1&&restored.clips.Count==1&&restored.reminders[0].completed,"Calendar settings clips and reminders round-trip");restored.clips[0].title="Updated";Store.Write(path,restored);check(File.Exists(path+".backup"),"Atomic save retains previous calendar backup");check(Store.LoadCalendar(path+".backup").clips[0].title=="Example clip","Backup preserves previous content");
                string history=Path.Combine(temp,"state.json");Store.Write(history,state);check(Store.Read(history,()=>new AlertState()).notified.Count==state.notified.Count,"Notification history survives restart");
                var imported=new Calendar();Store.Import(imported,doc);Store.Import(imported,doc);check(imported.channels.Count==1&&imported.clips.Count==1,"Repeated imports do not duplicate stable IDs");doc.clips[0].title="Changed import";Store.Import(imported,doc);check(imported.clips[0].title=="Changed import","Import updates existing clip");
                var broken=Store.Json().Deserialize<Calendar>(Store.Json().Serialize(doc));broken.clips[0].channelId="missing";rejects(()=>Store.Import(imported,broken),"Import rejects missing channel references");check(imported.clips[0].channelId=="demo","Invalid import leaves live calendar unchanged");broken=Store.Json().Deserialize<Calendar>(Store.Json().Serialize(doc));broken.channels.Add(broken.channels[0]);rejects(()=>Store.Validate(broken),"Duplicate IDs rejected");broken=Store.Json().Deserialize<Calendar>(Store.Json().Serialize(doc));broken.clips[0].status="unknown";rejects(()=>Store.Validate(broken),"Unknown clip state rejected");
                rejects(()=>Store.Date("2030-07-10T21:00:00"),"Timezone-free timestamps rejected");rejects(()=>Store.Url("javascript:alert(1)"),"Script URLs rejected");rejects(()=>Store.Url("file:///C:/example"),"Local file URLs rejected");rejects(()=>Store.Url("https://name:secret@example.com/"),"Embedded credentials rejected");Store.Url("https://example.com/campaign");check(true,"Arbitrary HTTPS campaign URLs supported");
                File.WriteAllText(path,"broken json");rejects(()=>Store.LoadCalendar(path),"Corrupt data is not silently overwritten");check(File.ReadAllText(path)=="broken json","Corrupt input remains available for recovery");
                File.WriteAllLines(Path.Combine(output,"self-test.txt"),results);return 0;
            }catch(Exception ex){results.Add("FAIL: "+ex.Message);File.WriteAllLines(Path.Combine(output,"self-test.txt"),results);return 1;}
            finally{if(Directory.Exists(temp))Directory.Delete(temp,true);}
        }
    }
}
