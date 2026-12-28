using Dalamud.Bindings.ImGui;

namespace ProjectTrackerUiLab;

internal sealed partial class Mix
{
    private sealed class Shelf(string name,bool template=false,bool folder=false,Shelf? parent=null)
    {
        public readonly int Key=nextKey++;
        private static int nextKey;
        public string Name=name;
        public readonly bool Template=template,Folder=folder;
        public Shelf? Parent=parent;
        public bool Expanded=true;
    }
    private readonly List<Shelf> shelves=[];
    private Shelf chosen=null!;
    private Shelf? moving,renaming;
    private bool libraryOpen,focusLibrary,focusBoard,templates,keepOpen,builtin;
    private string rename="";
    public Mix()=>ResetLibrary();

    private void ResetLibrary()
    {
        moving=renaming=null;
        keepOpen=builtin=templates=libraryOpen=false;
        shelves.Clear();
        foreach(bool t in new[]{false,true})
        {
            var relic=new Shelf("Reliktwaffen",t,true);
            var workshop=new Shelf("Werkstatt",t,true){Expanded=false};
            var zodiac=new Shelf("Zodiac Relic",t,false,relic);
            if(!t)chosen=zodiac;
            shelves.AddRange([relic,zodiac,new("Anima",t,false,relic),new("Eureka · Materialvorbereitung für mehrere Waffen",t,false,relic),
                workshop,new("Luftschiff",t,false,workshop),new("Tauchboot",t,false,workshop),new("Handwerk",t,true),
                new("Gartenbau",t),new("Freischaltungen",t)]);
            for(int i=1;i<=16;i++)shelves.Add(new($"Sammelliste {i:00}",t));
        }
    }

    private void ShowLibrary(bool t)
    {
        libraryOpen=focusLibrary=true;
        templates=t;
        builtin=false;
        moving=null;
    }

    private void DrawLibrary()
    {
        if(focusLibrary){ImGui.SetNextWindowFocus();ImGui.SetNextWindowCollapsed(false);focusLibrary=false;}
        ImGui.SetNextWindowSize(Size(320,530),ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowSizeConstraints(Size(236,245),Size(1200,1800));
        bool draw=ImGui.Begin("Bibliothek###MixLibrary",ref libraryOpen,ImGuiWindowFlags.NoSavedSettings);
        try
        {
            if(!draw)return;
            if(!ImGui.IsMouseDown(ImGuiMouseButton.Left) && !ImGui.IsMouseReleased(ImGuiMouseButton.Left))moving=null;
            origin=ImGui.GetCursorScreenPos();
            width=ImGui.GetContentRegionAvail().X/scale;
            height=ImGui.GetContentRegionAvail().Y/scale;
            float w=width-20,y=40;
            if(Tab("Projekte",10,2,w/2,32,!templates))ShowLibrary(false);
            if(Tab("Vorlagen",10+w/2,2,w/2,32,templates))ShowLibrary(true);
            if(templates)
            {
                if(Tab("Eigene",10,y,w/2,28,!builtin))builtin=false;
                if(Tab("Integriert",10+w/2,y,w/2,28,builtin))builtin=true;
                y+=34;
            }
            if(!builtin)
            {
                void Add(bool folder)
                {
                    var item=new Shelf(folder?"Neuer Ordner":templates?"Neue Vorlage":"Neues Projekt",templates,folder);
                    shelves.Insert(0,item);
                    renaming=item;rename=item.Name;
                }
                if(Button(templates?"+ Vorlage":"+ Projekt",10,y,w/2-3,Soft,26,Violet))Add(false);
                if(Button("+ Ordner",13+w/2,y,w/2-3,Soft,26))Add(true);
                y+=33;
            }
            if(renaming!=null && renaming.Template==templates && !builtin)
            {
                Move(10,y);ImGui.SetNextItemWidth((w-61)*scale);
                if(ImGui.InputText("##rename",ref rename,90,ImGuiInputTextFlags.EnterReturnsTrue) ||
                    Button("OK",width-65,y,55,Accent,28))
                {
                    if(!string.IsNullOrWhiteSpace(rename))renaming.Name=rename;
                    renaming=null;
                }
                y+=34;
            }
            Box(10,y,w,1,Edge);
            if(builtin)Label(10,y+22,"Keine integrierten Vorlagen",Dim,12,w);
            else Area(templates?"templates":"projects",8,y+5,width-16,height-y-46,PaintTree);
            Box(10,height-36,w,1,Edge);
            if(Hit("keep",10,height-34,w,32,out var hover))keepOpen=!keepOpen;
            Tick(11,height-18,keepOpen);
            Label(36,height-18,"Bibliothek offen lassen",hover?White:Dim,13,w-26);
            if(!ImGui.IsMouseDown(ImGuiMouseButton.Left))moving=null;
        }
        finally {ImGui.End();}
    }

    private void PaintTree(float w)
    {
        var entries=shelves.Where(x=>x.Template==templates).ToArray();
        var children=entries.ToLookup(x=>x.Parent);
        float y=0;
        void Row(Shelf? item)
        {
            bool folder=item?.Folder==true,root=item==null,active=chosen==item;
            int count=folder?children[item].Count():0;
            float h=folder?31:27,indent=item?.Parent!=null?29:9;
            ImGui.PushID(item?.Key??-1);
            try
            {
                bool clicked=Hit("entry",0,y,w,h,out var hover);
                bool dragHover=moving!=null && moving!=item && ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenBlockedByActiveItem)
                    && (!moving.Folder || folder);
                if(!root && ImGui.IsItemActive() && ImGui.IsMouseDragging(ImGuiMouseButton.Left))moving=item;
                if(active||hover||folder||root||dragHover)
                    Box(0,y,w,h-1,active?0x34294f:hover||dragHover?Hover:0x1e2032,4);
                if(active)Box(0,y,3,h-1,Violet,2);
                float cy=y+h/2;
                if(folder)
                {
                    Chevron(7,cy,item!.Expanded);
                    Label(w-37,cy,count.ToString(),Dim,12,28,false,1);
                    indent=26;
                }
                if(item?.Parent!=null)Stroke(13,y,13,y+h,0x413953);
                string title=item?.Name??"Ohne Ordner";
                float room=w-indent-(folder?42:9);
                Label(indent,cy,title,folder||root?Violet:active||hover?White:0xd6d7e7,root?12:13,room,active||folder);
                if(hover && moving==null && Length(title)>room)ImGui.SetTooltip(title);
                if(dragHover && moving is {} source)
                {
                    bool after=ImGui.GetMousePos().Y>At(0,cy).Y;
                    bool into=!source.Folder && (folder||root);
                    float line=after?y+h-2:y;
                    if(into)Box(0,y,3,h-1,Violet);
                    else Stroke(0,line,w,line,Violet,2);
                    if(ImGui.IsMouseReleased(ImGuiMouseButton.Left))
                    {
                        if(into)
                        {
                            source.Parent=item;
                            if(item!=null)item.Expanded=true;
                        }
                        else
                        {
                            source.Parent=item!.Parent;
                            shelves.Remove(source);
                            shelves.Insert(shelves.IndexOf(item)+(after?1:0),source);
                        }
                        moving=null;
                    }
                }
                if(clicked && moving==null && item!=null)
                {
                    if(folder)item.Expanded=!item.Expanded;
                    else if(editing){Open("leave");Visible=focusBoard=true;}
                    else
                    {
                        chosen=item;preset=templates;materials=false;query="";resetScroll=true;
                        Visible=focusBoard=true;
                        libraryOpen=keepOpen;
                    }
                }
                if(item!=null && ImGui.BeginPopupContextItem("menu"))
                {
                    try
                    {
                        if(ImGui.MenuItem("Umbenennen")){renaming=item;rename=item.Name;}
                        if(folder)
                        {
                            if(ImGui.MenuItem("Ordner entfernen"))
                            {
                                foreach(var child in entries.Where(x=>x.Parent==item))child.Parent=null;
                                shelves.Remove(item);
                            }
                        }
                        else if(ImGui.BeginMenu("Verschieben"))
                        {
                            try
                            {
                                if(ImGui.MenuItem("Ohne Ordner"))item.Parent=null;
                                foreach(var f in entries.Where(x=>x.Folder))
                                    if(ImGui.MenuItem(f.Name+"##"+shelves.IndexOf(f))){item.Parent=f;f.Expanded=true;}
                            }
                            finally {ImGui.EndMenu();}
                        }
                    }
                    finally {ImGui.EndPopup();}
                }
            }
            finally {ImGui.PopID();}
            y+=h;
        }
        foreach(var f in entries.Where(x=>x.Folder))
        {
            Row(f);
            if(f.Expanded)foreach(var entry in children[f])Row(entry);
        }
        Row(null);
        foreach(var entry in children[null].Where(x=>!x.Folder))Row(entry);
        Move(0,y);ImGui.Dummy(Size(1,1));
        if(moving!=null)ImGui.SetTooltip(moving.Name);
    }
}
