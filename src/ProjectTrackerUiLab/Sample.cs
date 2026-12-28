using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace ProjectTrackerUiLab;

internal sealed partial class Mix
{

    private sealed class Entry(string title,string note="",int group=0)
    {
        public string Name=title, Note=note;
        public int Group=group;
        public bool Done,Open;
        public List<Entry> Rows=[];
        public List<(string Name,int Qty,string Quality,int? Have)> Items=[];
        public int Count=>Rows.Count(x=>x.Complete);
        public bool Complete=>Rows.Count==0?Done:Rows.All(x=>x.Complete);
        public Entry Copy()
        {
            var copy=(Entry)MemberwiseClone();
            copy.Rows=Rows.Select(x=>x.Copy()).ToList();
            copy.Items=[..Items];
            return copy;
        }
    }

    private static readonly (string Name,int? Stock,int Need)[] Stock=[
        ("Alexandrite",16,40),("Alumina Salts",3,6),("Atma of the Lion",1,8),("Battledance Materia III",0,2),
        ("Radz-at-Han Quenching Oil",null,7),("Silver Ingot",60,120),("Thavnairian Mist",6,6)];
    private static List<Entry> Sample()
    {
        string[] phases=["Zodiac","Zenith","Atma","Animus","Novus","Nexus","Zodiac Braves","Zodiac Zeta"];
        string[][] steps=[
            ["Weapon + Materia","Chimera","Amdapor Keep","Beastmen Hunt","Hydra","Ifrit Hard","Garuda Hard","Titan Hard","Oil"],
            ["Combine"],
            ["Atma of the Lion","Atma of the Water-bearer","Atma of the Ram","Atma of the Crab","Atma of the Fish","Atma of the Bull","Atma of the Scales","Atma of the Twins","Atma of the Scorpion","Atma of the Archer","Atma of the Goat","Atma of the Maiden"],
            ["Book of Skyfall I","Book of Skyearth I","Book of Skywind I","Book of Skyfall II","Book of Skyfire I","Book of Skyfire II","Book of Skywind II","Book of Netherfire I","Book of Netherfall I"],
            ["Obtain Items","Obtain Sphere Scroll","Infuse Sphere Scroll using Materia"],
            ["Soulglaze Novus Weapon","Collect 2,000 Light"],
            ["A Ponze of Flesh","Labor of Love","A Treasured Mother","Method in His Malice"],
            ["Mahatma of the Ram","Mahatma of the Bull","Mahatma of the Twins","Mahatma of the Crab","Mahatma of the Lion","Mahatma of the Maiden","Mahatma of the Scales","Mahatma of the Scorpion","Mahatma of the Archer","Mahatma of the Goat","Mahatma of the Water-bearer","Mahatma of the Fish","Celebrate, youre done!"]];
        string[][] jobs=[
            ["Paladin","Excalibur + Aegis"],
            ["Warrior","Ragnarok"],
            ["Dragoon","Longinus"],
            ["Monk","Kaiser Knuckles"],
            ["Ninja","Sasuke's Blades"],
            ["Bard","Yoichi Bow"],
            ["Black Mage","Lilith Rod"],
            ["Summoner","Apocalypse"],
            ["White Mage","Nirvana"],
            ["Scholar","Last Resort"]];
        string[] areas=["Outer La Noscea","Upper La Noscea","Middle La Noscea","Western La Noscea","Lower La Noscea","Eastern Thanalan","Central Thanalan","Western Thanalan","South Shroud","North Shroud","East Shroud","Central Shroud"];
        int[] cleared=[8,2,0,0,8,0,8,0,2,0];
        List<Entry> sample=[];
        for(int j=0;j<jobs.Length;j++)
        {
            var job=new Entry(jobs[j][0],jobs[j][1],1){Open=j==1};
            sample.Add(job);
            int g=0;
            for(int p=0;p<phases.Length;p++)
            {
                var phase=new Entry(phases[p],"",p+1){Open=j==1&&p==2};
                job.Rows.Add(phase);
                for(int k=0;k<steps[p].Length;k++)
                    phase.Rows.Add(new(steps[p][k],p==2?areas[k]:"",++g)
                    { Done=p<cleared[j] || j==1 && p==2 && k==0 });
            }
        }
        // Explicit display values only. No distribution or inventory lookup.
        var warrior=sample[1].Rows;
        warrior[0].Note="Die restlichen Barren für später aufheben.";
        warrior[0].Items.Add(("Silver Ingot",20,"NQ",10));
        warrior[0].Rows[0].Items.Add(("Silver Ingot",100,"NQ",50));
        warrior[0].Rows[0].Items.Add(("Battledance Materia III",2,"Any",0));
        warrior[0].Rows[8].Items.Add(("Radz-at-Han Quenching Oil",7,"Any",null));
        sample[0].Rows[1].Rows[0].Items.Add(("Thavnairian Mist",3,"Any",3));
        warrior[1].Rows[0].Items.Add(("Thavnairian Mist",3,"Any",3));
        warrior[2].Note="FATEs mit ausgerüsteter Zenith-Waffe";
        warrior[2].Rows[0].Items.Add(("Atma of the Lion",8,"Any",1));
        warrior[4].Items.Add(("Alexandrite",40,"Any",16));
        warrior[4].Rows[2].Note="Zuerst die gewünschte Verteilung der Attribute prüfen und danach die Materia in der richtigen Reihenfolge einsetzen. Noch fehlende Stücke besorgen.";
        warrior[6].Items.Add(("Alumina Salts",6,"Any",3));
        return sample;
    }
    private List<Entry> jobs=Sample(), backup=[];
    private int selected=1,density=1,layout,order;
    private bool editing,preset,materials,missing,sidebar,notes=true,resetScroll;
    private string query="";
    private float rail=222;
    private static readonly string[] Densities=["Komfortabel","Kompakt","Dicht"];
    private int RowHeight=>38-6*density;
    private Entry Job=>jobs[selected];
    private int Total=>jobs.Sum(x=>x.Rows.Count);
    private int Steps=>jobs.Sum(x=>x.Rows.Sum(p=>p.Rows.Count));

    private void Choose(int j)
    {
        selected=j;
        query="";
        resetScroll=true;
        foreach(var p in Job.Rows)
        {
            p.Open=false;
            foreach(var step in p.Rows)step.Open=false;
        }
        if(Job.Rows.Count>0)Job.Rows[Math.Min(Job.Rows.Count-1,Job.Count)].Open=true;
    }
    private void Edit(bool template)
    {
        backup=jobs.Select(x=>x.Copy()).ToList();
        editing=true; preset=template; materials=false; query="";
    }
    private void Finish(bool apply)
    {
        if(!apply) jobs=backup;
        selected=Math.Min(selected,jobs.Count-1);
        backup=[]; editing=false; preset=chosen.Template; query=""; panel=false;
    }
    private void Reset()
    {
        ResetLibrary();
        jobs=Sample(); backup=[]; selected=density=1; layout=order=0;
        editing=preset=materials=missing=sidebar=panel=false;
        notes=resetScroll=true; rail=222; query="";
    }
}
