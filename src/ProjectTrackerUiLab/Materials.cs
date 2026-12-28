using Dalamud.Bindings.ImGui;

namespace ProjectTrackerUiLab;

internal sealed partial class Mix
{
    // Fixed examples. The paths are already in project order.
    private sealed record SourceRow(string Instance,string Phase,string Step,int Total,int Done,int? Assigned)
    {
        public int? Missing => Total-Done-Assigned;
    }

    private sealed class Example(string name,string quality,params SourceRow[] rows)
    {
        public readonly string Name=name, Title=name+" · "+quality;
        public readonly SourceRow[] Rows=rows;
        public readonly int Total=rows.Sum(x=>x.Total), Done=rows.Sum(x=>x.Done);
        public readonly int? Assigned=rows.Any(x=>x.Assigned==null)?null:rows.Sum(x=>x.Assigned);
        public int? Covered=>Done+Assigned;
        public int? Missing=>Total-Covered;
        public string PercentText=>Covered is int n ? Percent(n,Total)+" %" : "? %";
        public string Caption=>$"{CountText(Covered)} ({Done}) / {Total} · {PercentText}";
    }

    private const string Free="Unverteilter Phasenbedarf";
    private static readonly Example[] Examples=[
        new("Onyx","Beliebig",new("Instanz A","Herstellung","Step 1",100,100,0),
            new("Instanz A","Herstellung","Step 2",100,0,14),
            new("Instanz B","Verarbeitung",Free,100,0,0)),
        new("Cobalt Ingot","NQ",new("Instanz A","Herstellung","Step 1",30,30,0),
            new("Instanz A","Herstellung","Step 2",30,0,30),
            new("Instanz B","Herstellung",Free,30,0,10)),
        new("Silver Ingot","HQ",new("Instanz A","Herstellung",Free,20,0,20),
            new("Instanz A","Herstellung","Step 2",100,0,100)),
        new("Darksteel Ingot","Beliebig",new SourceRow("Instanz B","Verarbeitung",Free,60,60,0)),
        new("Alumina Salts","Beliebig",new("Instanz A","Herstellung","Step 1",100,100,0),
            new("Instanz B","Herstellung",Free,200,0,null)),
        new("Radz-at-Han Quenching Oil","Beliebig",new SourceRow("Instanz B","Zodiac","Oil",10,0,null)),
        new("Battledance Materia III","Beliebig",new SourceRow("Instanz A","Zodiac","Weapon + Materia",2,0,0)),
        new("Thavnairian Mist","Beliebig",Enumerable.Range(1,10).Select(n=>
            new SourceRow("Instanz "+n,"Zenith","Combine",3,n<=3?3:0,n is 4 or 5?3:0)).ToArray())
    ];

    private static string CountText(int? value)=>value?.ToString()??"?";
    private Example? hoveredMaterial;
    private int tracePage;

    private void Materials(float w)
    {
        float right=w-10, end=right-Math.Max(58,Length("Fehlend"))-12;
        float start=Math.Clamp(w*.38f,100,Math.Max(100,end-174));
        float bar=end-start;
        Label(10,18,"Material",White,13,start-12,true);
        Label(start,18,"Fortschritt",White,13,bar,true,.5f);
        Label(end+6,18,"Fehlend",White,13,right-end-6,true,1);
        Stroke(0,34,w,34,Edge);
        float y=38;
        var list=Examples.Where(t=>t.Name.Contains(query,StringComparison.OrdinalIgnoreCase)&&(!missing||t.Missing>0));
        list=order==1?list.OrderByDescending(t=>t.Missing):list.OrderBy(t=>t.Name);
        Example? hovered=null;
        foreach(var item in list)
        {
            float cy=y+RowHeight*.5f;
            Box(0,y,w,RowHeight,0x181c2a);
            MaterialIcon(item.Name,10,cy);
            Label(36,cy,item.Title,White,13,start-44);
            Move(0,y);
            ImGui.Dummy(Size(start,RowHeight));
            if(ImGui.IsItemHovered() && Length(item.Title)>start-44) ImGui.SetTooltip(item.Title);
            CoverageBar(start,cy,bar,item);
            Label(end+6,cy,CountText(item.Missing),item.Missing switch {null=>Dim,0=>Good,_=>Bad},13,right-end-6,true,1);
            Move(start,cy-10);
            ImGui.Dummy(Size(bar,20));
            if(ImGui.IsItemHovered())hovered=item;
            y+=RowHeight+1;
        }
        if(y==38)Label(0,63,"Keine passenden Materialien",Dim,13,w,false,.5f);
        if(hoveredMaterial!=hovered)tracePage=0;
        hoveredMaterial=hovered;
        if(hovered!=null)TraceTooltip(hovered);
    }

    private void CoverageBar(float x,float cy,float w,Example item)
    {
        float green=w*item.Done/item.Total;
        float filled=item.Covered is int n?w*n/item.Total:green;
        var draw=ImGui.GetWindowDrawList();
        void Segment(float left,float right,int color)
        {
            if(right<=left)return;
            draw.PushClipRect(At(x+left,cy-10),At(x+right,cy+10),true);
            draw.AddRectFilled(At(x,cy-10),At(x+w,cy+10),Ink(color,.46f),4*scale);
            draw.PopClipRect();
        }
        Segment(0,green,Good);
        Segment(green,filled,Warn);
        Segment(filled,w,item.Assigned.HasValue?Bad:Dim);
        string label=item.Caption;
        if(Length(label)+10>w)label=$"{CountText(item.Covered)} ({item.Done}) / {item.Total}";
        if(Length(label)+10>w)label=item.PercentText;
        Label(x,cy+1,label,Bg,13,w,true,.5f);
        Label(x,cy,label,0xffffff,13,w,true,.5f);
    }

    private void TraceTooltip(Example item)
    {
        var screen=ImGui.GetWindowViewport().WorkSize/scale;
        float w=Math.Min(448,screen.X-38);
        int perPage=Math.Clamp((int)((screen.Y*.74f-144)/60),1,6);
        int pages=(item.Rows.Length+perPage-1)/perPage;
        if(ImGui.IsKeyPressed(ImGuiKey.PageDown,false))tracePage++;
        if(ImGui.IsKeyPressed(ImGuiKey.PageUp,false))tracePage--;
        tracePage=Math.Clamp(tracePage,0,pages-1);
        var before=origin;
        ImGui.BeginTooltip();
        try
        {
            origin=ImGui.GetCursorScreenPos();
            Label(12,17,item.Title,Violet,14,w-24,true);
            Label(12,39,item.Caption,White,13,w-24,true);
            void Columns(float cy,string label,string total,string done,string assigned,string lack)
            {
                float cell=Math.Min(60,(w-128)/4);
                Label(12,cy,label,White,12,w-30-4*cell);
                Label(w-12-4*cell,cy,total,White,12,cell,false,1);
                Label(w-12-3*cell,cy,done,Good,12,cell,false,1);
                Label(w-12-2*cell,cy,assigned,assigned=="?"?Dim:Warn,12,cell,false,1);
                Label(w-12-cell,cy,lack,lack is "?" or "0"?Dim:Bad,12,cell,false,1);
            }
            Columns(64,"Herkunft","Bedarf","Erledigt","Bestand","Fehlt");
            Columns(84,"Gesamt",item.Total.ToString(),item.Done.ToString(),CountText(item.Assigned),CountText(item.Missing));
            Stroke(12,98,w-12,98,Edge);
            float y=113;
            string instance="",phase="";
            foreach(var row in item.Rows.Skip(tracePage*perPage).Take(perPage))
            {
                if(instance!=row.Instance)
                {
                    instance=row.Instance;
                    phase="";
                    Label(12,y,instance,Violet,13,w-24,true);
                    y+=20;
                }
                if(phase!=row.Phase)
                {
                    phase=row.Phase;
                    Label(22,y,phase,Dim,12,w-34);
                    y+=19;
                }
                Columns(y,"      "+row.Step,row.Total.ToString(),row.Done.ToString(),CountText(row.Assigned),CountText(row.Missing));
                y+=21;
            }
            if(pages>1){Label(12,y+4,$"Bild ↑ / Bild ↓   ·   {tracePage+1} / {pages}",Violet,12,w-24);y+=24;}
            else if(item.Assigned==null){Label(12,y+4,"?  Bestand unbekannt",Dim,12,w-24);y+=24;}
            ImGui.Dummy(Size(w,y+4));
        }
        finally { ImGui.EndTooltip();origin=before; }
    }
}
