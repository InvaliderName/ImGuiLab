using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace ProjectTrackerUiLab;

internal sealed partial class Mix
{

    private static readonly string[] Qualities=["Any","NQ","HQ"];
    private string page="",name="",note="";
    private Entry target=new(""),parent=new("");
    private int level,index,quality,quantity=1,choice;
    private bool launch;
    private void Open(string view)
    {
        page=view;launch=true;
    }
    private void Target(Entry node,Entry owner,int type,string view)
    {
        panel=false;
        target=node;parent=owner;level=type;
        name=node.Name;note=node.Note;
        quantity=1;index=-1;quality=0;
        Open(view);
    }
    private IEnumerable<Entry> Pool()=>level==0?jobs:level==1?jobs.SelectMany(j=>j.Rows):jobs.SelectMany(j=>j.Rows).SelectMany(p=>p.Rows);
    private void Badge(Entry row,int type,float x,float cy)
    {
        bool hit=Hit("group",x,cy-11,62,22,out bool hot);
        Box(x,cy-11,62,22,hot?Hover:0x312849,5,0x554170);
        if(row.Group==0)Label(x,cy,"Frei",Violet,12,62,false,.5f);
        else
        {
            Label(x+7,cy,"G"+row.Group,0xd1bbff,12,28);
            Box(x+35,cy-7,1,14,0x655180);
            int count=type==0?jobs.Count(j=>j.Group==row.Group):type==1?
                jobs.Sum(j=>j.Rows.Count(p=>p.Group==row.Group)):
                jobs.Sum(j=>j.Rows.Sum(p=>p.Rows.Count(t=>t.Group==row.Group)));
            Label(x+36,cy,count.ToString(),0xd1bbff,12,25,true,.5f);
        }
        if(hit)
        {
            target=row; level=type;
            ShowGroup();
        }
    }
    private void ShowGroup()
    {
        choice=target.Group;
        if(sidebar){panel=true;page="";launch=false;}
        else Open("group");
    }
    private string GroupTitle()=>target.Group==0?"Ohne Gruppe":$"Gruppe G{target.Group} · {Pool().Count(e=>e.Group==target.Group)} Mitglieder";
    private void Side(float w)
    {
        Label(3,14,GroupTitle(),White,15,w-36,true);
        if(Button("×",w-31,0,30)){panel=false;return;}
        Label(3,41,"Zusatzentwurf · nicht freigegeben",Violet,12,w-5);
        Group(w,57,Math.Max(110,ImGui.GetContentRegionAvail().Y/scale-193));
    }
    private void Group(float w,float y,float listHeight)
    {
        Label(0,y+11,target.Name,Dim,13,w);
        Label(0,y+43,"Zuordnung");
        var groups=Pool().Where(e=>e.Group>0).GroupBy(e=>e.Group).OrderBy(g=>g.Key).ToList();
        var ids=groups.Select(g=>g.Key).Prepend(0).ToList();
        ids.Add(ids.Last()+1);
        var labels=groups.Select(g=>"G"+g.Key+" · "+g.First().Name).Prepend("Unabhängig").Append("+ Neue Gruppe").ToArray();
        int picked=Math.Max(0,ids.IndexOf(choice));
        if(Select("groupSelect",0,y+55,w,labels[picked],labels,ref picked))choice=ids[picked];
        Area("members",0,y+96,w,listHeight,room=>
        {
            float line=0;
            if(target.Group==0)return;
            foreach(var job in jobs)
            {
                IEnumerable<Entry> entries=level switch {0=>[job],1=>job.Rows,_=>job.Rows.SelectMany(p=>p.Rows)};
                foreach(var e in entries.Where(e=>e.Group==target.Group))
                {
                    Label(0,line+14,job.Name,White,13,room*.42f,true);
                    Label(room*.43f,line+14,e.Name,Dim,12,room*.57f,false,1);
                    line+=28;
                }
            }
            Move(0,line);ImGui.Dummy(Size(1,1));
        });
        if(Button("Zuordnung ändern",w-146,y+listHeight+110,146,Accent))
        {
            target.Group=choice;
            panel=false;page="";
        }
    }
    private void Dialog()
    {
        const string key="##mixDialog";
        if(launch){ImGui.OpenPopup(key);launch=false;}
        if(page=="")return;
        float list=Math.Min(280,height*.42f);
        float w=Math.Min(420,width*.95f);
        float h=page switch
        {
            "group"=>list+230,"settings"=>248,"extensions"=>271,"actions"=>level==1?193:194,
            "change" or "step" or "phase"=>262,"instance"=>186,
            "material" or "item" or "goal"=>304,"info"=>264,"presets"=>183,_=>178
        };
        bool visible=true;
        ImGui.SetNextWindowPos(At(width/2,height/2),ImGuiCond.Always,new Vector2(.5f,.5f));
        ImGui.SetNextWindowSize(Size(w,Math.Min(h,height*.9f)));
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding,9*scale);
        ImGui.PushStyleColor(ImGuiCol.WindowBg,Color(0x191c2b));
        ImGui.PushStyleColor(ImGuiCol.Border,Color(0x53466b));
        ImGui.PushStyleColor(ImGuiCol.ModalWindowDimBg,Color(0x050611,.59f));
        var before=origin;
        try
        {
            if(!ImGui.BeginPopupModal(key,ref visible,ImGuiWindowFlags.NoTitleBar|ImGuiWindowFlags.NoMove|ImGuiWindowFlags.NoSavedSettings|ImGuiWindowFlags.NoResize))return;
            try
            {
                origin=ImGui.GetCursorScreenPos()+Size(18,18);
                w=ImGui.GetContentRegionAvail().X/scale-36;
                string title=page switch
                {
                    "settings"=>"Darstellung","extensions"=>"Zusatzentwurf · nicht freigegeben","presets"=>"Vorlagen",
                    "info"=>"Diagnose","leave"=>"Entwurf verwerfen?","reset"=>"Vorschau zurücksetzen?",
                    "actions"=>target.Name,"group"=>GroupTitle(),"remove"=>"Step entfernen?",
                    "change"=>"Eintrag bearbeiten","step"=>"Step hinzufügen","phase"=>"Phase hinzufügen",
                    "instance"=>"Instanz hinzufügen","material"=>"Material bearbeiten","item"=>"Item hinzufügen",
                    "goal"=>"Ziel hinzufügen",_=>"Zodiac Relic"
                };
                Label(0,21,title,White,16,w-40,true);
                if(Button("×",w-32,3,32,0,32,White,20)||(!ImGui.IsAnyItemActive()&&ImGui.IsKeyPressed(ImGuiKey.Escape,false)))page="";
                ImGui.PushID(page);
                try { Body(w,list); } finally {ImGui.PopID();}
                if(page=="")ImGui.CloseCurrentPopup();
                else if(launch)launch=false;
            }
            finally{ImGui.EndPopup();origin=before;}
        }
        finally{ImGui.PopStyleColor(3);ImGui.PopStyleVar();}
    }
    private void Input(string caption,float y,float w,ref string text)
    {
        Label(0,y,caption);
        Move(0,y+13);ImGui.SetNextItemWidth(w*scale);
        ImGui.InputText("##"+caption,ref text,150);
    }
    private void Body(float w,float list)
    {
        void Line(float y,string s)=>Label(0,y,s,0xc9cbe0,13,w);
        void Extra(float y)=>Label(0,y,"Zusatzentwurf · nicht freigegeben",Violet,12,w);
        bool Save(float y)=>Button("Übernehmen",w-104,y,104,Accent);
        switch(page)
        {
            case "": return;
            case "group": Group(w,50,list);return;
            case "presets":
                Label(0,67,"Zodiac Relic",White,13,155,true);
                if(Button("Vorlage bearbeiten",w-155,52,155,Accent)){Edit(true);page="";}
                Line(106,"Die Vorschau verwendet für Projekt und Vorlage");
                Line(126,"denselben Beispieldatensatz.");return;
            case "info":
                Line(61,"Lokale Vorschau · keine Verbindung zu Allagan Tools.");
                Line(100,$"{jobs.Count} Instanzen · {Total} Phasen · {Steps} Steps");
                Line(140,"Fortschritt, Gruppenzuordnung und Bearbeitung sind");
                Line(161,"simuliert. Materialwerte sind statisch. Beim Neuladen");
                Line(182,"wird der Ausgangszustand wiederhergestellt.");return;
            case "reset":case "leave":case "remove":
                Line(65,page=="reset"?"Alle temporären Änderungen gehen verloren.":page=="leave"?"Bearbeitung verwerfen und zum Projekt zurückkehren?":target.Name+" aus diesem Entwurf entfernen?");
                if(Button(page=="reset"?"Zurücksetzen":page=="leave"?"Verwerfen":"Entfernen",0,99,120,Accent))
                {
                    if(page=="reset")Reset();
                    else if(page=="leave")Finish(false);
                    else {parent.Rows.Remove(target);panel=false;}
                    page="";
                }
                return;
            case "settings":
                Label(0,64,"Darstellungsdichte");
                Select("density",0,77,w,Densities[density],Densities,ref density);
                Line(131,"Die Schriftgröße bleibt gleich. Die Trennlinie neben");
                Line(151,"den Instanzen lässt sich mit der Maus verschieben.");
                if(Button("Fertig",0,174,66,Accent))page="";
                if(Button("Weitere Optionen · Entwurf",w-209,174,209,0,29,Violet))Open("extensions");
                return;
            case "extensions":
                string[] layouts=["Hybrid","Hierarchy","Sections"];
                Label(0,57,"Projektansicht");
                if(Select("layout",0,70,w,layouts[layout],layouts,ref layout))
                {
                    resetScroll=true;
                    Job.Open=true;panel=false;
                }
                if(Hit("sidebar",0,112,w,29,out _)){sidebar=!sidebar;panel=false;}
                Tick(0,126,sidebar);Label(26,126,"Gruppen als Seitenleiste statt Popover");
                if(Hit("notes",0,146,w,29,out _))notes=!notes;
                Tick(0,160,notes);Label(26,160,"Notizen im Zeilenhinweis");
                if(Button("Fertig",0,194,71,Accent))page="";
                return;
            case "actions":
                if(Button("Bearbeiten",0,52,112,Soft))Open("change");
                if(Button("Gruppe",120,52,82,Soft))ShowGroup();
                if(level==1)
                {
                    if(Button("+ Step",210,52,82,Accent)){name=note="";Open("step");}
                }
                else if(Button("Entfernen",210,52,100,Soft))Open("remove");
                Extra(104);
                if(Button("+ Item",0,119,78,Soft)){name="Alexandrite";Open("item");}
                if(Button("+ Ziel",86,119,78,Soft)){name="Paladin";quantity=50;Open("goal");}
                return;
            case "instance":case "phase":case "step":case "change":
                bool desc=page!="instance";
                if(page is "phase" or "instance")Extra(52);
                Input("Name",page is "phase" or "instance"?76:60,w,ref name);
                if(desc)Input("Notiz",page=="phase"?140:127,w,ref note);
                if(Save(desc?192:124)&&name.Trim().Length>0)
                {
                    if(page=="instance"){jobs.Add(new(name));Choose(jobs.Count-1);Job.Open=true;}
                    else if(page=="phase"){target.Rows.Add(new(name,note){Open=true});target.Open=true;}
                    else if(page=="step"){target.Rows.Add(new(name,note));target.Open=true;}
                    else {target.Name=name;if(desc)target.Note=note;}
                    page="";
                }
                return;
            case "material":case "item":case "goal":
                Extra(49);
                Input(page=="goal"?"Job":"Material",74,w,ref name);
                Label(0,136,page=="goal"?"Stufe":"Menge");
                Move(0,149);ImGui.SetNextItemWidth(130*scale);ImGui.InputInt("##amount",ref quantity);
                if(page!="goal")
                {
                    Label(146,136,"Qualität");
                    Select("quality",146,149,w-146,Qualities[quality],Qualities,ref quality);
                }
                if(Save(218)&&name.Trim().Length>0)
                {
                    int? have=index>=0 && target.Items[index].Name==name && target.Items[index].Qty==quantity
                        ?target.Items[index].Have:null;
                    var item=(name,Math.Max(1,quantity),page=="goal"?"Stufe":Qualities[quality],have);
                    if(index<0)target.Items.Add(item);else target.Items[index]=item;
                    target.Open=true;page="";
                }
                return;
        }
    }
}
