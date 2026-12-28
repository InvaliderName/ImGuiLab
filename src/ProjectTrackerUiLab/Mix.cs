using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace ProjectTrackerUiLab;

internal sealed partial class Mix
{

    public bool Visible;
    private static readonly (ImGuiCol,int)[] Palette=[
        (ImGuiCol.WindowBg,Bg),(ImGuiCol.ChildBg,0x141824),(ImGuiCol.PopupBg,0x191c2b),
        (ImGuiCol.Text,White),(ImGuiCol.TextDisabled,Dim),(ImGuiCol.Border,Edge),
        (ImGuiCol.TitleBg,0x151824),(ImGuiCol.TitleBgActive,0x24243a),
        (ImGuiCol.FrameBg,0x0d101b),(ImGuiCol.FrameBgHovered,Hover),(ImGuiCol.FrameBgActive,0x212236),
        (ImGuiCol.Header,0x31294c),(ImGuiCol.HeaderHovered,Hover),(ImGuiCol.HeaderActive,Accent),
        (ImGuiCol.Button,0x0d101b),(ImGuiCol.ButtonHovered,Hover),(ImGuiCol.ButtonActive,Accent),
        (ImGuiCol.ScrollbarBg,Bg),(ImGuiCol.ScrollbarGrab,0x464158),(ImGuiCol.ScrollbarGrabHovered,0x70529b)];

    public void Draw()
    {
        if(!Visible && !libraryOpen)return;
        scale=ImGui.GetTextLineHeight()/14;
        foreach(var (key,c) in Palette)ImGui.PushStyleColor(key,Color(c));
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding,Vector2.Zero);
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing,Vector2.Zero);
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,Size(9,7));
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize,1f);
        ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding,5*scale);
        ImGui.PushStyleVar(ImGuiStyleVar.ScrollbarSize,9*scale);
        ImGui.PushStyleVar(ImGuiStyleVar.PopupRounding,8*scale);
        try
        {
            if(Visible)DrawBoardWindow();
            if(libraryOpen)DrawLibrary();
        }
        finally { ImGui.PopStyleVar(7); ImGui.PopStyleColor(Palette.Length); }
    }

    private void DrawBoardWindow()
    {
        if(focusBoard){ ImGui.SetNextWindowFocus(); ImGui.SetNextWindowCollapsed(false); focusBoard=false; }
        var screen=ImGui.GetMainViewport().WorkSize;
        ImGui.SetNextWindowSize(Vector2.Min(screen*.95f,Size(1008,760)),ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowSizeConstraints(Vector2.Min(screen*.93f,Size(408,430)),new(10000,10000));
        bool draw=ImGui.Begin("Project Tracker UI Lab###MixLab020",ref Visible,ImGuiWindowFlags.NoSavedSettings|ImGuiWindowFlags.NoScrollbar|ImGuiWindowFlags.NoScrollWithMouse);
        try
        {
            if(!draw)return;
            origin=ImGui.GetCursorScreenPos();
            width=ImGui.GetContentRegionAvail().X/scale;
            height=ImGui.GetContentRegionAvail().Y/scale;
            Navigation();
            float y=Header();
            y=Tools(y);
            float pad=Narrow?4:12, foot=height-35;
            Board(pad,y,width-2*pad,Math.Max(30,foot-y-6));
            Box(0,foot,width,1,Edge);
            bool extra=layout!=0&&!materials||panel;
            Label(pad,foot+18,extra?"Zusatzentwurf · nicht freigegeben":editing?"Gruppen per Klick auf G-Nummer":"Lokale Vorschau · Beispieldaten",Dim,12,width-194);
            if(Button(Densities[density],width-181,foot+5,84,0,25,Violet,12))Open("settings");
            if(Button("Zurücksetzen",width-96,foot+5,90,0,25,Dim,12))Open("reset");
            Dialog();
        }
        finally { ImGui.End(); }
    }

    private void Star(float x,float y,float r)
    {
        for(int i=0;i<8;i++)
        {
            Vector2 Point(int k)=>new(MathF.Cos(k*MathF.PI/4),MathF.Sin(k*MathF.PI/4));
            var a=Point(i)*(i%2==0?r:r*.38f);
            var b=Point(i+1)*(i%2==0?r*.38f:r);
            Stroke(x+a.X,y+a.Y,x+b.X,y+b.Y,Violet,1.35f);
        }
    }
    private void Navigation()
    {
        Box(0,0,width,46,0x151824); Box(0,45,width,1,Edge);
        float x=Medium?7:16;
        Star(x+10,23,9);
        if(!Narrow) Label(x+28,23,"Project Tracker",White,15,125,true);
        x+=Narrow?28:Medium?145:156;
        foreach(string name in new[]{"Projekte","Vorlagen","Einstellungen","Diagnose"})
        {
            float w=Length(name)+(Medium?18:30);
            if(Tab(name,x,0,w,46,name==(preset?"Vorlagen":"Projekte")))
            {
                if(name=="Einstellungen")Open("settings");
                else if(name=="Diagnose")Open("info");
                else ShowLibrary(name=="Vorlagen");
            }
            x+=w+4;
        }
        if(!Medium)Label(width-130,23,"UI Lab · Entwurf",Dim,12,114,false,1);
    }
    private void Sky(float w,float y,float h)
    {
        if(width<=930)return;
        float z=Math.Max(w/1040,h/80),cx=width/2,cy=y+h/2;
        Vector2 P(float x,float t)=>At(cx+(x-520)*z,cy+(t-40)*z);
        var d=ImGui.GetWindowDrawList();
        ImGui.PushClipRect(At(14,y+1),At(width-14,y+h-1),true);
        try
        {
            (int x,int t)[] path=[(259,63),(335,34),(397,50),(455,16),(514,43),(590,27),(640,60),(675,29),(423,91),(553,84),(496,-10)];
            var pts=path.Select(a=>P(a.x,a.t)).ToArray();
            for(int i=1;i<11;i++)d.AddLine(pts[i<8?i-1:i==8?2:i==9?4:3],pts[i],Ink(0xbea0fc,i==1||i>=6?.12f:.27f),scale);
            for(int i=1;i<=7;i++)d.AddCircleFilled(pts[i],2*scale,Ink(Violet,i<6?.68f:.2f));
            for(int i=0;i<60;i++)d.AddCircleFilled(P(250+i*137%430,i*i*3%79),.7f*scale,Ink(White,.32f));
        }
        finally {ImGui.PopClipRect();}
    }
    private float Header()
    {
        float y=56,h=Narrow?96:Medium?68:76,x=Medium?21:29,cy=y+(Narrow?30:h/2);
        Box(12,y,width-24,h,0x241f3b,7,0x40375c);
        Sky(width-24,y,h);
        if(!Medium)
        {
            float cx=x+25;
            var d=ImGui.GetWindowDrawList();
            d.AddCircle(At(cx,cy),21*scale,Ink(Violet),48);
            d.AddCircle(At(cx,cy),17*scale,Ink(Violet,.4f),48);
            for(int i=0;i<4;i++)
            {
                float dx=MathF.Cos(i*MathF.PI/4)*21,dy=MathF.Sin(i*MathF.PI/4)*21;
                Stroke(cx-dx,cy-dy,cx+dx,cy+dy,Violet,1,.48f);
            }
            Star(cx,cy,24);
            d.AddQuadFilled(At(cx,cy-9),At(cx+6,cy),At(cx,cy+9),At(cx-6,cy),Ink(0xac86fb));
            x+=64;
        }
        int font=Narrow?17:21;
        float titleRoom=Math.Clamp(width-x-(Narrow?214:Medium?350:435),76,330);
        Label(x,cy-9,chosen.Name,White,font,titleRoom,true);
        float tag=x+Math.Min(titleRoom,Length(chosen.Name,font))+10;
        string status=preset?"Vorlage":editing?"Entwurf":"Aktiv";
        float tw=Length(status,11)+16;
        Box(tag,cy-18,tw,19,0x1f363a,9,0x315054);
        Label(tag,cy-9,status,Good,11,tw,false,.5f);
        Label(x,cy+14,$"{jobs.Count} Instanzen · {Total} Phasen"+(Medium?"":$" · {Steps} Steps"),0xc3bbdc,12);
        float end=width-(Medium?21:29),by=Narrow?y+h-38:cy-14.5f;
        if(!editing)
        {
            float w=Narrow?124:Math.Clamp(width*.21f,148,240),tx=end-w-(Narrow?0:Medium?105:112);
            int a=jobs.Sum(j=>j.Count),b=Total;
            Label(tx,cy-6,$"{a} / {b} Phasen",Dim,12);
            Label(tx,cy-6,Percent(a,b)+" %",Warn,13,w,true,1);
            Track(tx,cy+8,w,6,a,b);
            if(Button("Bearbeiten",Narrow?x:end-86,by,86,Accent))Edit(preset);
        }
        else
        {
            float start=Narrow?x:end-196;
            if(Button("Abbrechen",start,by,86,Soft))Finish(false);
            if(Button("Übernehmen",start+94,by,102,Accent))Finish(true);
        }
        return y+h;
    }
    private float Tools(float y)
    {
        bool wrap=width<(materials?590:486);
        float th=Narrow?29:45,h=wrap?74:Narrow?40:46;
        Box(12,y+h-1,width-24,1,Edge);
        if(editing)Label(12,y+h/2, preset?"Vorlageneditor":"Projekteditor",Violet,13,160,true);
        else
        {
            if(Tab("Fortschritt",12,y+(Narrow?4:0),Narrow?80:89,th,!materials)){materials=false;query="";resetScroll=true;}
            if(Tab("Materialien",Narrow?96:101,y+(Narrow?4:0),Narrow?84:92,th,materials)){materials=true;query="";resetScroll=true;}
        }
        float top=y+(wrap?38:(h-29)/2);
        float right=width-12;
        if(materials)
        {
            if(Button(missing?"Alle zeigen":"Nur fehlende",right-107,top,107,0,29,Violet))missing=!missing;
            right-=107;
            string[] sort=["Name","Fehlmenge ↓"];
            if(Select("order",right-118,top,118,sort[order],sort,ref order))resetScroll=true;
            right-=125;
        }
        else
        {
            float w=Narrow?132:150;
            int pick=-1;
            string[] options=editing
                ? ["Alle Phasen öffnen","Alles schließen","Erledigte schließen","+ Instanz","+ Phase · "+Job.Name]
                : ["Alle Phasen öffnen","Alles schließen","Erledigte schließen"];
            if(Select("fold",right-w,top,w,"Ansicht",options,ref pick))
            {
                if(pick>2)
                {
                    Target(Job,Job,0,pick==3?"instance":"phase");
                    name=note="";
                }
                else foreach(var j in layout==0?new[]{Job}:jobs.ToArray())
                {
                    if(layout!=0 && pick!=2)j.Open=pick==0;
                    foreach(var p in j.Rows)
                    {
                        if(pick!=2||p.Complete)p.Open=pick==0;
                        if(pick==1)foreach(var step in p.Rows)step.Open=false;
                    }
                }
            }
            right-=w+7;
        }
        float field=Math.Min(Math.Clamp(width*.22f,120,260),right-(wrap?12:editing?142:190));
        Move(right-field,top);ImGui.SetNextItemWidth(field*scale);
        if(ImGui.InputTextWithHint("##find",materials?"Material suchen":"Phase oder Step suchen",ref query,100))resetScroll=true;
        return y+h+(Narrow?4:9);
    }
}
