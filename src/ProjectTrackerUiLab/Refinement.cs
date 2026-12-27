using Dalamud.Bindings.ImGui;

namespace ProjectTrackerUiLab;

internal sealed partial class Preview
{
    internal static bool Tab(string id,string name,float w,bool active)
    {
        bool hit=Hit(id,w,27,out var pos,out bool hot);
        if(hot||active) Box(pos,w,26,hot?Hover:Raised,0,3);
        if(active) Line(pos,0,26,w,26,Violet,2);
        Text(pos,Math.Max(3,(w-ImGui.CalcTextSize(name).X/Scale)/2),6,name,active?Violet:hot?White:Muted,14,w-5,active);
        return hit;
    }

    private readonly HashSet<int>[] folds=Jobs.Select((_,i)=>new HashSet<int>(i==0?[0,2]:i==3?[0]:Array.Empty<int>())).ToArray();
    private readonly HashSet<int> closed=[];
    private bool paired;
    private void Sections()
    {
        Label("Zodiac Relic    /    Sections",White,17);
        if(Tab("fixed",T("Feste Spalten","Fixed columns"),155,!paired)) paired=false;
        Same();
        if(Tab("paired",T("Bisherige Zeilen","Previous rows"),155,paired)) paired=true;
        Same(); if(Tab("lang",german?"EN":"DE",48,false)) german=!german;
        Gap();
        Child("sections",0,Math.Max(145,Height),()=>
        {
            int cols=Width>=960?2:1;
            if(!ImGui.BeginTable("list",cols,ImGuiTableFlags.BordersInnerV|ImGuiTableFlags.PadOuterX))return;
            int old=job;
            var saved=expanded;
            try
            {
                for(int col=0;col<(paired?Jobs.Length:cols);col++)
                {
                    ImGui.TableNextColumn();
                    for(int i=col;i<Jobs.Length;i+=paired?Jobs.Length:cols)
                    {
                        ImGui.PushID(i);
                        try
                        {
                            job=i;expanded=folds[i];
                            float w=Width;
                            if(Hit("instance",w,36,out var at,out var hot)&&!closed.Remove(i))closed.Add(i);
                            Box(at,w,36,hot?Hover:Active,0,4);
                            Text(at,12,9,Jobs[i]+"  ·  "+Relics[i],White,16,w-62,true);
                            Text(at,w-41,10,closed.Contains(i)?"+":"−",Violet);
                            if(!closed.Contains(i))for(int p=0;p<Phases.Length;p++)
                            {
                                Row(p,-1,expanded.Contains(p));
                                if(expanded.Contains(p))for(int k=0;k<Steps[p].Length;k++)Row(p,k,true);
                            }
                            Gap(8);
                        }
                        finally { ImGui.PopID(); }
                    }
                }
            }
            finally {job=old;expanded=saved;ImGui.EndTable();}
        });
    }

    private bool separate,always,restore,remember=true,icons=true,project=true,material=true,editor=true,tips=true;
    private int layout=2,density=1,link=1,bar;
    private static void Band(string text)
    {
        Gap(5);
        var at=ImGui.GetCursorScreenPos();
        Box(at,Width,26,Raised,0,3);
        Box(at,3,26,Purple);
        Text(at,10,6,text,Violet,14,Width-14,true);
        Gap(26);
    }
    private static void SelectLine(string caption,ref int value,params string[] options)
    {
        Label(caption);
        for(int i=0;i<options.Length;i++)
        {
            float w=ImGui.CalcTextSize(options[i]).X/Scale+24;
            if(i>0 && ImGui.GetItemRectMax().X+w*Scale+8*Scale<ImGui.GetWindowPos().X+ImGui.GetWindowWidth()-22*Scale) Same(4);
            if(Tab(caption+i,options[i],w,i==value))value=i;
        }
    }
    private static void Option(string caption,ref bool value,bool enabled=true)
    {
        ImGui.BeginDisabled(!enabled);
        try { ImGui.Checkbox(caption,ref value); } finally { ImGui.EndDisabled(); }
    }
    private void SettingsPreview()
    {
        if(Tab("de","Deutsch",95,german))german=true;
        Same();if(Tab("en","English",95,!german))german=false;
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,V(6,4));
        try
        {
            Band(T("Darstellung","Appearance"));
            SelectLine(T("Projektansicht","Project layout"),ref layout,"Hybrid",T("Hierarchie","Hierarchy"),T("Abschnitte","Sections"));
            SelectLine(T("Zeilendichte","Density"),ref density,T("Komfortabel","Comfortable"),T("Kompakt","Compact"),T("Dicht","Dense"));
            SelectLine(T("Gruppen im Editor","Editor links"),ref link,"Popover",T("Seitenleiste","Sidebar"));
            Band(T("Navigation und Fenster","Navigation and windows"));
            Option(T("Separates Navigationsfenster","Separate navigation window"),ref separate);
            ImGui.Indent(15*Scale);
            Option(T("Projekte immer in eigenen Fenstern öffnen","Always open projects in separate windows"),ref always,separate);
            Option(T("Projektfenster beim Start wiederherstellen","Restore open project windows on startup"),ref restore,separate&&always);
            ImGui.Unindent(15*Scale);
            ImGui.TextWrapped(!separate?T("Für eigene Projektfenster zuerst die separate Navigation aktivieren.","Enable separate navigation first to use separate windows by default."):
                !always?T("Zum Wiederherstellen Projekte immer in eigenen Fenstern öffnen.","Always open projects separately to enable restore."):
                T("Die Wiederherstellung gilt für zuletzt offene Projekte.","Restore applies to previously open projects."));
            if(separate)Button("nav",T("Navigation öffnen","Open navigation"),190);
            Option(T("Aufklappzustände merken","Remember expanded rows"),ref remember);
            Band(T("Fortschritt und Symbole","Progress and icons"));
            SelectLine(T("Balken","Bars"),ref bar,T("Verlauf","Gradient"),T("Einfarbig","Solid"));
            Option(T("Symbole anzeigen","Show icons"),ref icons);
            ImGui.Indent(15*Scale);
            Option(T("Projektansicht","Projects"),ref project,icons);
            Option(T("Materialien","Materials"),ref material,icons);
            Option(T("Editoren","Editors"),ref editor,icons);
            Option("Tooltips",ref tips,icons);
            ImGui.Unindent(15*Scale);
        }
        finally {ImGui.PopStyleVar();}
    }
}
