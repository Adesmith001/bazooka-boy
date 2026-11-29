using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace BlastPuzzle
{
    public class GameUI:MonoBehaviour
    {
        Game Game;
        Canvas Canvas;
        RectTransform View,Modal;
        Font Font;
        Text Level,Title,Enemies,Hint,Kill,CoinLabel;
        Sprite Rounded;
        Image[] Ammo=new Image[3];
        float FeedbackUntil;
        public void Initialize(Game game)
        {
            Game=game;Font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var pixels=new Color[64*64];
            for(int y=0;y<64;y++)for(int x=0;x<64;x++)
            {
                float dx=Mathf.Max(12-x,0,x-51),dy=Mathf.Max(12-y,0,y-51);
                pixels[y*64+x]=new Color(1,1,1,Mathf.Clamp01(12.5f-Mathf.Sqrt(dx*dx+dy*dy)));
            }
            var texture=new Texture2D(64,64,TextureFormat.RGBA32,false);texture.SetPixels(pixels);texture.Apply();
            Rounded=Sprite.Create(texture,new Rect(0,0,64,64),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(12,12,12,12));
            var canvas=new GameObject("Portrait HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            Canvas=canvas.GetComponent<Canvas>();Canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.GetComponent<CanvasScaler>().uiScaleMode=CanvasScaler.ScaleMode.ConstantPixelSize;
            View=Rect("Game viewport",canvas.transform,new Rect(0,0,540,960));
            View.anchorMin=View.anchorMax=new Vector2(.5f,.5f);View.pivot=new Vector2(.5f,.5f);View.anchoredPosition=Vector2.zero;
            if(!FindFirstObjectByType<EventSystem>())new GameObject("Input events",typeof(EventSystem),typeof(StandaloneInputModule));
            Button("RETRY",new Rect(20,35,65,45),()=>Game.LoadLevel(Game.Index),View);
            Button("OPTIONS",new Rect(445,35,75,45),Options,View);
            Button("LEVELS",new Rect(20,190,92,36),Levels,View);
            Level=Label("",new Rect(160,34,220,46),31,View);
            Title=Label("",new Rect(20,139,330,28),15,View,TextAnchor.MiddleLeft);
            Enemies=Label("",new Rect(365,139,155,28),15,View);
            CoinLabel=Label("",new Rect(365,96,155,28),17,View);
            Hint=Label("",new Rect(30,332,480,80),23,View);
            Kill=Label("",new Rect(30,242,480,50),27,View);
            Image(new Rect(194,83,152,47),new Color(.14f,.47f,.67f,.32f),View);
            for(int i=0;i<3;i++)
            {
                Ammo[i]=Image(new Rect(217+i*44,93,16,28),Color.gray,View);
                Ammo[i].rectTransform.localRotation=Quaternion.Euler(0,0,-22);
            }
            Label("BLAST PUZZLE",new Rect(20,904,500,24),15,View).color=Visuals.Hex("8b612e");
            Label("Drag to aim / Release to fire",new Rect(20,930,500,20),13,View).color=Visuals.Hex("8b612e");
        }
        RectTransform Rect(string name,Transform parent,Rect bounds)
        {
            var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();rect.SetParent(parent,false);
            rect.anchorMin=rect.anchorMax=new Vector2(0,1);rect.pivot=new Vector2(0,1);
            rect.anchoredPosition=new Vector2(bounds.x,-bounds.y);rect.sizeDelta=bounds.size;return rect;
        }
        Text Label(string value,Rect bounds,int size,Transform parent,TextAnchor alignment=TextAnchor.MiddleCenter)
        {
            var rect=Rect(value,parent,bounds);var text=rect.gameObject.AddComponent<Text>();
            text.text=value;text.font=Font;text.fontSize=size;text.fontStyle=FontStyle.Bold;text.color=Color.white;
            text.alignment=alignment;text.raycastTarget=false;
            var outline=text.gameObject.AddComponent<Outline>();outline.effectColor=Visuals.Hex("263647");outline.effectDistance=new Vector2(1.3f,-1.3f);
            return text;
        }
        Image Image(Rect bounds,Color color,Transform parent)
        {
            var rect=Rect("Panel",parent,bounds);var image=rect.gameObject.AddComponent<Image>();image.color=color;image.sprite=Rounded;image.type=UnityEngine.UI.Image.Type.Sliced;image.raycastTarget=false;return image;
        }
        UnityEngine.UI.Button Button(string value,Rect bounds,UnityEngine.Events.UnityAction action,Transform parent,bool green=false)
        {
            var image=Image(bounds,Visuals.Hex(green?"75d953":"f5f5e9"),parent);image.raycastTarget=true;
            var button=image.gameObject.AddComponent<Button>();button.targetGraphic=image;button.onClick.AddListener(action);
            var text=Label(value,new Rect(0,0,bounds.width,bounds.height),bounds.height<50?13:24,image.transform);
            text.color=Visuals.Hex("263647");Destroy(text.GetComponent<Outline>());
            return button;
        }
        RectTransform Panel(string title)
        {
            Close();Game.Pause(true);
            Modal=Rect("Modal",View,new Rect(0,0,540,960));
            Image(new Rect(0,0,540,960),new Color(.06f,.16f,.26f,.4f),Modal).raycastTarget=true;
            Image(new Rect(48,270,444,420),Visuals.Hex("e9f2ed"),Modal);
            Label(title,new Rect(60,300,420,55),36,Modal);return Modal;
        }
        public void Refresh()
        {
            if(Game.Levels==null||Game.Levels.Length==0)return;
            Canvas.scaleFactor=Mathf.Min(Screen.width/540f,Screen.height/960f);
            Level.text="Lvl "+(Game.Index+1);
            Title.text=(Game.Index+1).ToString("00")+" / "+Game.Levels[Game.Index].name;
            Enemies.text=Game.EnemyCount+" ENEMIES";
            CoinLabel.text=Game.Coins+" COINS";
            Hint.text=Game.Shots==Game.Levels[Game.Index].shots?Game.Levels[Game.Index].hint:"";
            for(int i=0;i<Ammo.Length;i++)Ammo[i].color=Visuals.Hex(i<Game.Shots?"484e55":"d9e9f9");
            if(Time.unscaledTime>FeedbackUntil)Kill.text="";
        }
        public void Feedback(string value) {Kill.text=value;FeedbackUntil=Time.unscaledTime+2;}
        public void Close() {if(Modal)Destroy(Modal.gameObject);Modal=null;Game.Pause(false);}
        public void Options()
        {
            if(Game.State!="playing")return;
            var panel=Panel("OPTIONS");
            Button("SOUND: "+(Game.Sound?"ON":"OFF"),new Rect(95,382,350,58),()=>{Game.Sound=!Game.Sound;Game.Save();Options();},panel);
            Button("HAPTICS: "+(Game.Haptics?"ON":"OFF"),new Rect(95,462,350,58),()=>{Game.Haptics=!Game.Haptics;Game.Save();Options();},panel);
            Button("BACK TO GAME",new Rect(95,568,350,64),Close,panel,true);
        }
        public void Levels()
        {
            ShowChapter(Game.Index/20);
        }
        void ShowChapter(int chapter)
        {
            var panel=Panel("LEVELS");
            int count=Mathf.CeilToInt(Game.Levels.Length/20f);
            Label("CHAPTER "+(chapter+1)+" / "+count,new Rect(70,351,400,25),16,panel);
            for(int offset=0;offset<20&&chapter*20+offset<Game.Levels.Length;offset++)
            {
                int index=chapter*20+offset;
                Button((index+1).ToString(),new Rect(87+offset%5*76,385+offset/5*57,58,48),()=>Game.LoadLevel(index),panel,PlayerPrefs.HasKey(Game.ScoreKey(index)));
            }
            Button("PREV",new Rect(85,634,100,36),()=>ShowChapter(chapter-1),panel).interactable=chapter>0;
            Button("BACK",new Rect(210,634,120,36),()=>{if(Game.State=="playing")Close();else Result();},panel);
            Button("NEXT",new Rect(355,634,100,36),()=>ShowChapter(chapter+1),panel).interactable=chapter+1<count;
        }
        public void Result()
        {
            bool complete=Game.State=="won"&&Game.Index==Game.Levels.Length-1;
            var panel=Panel(complete?"CAMPAIGN CLEAR!":Game.State=="won"?"LEVEL CLEAR!":"TRY AGAIN");
            // Keep the aftermath moving behind the result panel.
            Game.Pause(false);
            Label(complete?Game.Levels.Length+" puzzles. Great shooting.":Game.State=="won"?"Nice shot. Big consequences.":"Every rocket counts.",new Rect(60,380,420,40),20,panel);
            Label((Game.Levels[Game.Index].shots-Game.Shots)+" / "+Game.Levels[Game.Index].shots+" rockets used | "+Game.Coins+" coins",new Rect(70,438,400,35),19,panel);
            Button(complete?"REPLAY CAMPAIGN":Game.State=="won"?"NEXT LEVEL":"PLAY AGAIN",new Rect(95,506,350,64),()=>Game.LoadLevel(Game.Index+(Game.State=="won"?1:0)),panel,true);
            Button("RETRY LEVEL",new Rect(95,592,350,54),()=>Game.LoadLevel(Game.Index),panel);
        }
    }
}
