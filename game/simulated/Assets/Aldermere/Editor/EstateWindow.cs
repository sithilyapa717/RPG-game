using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Aldermere
{
    public sealed class EstateWindow : EditorWindow
    {
        [NonSerialized] public Estate World;
        [SerializeField] int elapsed, selected, speed=1, view;
        [SerializeField] bool running;
        double previous, fraction;
        Vector2 scroll;
        string search="", notice="";
        string[] threats, prices;
        static readonly int[] rates={6,60,600};
        static readonly string[] tabs={"Workshop","Residents","Field guide","Prices"};
        static readonly Color Gold=new Color(0.98f,0.79f,0.48f);
        static readonly Color Mint=new Color(0.48f,0.88f,0.77f);
        static readonly Color Ink=new Color(0.067f,0.105f,0.125f);

        [MenuItem("Aldermere/Live estate")]
        public static void Open()
        {
            var w=GetWindow<EstateWindow>();
            w.titleContent=new GUIContent("Aldermere  /  Live estate");
            w.minSize=new Vector2(540,465);
            w.Show();
        }
        public static string[] Data(string table) =>
            File.ReadAllLines(Path.Combine(Application.dataPath,"Aldermere","Data",table+".csv"));
        void OnEnable()
        {
            World=new Estate(Data("Residents"));
            World.Advance(elapsed);
            threats=Data("Threats");prices=Data("Prices");
            previous=EditorApplication.timeSinceStartup;
        }
        public void StartLive()
        {
            previous=EditorApplication.timeSinceStartup;
            running=true;
            Repaint();
        }
        void Update()
        {
            double now=EditorApplication.timeSinceStartup;
            if(World!=null && running && !EditorApplication.isPlayingOrWillChangePlaymode)
            {
                fraction+=(now-previous)*rates[speed]/60;
                int step=(int)fraction;
                if(step>0) {fraction-=step;Step(step);}
            }
            previous=now;
        }
        void Step(int minutes)
        {
            World.Advance(minutes);elapsed=World.Minute;
            if(elapsed==Estate.End) running=false;
            Repaint();
        }
        static void Line(string text,Color color,int size=13,bool strong=false)
        {
            var style=new GUIStyle(EditorStyles.label){fontSize=size,wordWrap=true,
                fontStyle=strong?FontStyle.Bold:FontStyle.Normal};
            style.normal.textColor=color;
            GUILayout.Label(text,style);
        }
        static void Space()=>GUILayout.Space(8);
        void OnGUI()
        {
            if(World==null) return;
            EditorGUI.DrawRect(new Rect(0,0,position.width,position.height),Ink);
            GUILayout.BeginArea(new Rect(16,12,position.width-32,position.height-24));
            GUILayout.BeginHorizontal();
            Line("ALDERMERE   /   418",Gold,17,true);
            Line(World.Clock,Mint,17,true);
            GUILayout.EndHorizontal();
            Line("16,000 residents     /     200 locations     /     8-day offline trial",Color.white);
            Space();
            using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                GUILayout.BeginHorizontal();
                using(new EditorGUI.DisabledScope(elapsed==Estate.End))
                {
                    if(GUILayout.Button(running?"Pause":"Run",GUILayout.Width(65))) running=!running;
                    speed=GUILayout.Toolbar(speed,new[]{"6x","60x","600x"},GUILayout.Width(155));
                    if(GUILayout.Button("+1 hour")) Step(60);
                    if(GUILayout.Button("+1 day")) Step(1440);
                }
                if(GUILayout.Button("Restart")) {elapsed=0; fraction=0; running=false; OnEnable();}
                GUILayout.EndHorizontal();
            }
            Space();
            Line($"Meals {World.Meals:N0}   Relief {World.ReliefMeals:N0}   Missed {World.Missed:N0}   Chats {World.Conversations:N0}",Mint);
            Space();
            int next=GUILayout.Toolbar(view,tabs,GUILayout.Height(26));
            if(next!=view){ view=next; scroll=Vector2.zero; }
            Space();
            scroll=GUILayout.BeginScrollView(scroll);
            if(view==0)
            {
                Line("Three Nails   /   Runa Pell",Gold,16,true);
                Line("SH17   •   "+World.Shield,Color.white,15);
                Line($"Carrier {World.Carrier}c     Deposit {World.Deposit}c     Shop {World.Shop}c     Free rivets {World.Rivets}",Mint);
                Space();
                for(int i=World.Ledger.Count-1;i>=0;i--) Line(World.Ledger[i],i==World.Ledger.Count-1?Gold:Color.white);
                Space();
                Line("Try +1 hour twice for negotiations. Advance three days, then an hour for collection.",new Color(.71f,.76f,.8f));
            }
            else if(view==1)
            {
                GUILayout.BeginHorizontal();
                search=GUILayout.TextField(search,EditorStyles.toolbarSearchField);
                if(GUILayout.Button("Find next",GUILayout.Width(80)))
                {
                    notice="No match";
                    for(int j=1;j<=World.People.Count;j++)
                    {
                        int k=(selected+j)%World.People.Count;
                        var r=World.People[k];
                        if((r.Name+" "+r.Id+" "+r.Role).IndexOf(search.Trim(),StringComparison.OrdinalIgnoreCase)<0)continue;
                        selected=k; notice="";break;
                    }
                }
                if(GUILayout.Button("Runa",GUILayout.Width(60))) {selected=World.People.IndexOf(World.Smith);notice="";}
                GUILayout.EndHorizontal();
                var p=World.People[selected];
                Line(p.Name+"    /    "+p.Id,Gold,16,true);
                Line($"{p.Age} years    {p.Role}    {p.Activity}    {notice}",Color.white);
                Line($"Purse {p.Coins}c    Hunger {p.Hunger}/100    Meals {p.Meals}    Contacts {p.Contacts}",Mint);
                Line("Household "+p.Home+"    •    Last contact: "+p.LastContact,Color.white);
                foreach(var id in new[]{p.Parent1,p.Parent2})
                    if(id.Length>0) Line("Parent   "+World.Index[id].Name+"   "+id,Mint);
                Space(); Line("Recent memories",Gold,14,true);
                foreach(var entry in p.Memories) Line(entry,Color.white);
            }
            else
            {
                var rows=view==2?threats:prices;
                Line(view==2?"Threats   /   opening health":"Market   /   copper",Gold,16,true);
                for(int i=1;i<rows.Length;i++){
                    var c=rows[i].Split(',');
                    Line(view==2?$"{c[0]}    {c[2]}    {c[1]}    /    {c[3]} {c[4]}":$"{c[1]}    /    {c[2]} copper",i%2==0?Mint:Color.white);
                }
            }
            GUILayout.EndScrollView();
            Line(elapsed==Estate.End?"Trial complete. Restart to replay.":running?"LIVE   /   Editor simulation":"PAUSED   /   Editor simulation",Mint,12,true);
            GUILayout.EndArea();
        }
    }
}
