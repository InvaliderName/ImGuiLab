using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using Dalamud.Plugin.Services;

namespace ProjectTrackerUiLab;

internal sealed partial class Mix
{

    private bool panel;
    private Entry? hovering;
    private long since;
    private bool Delayed(Entry row,bool over)
    {
        if(!over)
        {
            if(hovering==row)hovering=null;
            return false;
        }
        if(hovering!=row){hovering=row;since=Environment.TickCount64;}
        return Environment.TickCount64-since>=450;
    }
    private void Board(float x,float y,float w,float h)
    {
        if(materials)
        {
            Area("materials",x,y,w,h,Materials,false,resetScroll);
            resetScroll=false;
            return;
        }
        bool show=editing&&panel;
        if(show)
        {
            float side=Math.Min(310,w*.37f);
            if(w<730)side=w;
            Box(x+w-side,y,side,h,0x191c2b,5,Edge);
            Area("side",x+w-side+9,y+6,side-18,h-12,Side);
            if(w<730)return;
            w-=side+9;
        }
        if(layout==0)
        {
            float size=Medium?Math.Min(rail,width*.26f):Math.Min(rail,w*.4f);
            if(Narrow||w<610)
            {
                float strip=editing?63:66;
                Area("strip",x,y,w,strip,t=>Rail(t,true),true);
                y+=strip; h-=strip;
            }
            else
            {
                Area("instances",x,y,size,h,t=>Rail(t,false));
                float line=x+size;
                Hit("grip",line,y,9,h,out bool hot);
                bool down=ImGui.IsItemActive();
                Box(line+4,y,1,h,0x333344);
                if(hot||down)
                {
                    ImGui.SetMouseCursor(ImGuiMouseCursor.ResizeEw);
                    Box(line+2,y,5,h,0x70529b,2);
                    if(ImGui.IsMouseDoubleClicked(ImGuiMouseButton.Left))rail=222;
                    else if(down)rail=Math.Clamp((ImGui.GetMousePos().X-origin.X)/scale-x,145,Math.Min(360,w*.4f));
                }
                x+=size+15; w-=size+15;
            }
            Heading(Job,x,y,w-9,false);
            Area("phases",x,y+40,w,h-40,a=>DrawPhases(Job,0,0,a),false,resetScroll);
        }
        else Area("all",x,y,w,h,a=>
        {
            int cols=layout==2&&a>=880?2:1;
            float cell=(a-10*(cols-1))/cols;
            float[] cursors=[0,0];
            for(int i=0;i<jobs.Count;i++)
            {
                int col=i%cols;
                float left=col*(cell+10),top=cursors[col];
                ImGui.PushID(i);
                try
                {
                    var j=jobs[i];
                    Heading(j,left,top,cell,true);
                    top+=40;
                    if(j.Open||query.Trim().Length>0)top=DrawPhases(j,left,top,cell);
                    cursors[col]=top+8;
                }
                finally{ImGui.PopID();}
            }
            Move(0,cursors.Max());ImGui.Dummy(Size(1,1));
        },false,resetScroll);
        resetScroll=false;
    }
    private void Rail(float w,bool horizontal)
    {
        if(!horizontal)Label(11,15,"INSTANZEN · "+jobs.Count,0xbba8e6,11,w-16,true);
        float h=editing?54:57;
        for(int i=0;i<jobs.Count;i++)
        {
            var j=jobs[i];
            float x=horizontal?148*i:0,y=horizontal?0:30+i*h,b=horizontal?148:w;
            if(Hit("job"+i,x,y,b,h,out var hot))Choose(i);
            if(selected==i||hot)Box(x,y,b,h,selected==i?0x31294c:Hover,4);
            if(selected==i)Box(x,y,3,h,0xb89aff,1);
            float l=x+(Medium?9:14),r=x+b-12;
            Label(l,y+14,j.Name,White,Medium?12:13,r-l-(editing?0:26),true);
            Label(l,y+34,j.Note,Dim,12,r-l);
            if(hot && (Length(j.Name)>r-l-26||Length(j.Note,12)>r-l))ImGui.SetTooltip(j.Name+"\n"+j.Note);
            if(editing)continue;
            int a=j.Count,n=j.Rows.Count;
            Label(r-35,y+14,$"{a}/{n}",Tone(a,n),11,35,false,1);
            Track(l,y+47,r-l,3,a,n);
        }
    }

    private void Heading(Entry j,float x,float y,float w,bool collapse)
    {
        if(collapse)Box(x,y,w,39,0x141824,4);
        float r=x+w-12,l=x+12,cy=y+18;
        if(editing)
        {
            Badge(j,0,r-62,cy);
            r-=70;
        }
        else r-=Meter(r,cy,j.Count,j.Rows.Count,w-170)+10;
        if(collapse)
        {
            if(Hit("jobHeading",l,y,r-l,39,out _)){j.Open=!j.Open; selected=jobs.IndexOf(j);}
            if(editing&&ImGui.IsItemClicked(ImGuiMouseButton.Right))
            {
                Target(j,j,0,"phase");name="";
            }
            Chevron(l,cy,j.Open||query.Length>0);l+=19;
        }
        Label(l,cy,j.Name,White,16,r-l,true);
        l+=Length(j.Name,16)+9;
        Label(l,cy,j.Note,Dim,13,r-l);
    }
    private float DrawPhases(Entry j,float x,float y,float w)
    {
        string find=query.Trim();
        bool Match(string t)=>t.Contains(find,StringComparison.OrdinalIgnoreCase);
        bool any=false;
        for(int i=0;i<j.Rows.Count;i++)
        {
            var p=j.Rows[i];
            bool full=Match(p.Name+" "+p.Note);
            if(!full&&!p.Rows.Any(t=>Match(t.Name+" "+t.Note)))continue;
            any=true;
            ImGui.PushID(i);
            try
            {
                y+=5;
                DrawRow(p,j,0,x,y,w);
                y+=RowHeight+4;
                if(!p.Open&&find.Length==0)continue;
                y=Requirements(p,x,y,w,false);
                for(int k=0;k<p.Rows.Count;k++)
                {
                    var t=p.Rows[k];
                    if(!full&&!Match(t.Name+" "+t.Note))continue;
                    ImGui.PushID(k+1000);
                    try
                    {
                        y++;
                        DrawRow(t,p,k+1,x,y,w);
                        y+=RowHeight;
                        if(!t.Open)continue;
                        y=Requirements(t,x,y,w,true);
                    }
                    finally{ImGui.PopID();}
                }
            }
            finally{ImGui.PopID();}
        }
        if(!any){Label(x,y+24,"Keine passenden Einträge",Dim,13,w,false,.5f);y+=46;}
        Move(x,y);ImGui.Dummy(Size(1,1));
        return y;
    }
    internal ITextureProvider? Textures;
    private readonly Dictionary<uint,ISharedImmediateTexture?> icons=[];
    private void MaterialIcon(string title,float x,float cy)
    {
        // English item names and icon numbers from the local Lumina Item sheet.
        uint icon=title switch
        {
            "Silver Ingot"=>20810,"Alumina Salts"=>22610,"Battledance Materia III"=>20215,
            "Thavnairian Mist"=>20661,"Atma of the Lion"=>26029,"Alexandrite"=>21290,
            "Radz-at-Han Quenching Oil"=>22636,_=>0
        };
        if(icon!=0 && Textures!=null)
        {
            try
            {
                if(!icons.TryGetValue(icon,out var shared))
                    icons[icon]=shared=Textures.GetFromGameIcon(new GameIconLookup(icon));
                if(shared?.TryGetWrap(out var wrap,out _)==true)
                {
                    ImGui.GetWindowDrawList().AddImage(wrap.Handle,At(x,cy-9),At(x+18,cy+9));
                    return;
                }
            }
            catch(Exception) { icons[icon]=null; }
        }
        Star(x+9,cy,8);
    }

    private float Requirements(Entry row,float x,float y,float w,bool step)
    {
        float h=Math.Max(24,RowHeight-4);
        for(int i=0;i<row.Items.Count;i++)
        {
            var item=row.Items[i];
            float cy=y+h/2;
            float left=x+3+(step?(Narrow?10:Medium?16:30):10)+(editing?0:17+Gap);
            if(step)left+=Narrow?21:26;
            float right=x+w-(Medium?6:11);
            bool goal=item.Quality=="Stufe";
            ImGui.PushID(90000+i);
            try
            {
                Box(x,y,w,h,0x131724);
                if(editing)
                {
                    right-=40;
                    if(Button("•••",right,y,40,0,h))
                    {
                        Target(row,row,2,goal?"goal":"material");
                        index=i; name=item.Name; quantity=item.Qty;
                        quality=Math.Max(0,Array.IndexOf(Qualities,item.Quality));
                    }
                    right-=Gap;
                }
                if(!editing && item.Have is int have)
                    right-=Meter(right,cy,have,item.Qty,right-left-176)+Gap;
                else
                {
                    string amount=goal?"Stufe "+item.Qty:!editing && item.Name=="Radz-at-Han Quenching Oil"
                        ?"? / "+item.Qty:"× "+item.Qty;
                    float label=Length(amount)+2;
                    Label(right-label,cy,amount,White,13,label,true,1);
                    right-=label+Gap;
                }
                if(!goal)
                {
                    MaterialIcon(item.Name,left,cy);
                    left+=24;
                }
                float qualitySpace=goal?0:Length(item.Quality,12)+10;
                float room=right-left-qualitySpace;
                Label(left,cy,item.Name,White,13,room);
                if(!goal)Label(left+Math.Min(room,Length(item.Name))+8,cy,item.Quality,Dim,12);
                if(Length(item.Name)>room && ImGui.IsWindowHovered() &&
                    ImGui.IsMouseHoveringRect(At(left,y),At(right,y+h)))ImGui.SetTooltip(item.Name);
            }
            finally{ImGui.PopID();}
            y+=h+1;
        }
        return y;
    }
    private void DrawRow(Entry row,Entry owner,int number,float x,float y,float w)
    {
        bool phase=number==0;
        float h=RowHeight+(phase?4:0),cy=y+h/2;
        if(!ImGui.IsRectVisible(At(x,y),At(x+w,y+h)))return;
        bool hot=ImGui.IsWindowHovered()&&ImGui.IsMouseHoveringRect(At(x,y),At(x+w,y+h));
        Box(x,y,w,h,hot?0x2c2942:phase?0x24243a:0x181c2a,phase?4:0);
        if(phase)Box(x,y,3,h,0x9c7ee0,1);
        float l=x+3+(phase?10:Narrow?10:Medium?16:30),r=x+w-(Medium?6:11);
        if(!editing)
        {
            if(Hit("check",l,cy-8.5f,17,17,out _))
            {
                bool next=!row.Complete;
                row.Done=next;
                if(phase)foreach(var step in row.Rows)step.Done=next;
            }
            Tick(l,cy,row.Complete);l+=17+Gap;
            if(phase)r-=Meter(r,cy,row.Count,row.Rows.Count,w-188)+Gap;
            else {Label(r-63,cy,row.Done?"Erledigt":"Offen",row.Done?Good:Dim,12,63,false,1);r-=68;}
        }
        else
        {
            if(Button("•••",r-40,y+(h-26)/2,40,0,26))Target(row,owner,phase?1:2,"actions");
            r-=44+Gap;
            Badge(row,phase?1:2,r-62,cy);
            r-=62+Gap;
        }
        if(phase&&!Narrow&&r-l>205)
        {
            Label(r-62,cy,row.Rows.Count+(row.Rows.Count==1?" Step":" Steps"),Dim,12,62,false,1);
            r-=62+Gap;
        }
        if(Hit("toggle",l,y,r-l,h,out bool over))row.Open=!row.Open;
        Chevron(l,cy,row.Open||phase&&query.Trim().Length>0);
        l+=13+(Narrow?5:10);
        if(!phase)
        {
            Label(l,cy,number.ToString("00"),0xa397c2,11);
            l+=Narrow?21:26;
        }
        Label(l,cy,row.Name,over?0xdfcafa:White,13,r-l,phase);
        // Name and right-hand controls have priority. Notes only use remaining width.
        float start=l+Length(row.Name)+14;
        bool hasNote=!string.IsNullOrWhiteSpace(row.Note);
        bool clipped=hasNote && Length(row.Note,12)>r-start;
        if(hasNote && r-start>=20)Label(start,cy,row.Note,Dim,12,r-start);
        if(Delayed(row,over)&&(Length(row.Name)>r-l||hasNote&&(notes||clipped)))
        {
            ImGui.BeginTooltip();
            ImGui.PushTextWrapPos(270*scale);
            ImGui.TextUnformatted(row.Name+(hasNote?"\n"+row.Note:""));
            ImGui.PopTextWrapPos();ImGui.EndTooltip();
        }
    }
    private void Materials(float w)
    {
        Label(12,18,"Material",White,13,100,true);
        Label(w-106,18,"Fortschritt",Dim,12,94,false,1);
        float y=40;
        var list=Stock.Where(t=>t.Name.Contains(query,StringComparison.OrdinalIgnoreCase)&&(!missing||t.Stock<t.Need));
        if(order==1)list=list.OrderByDescending(t=>t.Need-t.Stock);
        foreach(var (title,have,need) in list)
        {
            float cy=y+RowHeight*.5f;
            Box(0,y,w,RowHeight,0x181c2a);
            MaterialIcon(title,12,cy);
            float end=w-11;
            if(have is int a)
            {
                float bar=(w-24)*.35f;
                end-=bar;
                Box(end,cy-9,bar,18,0x373850,4);
                Box(end,cy-9,bar*Percent(a,need)/100f,18,a==need?0x4c8382:0x90806b,4);
                Label(end,cy,Percent(a,need)+" %",White,13,bar,true,.5f);
                Label(end-90,cy,$"{a}/{need}",White,13,54,false,1);
                Label(end-35,cy,$" ({need-a})",Bad,13,35);
                end-=85;
            }
            else {Label(end-185,cy,"Bestand unbekannt · Bedarf "+need,Dim,12,185,false,1);end-=188;}
            Label(39,cy,title,White,13,end-42);
            Move(0,y);ImGui.Dummy(Size(w,RowHeight));if(ImGui.IsItemHovered())ImGui.SetTooltip(title);
            y+=RowHeight+1;
        }
        if(y==40)Label(0,65,"Keine passenden Materialien",Dim,13,w,false,.5f);
    }
}
