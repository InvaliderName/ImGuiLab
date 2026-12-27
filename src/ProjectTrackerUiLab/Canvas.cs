using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace ProjectTrackerUiLab;

internal sealed partial class Mix
{

    private const int White=0xf1f0fc,Dim=0xa6abc2,Violet=0xc8afff,Good=0x63d5b9,Warn=0xf1c779,
        Bad=0xf290a2,Bg=0x10131e,Edge=0x303346,Hover=0x302945,Soft=0x212438,Accent=0x6849a0;
    private float scale,width,height;
    private Vector2 origin;
    private bool Narrow=>width<=660;
    private bool Medium=>width<=850;
    private int Gap=>Narrow?5:Medium?7:10;
    private static Vector4 Color(int c,float a=1)=>new((c>>16)/255f,((c>>8)&255)/255f,(c&255)/255f,a);
    private static uint Ink(int c,float a=1)=>ImGui.GetColorU32(Color(c,a));
    private Vector2 Size(float w,float h)=>new(w*scale,h*scale);
    private Vector2 At(float x,float y)=>origin+Size(x,y);
    private void Move(float x,float y)=>ImGui.SetCursorScreenPos(At(x,y));
    private void Box(float x,float y,float w,float h,int c,float radius=0,int border=0)
    {
        if(w<=0||h<=0)return;
        var d=ImGui.GetWindowDrawList();
        d.AddRectFilled(At(x,y),At(x+w,y+h),Ink(c),radius*scale);
        if(border!=0)d.AddRect(At(x,y),At(x+w,y+h),Ink(border),radius*scale);
    }
    private void Stroke(float x,float y,float u,float v,int color,float weight=1,float alpha=1)
        =>ImGui.GetWindowDrawList().AddLine(At(x,y),At(u,v),Ink(color,alpha),scale*weight);
    private float Length(string text,float font=13)=>ImGui.CalcTextSize(text).X*font/ImGui.GetFontSize();
    private void Label(float x,float cy,string text,int color=White,float font=13,float max=2000,bool bold=false,float align=0)
    {
        if(max<3||text.Length==0)return;
        if(Length(text,font)>max)
        {
            int lo=0,hi=text.Length;
            while(lo<hi)
            {
                int m=(lo+hi+1)/2;
                if(Length(text[..m]+"...",font)<=max)lo=m;else hi=m-1;
            }
            if(lo>0&&char.IsHighSurrogate(text[lo-1]))lo--;
            if(lo==0)return;
            text=text[..lo]+"...";
        }
        if(align>0)x+=(max-Length(text,font))*align;
        var pos=At(x,cy-font/2);
        var d=ImGui.GetWindowDrawList();
        d.AddText(ImGui.GetFont(),font*scale,pos,Ink(color),text);
        if(bold)d.AddText(ImGui.GetFont(),font*scale,pos+Size(.52f,0),Ink(color),text);
    }
    private bool Hit(string id,float x,float y,float w,float h,out bool hot)
    {
        Move(x,y);
        bool click=ImGui.InvisibleButton("##"+id,Size(Math.Max(1,w),Math.Max(1,h)));
        hot=ImGui.IsItemHovered();
        if(hot)ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        return click;
    }
    private bool Button(string title,float x,float y,float w,int fill=0,float h=29,int color=White,float font=13)
    {
        bool click=Hit(title,x,y,w,h,out var hot);
        if(hot||fill!=0)Box(x,y,w,h,hot?(fill==Accent?0x8060b7:Hover):fill,5,fill==Accent?0x8866be:fill==Soft?0x37384f:0);
        Label(x,y+h/2,title,color,font,w,fill==Accent,.5f);
        return click;
    }
    private bool Tab(string title,float x,float y,float w,float h,bool active)
    {
        bool click=Hit(title,x,y,w,h,out var hot);
        if(hot)Box(x,y,w,h,Hover);
        if(active)
        {
            var a=Ink(0x302743,0); var b=Ink(0x302743);
            ImGui.GetWindowDrawList().AddRectFilledMultiColor(At(x,y),At(x+w,y+h),a,a,b,b);
            Box(x,y+h-2,w,2,0xb594ff);
        }
        Label(x,y+h/2,title,active?0xe3d6ff:hot?White:Dim,13,w,active,.5f);
        return click;
    }
    private void Tick(float x,float cy,bool on)
    {
        Box(x,cy-8.5f,17,17,on?Good:0x111520,4,on?Good:0x505168);
        if(!on)return;
        Stroke(x+4,cy,x+7,cy+3,0x102621,1.45f);
        Stroke(x+7,cy+3,x+13,cy-4,0x102621,1.45f);
    }
    private void Chevron(float x,float cy,bool down)
    {
        if(down){Stroke(x+2,cy-2,x+6,cy+2,Violet,1.25f);Stroke(x+6,cy+2,x+10,cy-2,Violet,1.25f);}
        else {Stroke(x+4,cy-4,x+8,cy,Violet,1.25f);Stroke(x+8,cy,x+4,cy+4,Violet,1.25f);}
    }
    private static int Tone(int a,int b)=>a==b&&b>0?Good:a>0?Warn:Bad;
    private static int Percent(int a,int b)=>b>0?(int)Math.Floor(100d*a/b+.5):0;
    private void Track(float x,float y,float w,float h,int a,int b)
    {
        Box(x,y,w,h,0x34374b,4);
        Box(x,y,w*Percent(a,b)/100f,h,Tone(a,b),4);
    }
    private float Meter(float right,float cy,int a,int b,float available)
    {
        float w=Narrow?80:Medium?132:Math.Clamp(width*.2f,148,236);
        if(available<w)w=80;
        if(w>94)Track(right-w,cy-2,w-94,4,a,b);
        Label(right-86,cy,$"{a} / {b} · {Percent(a,b)} %",Tone(a,b),12,86,false,1);
        return w;
    }
    private void Area(string id,float x,float y,float w,float h,Action<float> paint,bool horizontal=false,bool top=false)
    {
        var before=origin;
        Move(x,y);
        var flags=horizontal?ImGuiWindowFlags.HorizontalScrollbar:ImGuiWindowFlags.None;
        ImGui.PushStyleColor(ImGuiCol.ChildBg,Color(id is "instances" or "strip"?0x141824:Bg,id is "side" or "members"?0:1));
        bool visible=ImGui.BeginChild(id,Size(Math.Max(1,w),Math.Max(1,h)),false,flags);
        try
        {
            if(top)ImGui.SetScrollY(0);
            origin=ImGui.GetCursorScreenPos();
            if(visible)paint(Math.Max(1,ImGui.GetContentRegionAvail().X/scale));
        }
        finally { ImGui.EndChild(); ImGui.PopStyleColor(); origin=before; }
    }
    private bool Select(string id,float x,float y,float w,string caption,string[] options,ref int value)
    {
        Move(x,y); ImGui.SetNextItemWidth(w*scale);
        bool changed=false;
        if(ImGui.BeginCombo("##"+id,caption))
        {
            try
            {
                for(int i=0;i<options.Length;i++)
                {
                    if(ImGui.Selectable(options[i]+"##"+i,i==value)){value=i;changed=true;}
                    if(i==value)ImGui.SetItemDefaultFocus();
                }
            }
            finally { ImGui.EndCombo(); }
        }
        return changed;
    }
}
