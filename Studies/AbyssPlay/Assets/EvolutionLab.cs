using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace AlienPet.Abyss
{
    // Test-only selectors sit over the portrait, outside the active Slime HUD.
    internal sealed class EvolutionLab : IDisposable
    {
        readonly Canvas canvas;
        readonly RectTransform page;
        readonly LabCard panel;
        readonly SpecimenLens view;
        readonly SpecimenSet brood;
        readonly Font font;
        readonly Action enter;
        readonly Text pet, stage, name, course, care, hint, mixLabel, mix;
        readonly Text[] scores=new Text[4], stats=new Text[4];
        static readonly string[] Track={"Power","Agility","Art","Stamina"};
        static readonly Color White=new Color32(240,248,244,255), Mint=new Color32(114,232,203,255),
            Ink=new Color32(10,30,39,255), Mist=new Color32(152,187,195,255),
            Navy=new Color32(20,47,57,255), Gold=new Color32(253,202,124,255);
        static readonly Color[] Accents={ new Color32(255,142,118,255), Mint, new Color32(205,163,255,255),Gold };
        Rect safe;
        float unit,spin,grab,theta;
        bool rotating;
        Lineage shown;

        public EvolutionLab(SpecimenSet set,SpecimenLens lens,Action play){
            enter=play;brood=set;view=lens;
            canvas=new GameObject("COghe evolution viewer",typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=180;
            var bg=New<Image>(canvas.transform,"Sea",0,0,0,0);
            var screen=bg.rectTransform;
            screen.anchorMin=Vector2.zero;screen.anchorMax=Vector2.one;
            bg.color=new Color32(9,24,35,255);
            page=new GameObject("Page",typeof(RectTransform)).GetComponent<RectTransform>();
            page.SetParent(canvas.transform,false);
            page.anchorMin=page.anchorMax=page.pivot=Vector2.zero;
            page.sizeDelta=new Vector2(360,640);
            var photo=New<RawImage>(page,"Live portrait",180,393,338,338);
            photo.texture=view.surface;
            panel=New<LabCard>(page,"Layout",180,320,360,640);
            panel.owner=this;
            font=Resources.Load<Font>("COgheUI/ManropeBold");
            if(!font)font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Text Caption(string value,float x,float y,int size,Color color,TextAnchor align=TextAnchor.MiddleCenter){
                var title=New<Text>(page,value,x,y,0,0);
                title.alignment=align;title.font=font;title.fontSize=size;title.color=color;
                title.horizontalOverflow=HorizontalWrapMode.Overflow;
                title.verticalOverflow=VerticalWrapMode.Overflow;
                title.text=value;
                return title;
            }
            Caption("COghe",20,609,21,White,TextAnchor.MiddleLeft);
            Caption("E V O L U T I O N    L A B",21,586,8,Mint,TextAnchor.MiddleLeft);
            pet=Caption("",256,603,13,White);
            name=Caption("",180,552,22,White);
            hint=Caption("",180,238,10,Mist);
            stage=Caption("",180,211,15,Gold);
            for(int i=0;i<4;i++){
                float x=56+i*83;
                scores[i]=Caption("",x,166,13,Accents[i]);
                stats[i]=Caption(Track[i],x,149,10,Mist);
            }
            Caption("TRAINING",31,115,8,Mist,TextAnchor.MiddleLeft);
            mixLabel=Caption("MIX",146,115,8,Mist,TextAnchor.MiddleLeft);
            Caption("CARE",235,115,8,Mist,TextAnchor.MiddleLeft);
            course=Caption("",31,96,12,White,TextAnchor.MiddleLeft);
            mix=Caption("",146,96,12,White,TextAnchor.MiddleLeft);
            care=Caption("",235,96,12,White,TextAnchor.MiddleLeft);
            Caption("Play with COghe",180,43,16,Ink);
            Layout();
        }
        static T New<T>(Transform parent,string label,float x,float y,float w,float h) where T:Graphic {
            var g=new GameObject(label,typeof(RectTransform),typeof(CanvasRenderer)).AddComponent<T>();
            var r=g.rectTransform;
            r.SetParent(parent,false);
            r.anchorMin=r.anchorMax=Vector2.zero;
            r.anchoredPosition=new Vector2(x,y);
            r.sizeDelta=new Vector2(w,h);
            g.raycastTarget=false;
            return g;
        }
        void Layout(){
            safe=Screen.safeArea;
            canvas.scaleFactor=unit=Max(.01f,Min(safe.width/360,safe.height/640));
            page.anchoredPosition=safe.center/unit-page.sizeDelta*.5f;
        }
        public void Open(bool open){
            canvas.gameObject.SetActive(open);
            view.lens.enabled=open;
            rotating=false;
            if(open){Layout();Refresh();}
        }
        public void Change(int number=0,int stageBy=0,int courseBy=0,int careBy=0){
            brood.Number=(brood.Number+1000000+number)%1000000;
            brood.Stage=(brood.Stage+10+stageBy)%10;
            brood.Course=(brood.Course+StudyHistory.Courses.Length+courseBy)%StudyHistory.Courses.Length;
            brood.Care=(brood.Care+StudyHistory.Habits.Length+careBy)%StudyHistory.Habits.Length;
            if(courseBy!=0)brood.ClearPractice();
            brood.Apply();
            Refresh();
        }
        public void Practice(int i){
            brood.Practice(i);
            Refresh();
        }
        public void ChangeMix(int direction=1){
            if(!brood.CanMix)return;
            brood.Mix=(brood.Mix+4+direction)%4;
            brood.Apply();
            Refresh();
        }
        void Refresh(){
            if(shown==brood.Pet)return;
            shown=brood.Pet;
            name.text=brood.Name;
            pet.text="Pet "+(brood.Number+1).ToString("000");
            stage.text="E"+brood.Stage;
            course.text=StudyHistory.Courses[brood.Course];
            care.text=StudyHistory.Habits[brood.Care];
            hint.text=shown.Stage==0?"Drag to turn   /   Move to E1 to train":"Drag to turn   /   Tap a stat to add 10 wins";
            mixLabel.enabled=mix.enabled=brood.CanMix;
            if(brood.CanMix){
                // A short first period and manual practice both change the
                // actual percentage. Display the same share the artist sees.
                mix.color=Accents[brood.Course];
                mix.text=((shown.Weights[brood.Course]+50)/100)+"%";
                if(brood.Modified)course.text+=" +";
            }else if(brood.Modified)course.text="Custom training";
            for(int i=0;i<4;i++)stats[i].text=Track[i]+(shown.Stage>0?"  +":"");
            var totals=shown.Total;
            for(int i=0;i<4;i++)scores[i].text=totals[i].ToString();
            panel.SetVerticesDirty();
        }

        public void Tick(){
            if(safe!=Screen.safeArea)Layout();
            var p=Pointer.current;
            if(p==null)return;
            var at=(p.position.ReadValue()-safe.center)/unit+new Vector2(180,320);
            if(p.press.wasPressedThisFrame && at.x>0 && at.x<360){
                if(at.y>=579 && at.y<=630 && at.x>=169)Change(number:at.x<245?-1:1);
                else if(at.y>=187&&at.y<235)Change(stageBy:at.x<180?-1:1);
                else if(at.y>=134 && at.y<183 && at.x>=14 && at.x<346)Practice((int)((at.x-14)/83));
                else if(at.y>=78&&at.y<130){
                    if(brood.CanMix && at.x>=131 && at.x<215)ChangeMix();
                    else if(at.x<215)Change(courseBy:1);
                    else Change(careBy:1);
                }
                else if(at.y>=17&&at.y<68 && at.x>16 && at.x<344)enter();
                else if(at.y>=235&&at.y<570){rotating=true;grab=at.x;theta=spin;}
            }
            if(!p.press.isPressed)rotating=false;
            if(rotating)spin=theta+(at.x-grab)*.89f;
        }

        public void Aim(HybridSkin subject)=>view.Aim(subject,spin);
        public void Paint(VertexHelper vh){
            void Bar(float x,float y,float w,float h,float r,Color ink)=>
                HybridPanel.Rounded(vh,new Rect(x-w*.5f-180,y-h*.5f-320,w,h),r,ink,false);
            void Arrow(float x,float y,int sign,Color tint,float scale=1){
                for(int i=0;i<7;i++){
                    Bar(x+sign*(3-i)*scale,y+i*scale,2.3f*scale,2.3f*scale,1.15f*scale,tint);
                    if(i>0)Bar(x+sign*(3-i)*scale,y-i*scale,2.3f*scale,2.3f*scale,1.15f*scale,tint);
                }
            }
            Bar(257,604,166,39,19,Navy);
            Arrow(196,604,-1,Mint);Arrow(319,604,1,Mint);
            Arrow(33,211,-1,Gold);Arrow(327,211,1,Gold);
            for(int i=0;i<10;i++){
                float x=58+i*23+(i>=5?37:0);
                Bar(x,211,18,i==brood.Stage?5:3,1.5f,i==brood.Stage?Gold:i<brood.Stage?Mint:Navy);
            }
            for(int i=0;i<4;i++)Bar(56+i*83,158,78,42,10,new Color32(16,36,47,255));
            if(brood.CanMix){
                Bar(72,104,110,50,13,Navy);
                Arrow(113,104,1,Mint,.7f);
                Bar(173,104,80,50,13,Navy);
                for(int i=0;i<4;i++)Bar(172+i*6,115,4,4,2,i==brood.Mix?Accents[brood.Course]:Mist);
            }else Bar(115,104,196,50,13,Navy);
            Bar(281,104,124,50,13,Navy);
            Arrow(197,104,1,Mint,.7f);Arrow(328,104,1,Mint,.7f);
            Bar(180,43,326,48,16,Mint);
        }
        public void Dispose(){if(canvas)Object.Destroy(canvas.gameObject);}
    }
    internal sealed class LabCard : MaskableGraphic {
        internal EvolutionLab owner;
        protected override void OnPopulateMesh(VertexHelper vh){vh.Clear();owner?.Paint(vh);}
    }
}
