using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace BlastPuzzle
{
    [DefaultExecutionOrder(100)]
    public class Game:MonoBehaviour
    {
        public const float Speed=6.8f;
        public LevelData[] Levels;
        public CampaignData Campaign;
        public int Index,Shots,Epoch;
        public Transform World;
        public Actor Player;
        public bool PlayerAlive=true,Aiming,Paused;
        public string State="playing";
        public float AimAngle=-.65f;
        public Vector2 AimDirection=>new Vector2(Mathf.Cos(AimAngle),Mathf.Sin(AimAngle));
        public Vector2 PlayerPosition=>Player?Player.Body.position:Vector2.zero;
        public PhysicsMaterial2D ContactMaterial;
        public int EnemyCount=>World?World.GetComponentsInChildren<Actor>().Count(a=>a.Kind=="enemy"&&!a.Dead):0;
        public bool HasRocket=>World&&World.GetComponentsInChildren<Actor>().Any(a=>a.Kind=="rocket"&&!a.Dead);
        public bool Sound=true,Haptics=true;
        public int Coins;
        public string SavePrefix="";
        public string ScoreKey(int index)=>SavePrefix+"best-"+index;
        Camera Camera;
        GameUI UI;
        Transform[] Dots;
        Vector2 DragStart;
        float ShotTime=10,QuietTime;
        int Kills;
        AudioSource Audio;
        AudioClip BlastSound;
        System.Random SimulationRandom;
        Scene LevelScene;
        PhysicsScene2D LevelPhysics;
        public void ResetSimulationRandom(int seed) {SimulationRandom=new System.Random(seed);}
        public float RandomRange(float min,float max)=>min+(float)SimulationRandom.NextDouble()*(max-min);
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void BlastReport(string json);
        [Serializable] class WebStatus {public int level,total,shots,enemies,chapter;public float playerX,playerY;public bool aiming,paused,playerAlive;public string state;}
        float NextWebReport;
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap()
        {
            if(!FindFirstObjectByType<Game>()) new GameObject("Blast Puzzle").AddComponent<Game>();
        }
        void Awake()
        {
            Application.runInBackground=true;
            Application.targetFrameRate=60;
#if UNITY_EDITOR
            if(UnityEditor.SessionState.GetBool("BlastPuzzle.Validate",false))SavePrefix="validation-";
#endif
            Levels=JsonUtility.FromJson<LevelCollection>(Resources.Load<TextAsset>("levels").text).levels;
            Campaign=JsonUtility.FromJson<CampaignData>(Resources.Load<TextAsset>("campaign").text);
            Physics2D.gravity=new Vector2(0,-3.2f);Time.fixedDeltaTime=1f/120;
            Physics2D.IgnoreLayerCollision(9,9);Physics2D.IgnoreLayerCollision(8,9);
            Physics2D.IgnoreLayerCollision(10,10);Physics2D.IgnoreLayerCollision(9,10);
            ContactMaterial=new PhysicsMaterial2D{friction=.8f,bounciness=.05f};
            Sound=PlayerPrefs.GetInt(SavePrefix+"sound",1)==1;Haptics=PlayerPrefs.GetInt(SavePrefix+"haptics",1)==1;Coins=PlayerPrefs.GetInt(SavePrefix+"coins",0);
            var cameraObject=new GameObject("Side camera"); Camera=cameraObject.AddComponent<Camera>();
            Camera.orthographic=true;Camera.orthographicSize=4.8f;Camera.transform.position=new Vector3(2.7f,-4.8f,-20);
            Camera.backgroundColor=Visuals.Hex("49aff6");Camera.clearFlags=CameraClearFlags.SolidColor;
            var sky=Visuals.Primitive(transform,PrimitiveType.Quad,new Vector3(2.7f,-4.8f,5),new Vector3(5.4f,9.6f,1),Color.white);
            sky.GetComponent<Renderer>().sharedMaterial=new Material(Resources.Load<Shader>("Sky"));
            Camera.gameObject.AddComponent<AudioListener>();
            var light=new GameObject("Sun").AddComponent<Light>();light.type=LightType.Directional;
            light.transform.rotation=Quaternion.Euler(35,-35,0);light.intensity=1.1f;
            RenderSettings.ambientLight=new Color(.65f,.72f,.82f);
            UI=gameObject.AddComponent<GameUI>();UI.Initialize(this);
            Dots=new Transform[28];
            for(int i=0;i<Dots.Length;i++) {Dots[i]=Visuals.Part(transform,Vector3.zero,Vector3.one*.045f,Color.white);Dots[i].gameObject.SetActive(false);}
            Audio=gameObject.AddComponent<AudioSource>();Audio.playOnAwake=false;
            var samples=new float[11025];var random=new System.Random(11);
            for(int i=0;i<samples.Length;i++) samples[i]=(float)((random.NextDouble()*2-1)*Math.Pow(1-(float)i/samples.Length,3)*.4);
            BlastSound=AudioClip.Create("Blast",samples.Length,1,22050,false);BlastSound.SetData(samples,0);
            LoadLevel(SavePrefix=="validation-"?0:Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix+"current-level",0),0,Levels.Length-1));
        }
        public static Vector2 Position(Vector2 pixel)=>new Vector2(pixel.x/100,-pixel.y/100);
        public static Vector2 Position(float x,float y)=>Position(new Vector2(x,y));
        public Vector2 ScreenPoint(Vector2 world)=>Camera.WorldToScreenPoint(world);
        public void LoadLevel(int index)
        {
            StopAllCoroutines();Epoch++;Paused=false;Time.timeScale=1;Aiming=false;
            if(World)World.gameObject.SetActive(false);
            if(LevelScene.IsValid()&&LevelScene.isLoaded)SceneManager.UnloadSceneAsync(LevelScene);
            LevelScene=SceneManager.CreateScene("BlastPuzzleLevel-"+Epoch,new CreateSceneParameters(LocalPhysicsMode.Physics2D));
            LevelPhysics=LevelScene.GetPhysicsScene2D();
            World=new GameObject("Level").transform;
            SceneManager.MoveGameObjectToScene(World.gameObject,LevelScene);
            Index=((index%Levels.Length)+Levels.Length)%Levels.Length;var level=Levels[Index];Shots=level.shots;
            ResetSimulationRandom(47+Index*31);
            PlayerAlive=true;State="playing";ShotTime=10;QuietTime=0;Kills=0;
            foreach(var area in level.terrain)
                Terrain(Position(area.x+area.width/2,area.y+area.height/2),new Vector2(area.width,area.height)/100,true);
            foreach(var slab in level.slabs) Terrain(Position(slab.x,slab.y),new Vector2(slab.width,slab.height)/100,false);
            foreach(var block in level.blocks) Spawn(block.material,Position(block.x,block.y),new Vector2(block.width,block.height)/100);
            foreach(var enemy in level.enemies) Spawn("enemy",Position(enemy),new Vector2(.18f,.5f));
            foreach(var barrel in level.barrels) Spawn("barrel",Position(barrel),new Vector2(.26f,.42f));
            foreach(var rock in level.boulders) Spawn("boulder",Position(rock.x,rock.y),Vector2.one*rock.radius/50);
            Player=Spawn("player",Position(level.player),new Vector2(.18f,.5f));
            // Authored pieces begin supported and at rest. A blast, contact or
            // removed support wakes the connected bodies through normal physics.
            Physics2D.SyncTransforms();
            foreach(var body in World.GetComponentsInChildren<Rigidbody2D>())
                if(body.bodyType==RigidbodyType2D.Dynamic)body.Sleep();
            StartCoroutine(RestInitialAssembly(Epoch));
            AimAngle=level.player.x<270?.65f:Mathf.PI-.65f;
            UI.Close();UI.Refresh();
            PlayerPrefs.SetInt(SavePrefix+"current-level",Index);PlayerPrefs.Save();
        }
        IEnumerator RestInitialAssembly(int epoch)
        {
            // Creating the first contact manifolds wakes freshly loaded bodies.
            // Establish those contacts before applying the authored rest state.
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            if(epoch!=Epoch||Shots!=Levels[Index].shots||HasRocket||State!="playing")yield break;
            foreach(var body in World.GetComponentsInChildren<Rigidbody2D>())
                if(body.bodyType==RigidbodyType2D.Dynamic)
                {body.linearVelocity=Vector2.zero;body.angularVelocity=0;body.Sleep();}
        }
        void Terrain(Vector2 point,Vector2 size,bool anchored)
        {
            var obj=new GameObject(anchored?"Sand terrain":"Movable slab");SceneManager.MoveGameObjectToScene(obj,LevelScene);obj.transform.SetParent(World,false);obj.transform.position=point;
            obj.AddComponent<TerrainBody>().Initialize(this,size,anchored);
        }
        public Actor Spawn(string kind,Vector2 point,Vector2 size,Color? color=null)
        {
            var obj=new GameObject(kind);SceneManager.MoveGameObjectToScene(obj,LevelScene);obj.transform.SetParent(World,false);obj.transform.position=point;
            var actor=obj.AddComponent<Actor>();actor.Initialize(this,kind,size,color);return actor;
        }
        void Update()
        {
            float desired=540f/960,aspect=(float)Screen.width/Mathf.Max(1,Screen.height);
            Camera.rect=aspect>desired?new Rect((1-desired/aspect)/2,0,desired/aspect,1):new Rect(0,(1-aspect/desired)/2,1,aspect/desired);
            if(Input.GetKeyDown(KeyCode.Escape)) {Aiming=false;if(Paused) UI.Close();}
            if(State=="playing"&&!Paused)
            {
                if(Input.touchCount>0)
                {
                    Touch touch=Input.GetTouch(0);
                    if(touch.phase==TouchPhase.Canceled) Aiming=false;
                    else if(touch.phase==TouchPhase.Began) BeginAim(touch.position,EventSystem.current&&EventSystem.current.IsPointerOverGameObject(touch.fingerId));
                    else if(touch.phase==TouchPhase.Ended) EndAim(touch.position);
                    else if(Aiming) Aim(touch.position);
                }
                else
                {
                    if(Input.GetMouseButtonDown(0)) BeginAim(Input.mousePosition,EventSystem.current&&EventSystem.current.IsPointerOverGameObject());
                    if(Aiming&&Input.GetMouseButton(0)) Aim(Input.mousePosition);
                    if(Input.GetMouseButtonUp(0)) EndAim(Input.mousePosition);
                }
            }
            UpdateDots();UI.Refresh();
#if UNITY_WEBGL && !UNITY_EDITOR
            if(Time.unscaledTime>=NextWebReport)
            {
                NextWebReport=Time.unscaledTime+.2f;
                BlastReport(JsonUtility.ToJson(new WebStatus{level=Index+1,total=Levels.Length,shots=Shots,enemies=EnemyCount,chapter=Index/20+1,playerX=PlayerPosition.x,playerY=PlayerPosition.y,aiming=Aiming,paused=Paused,playerAlive=PlayerAlive,state=State}));
            }
#endif
        }
        public void BeginAim(Vector2 screen,bool overUI=false)
        {
            if(State!="playing"||Paused||Shots<=0||HasRocket||overUI||!Camera.pixelRect.Contains(screen)) return;
            Aiming=true;DragStart=screen;Aim(screen);
        }
        public void Aim(Vector2 screen)
        {
            Vector2 difference=(Vector2)Camera.ScreenToWorldPoint(screen)-PlayerPosition;
            if(difference.sqrMagnitude>.0064f) AimAngle=Mathf.Atan2(difference.y,difference.x);
        }
        public void EndAim(Vector2 screen)
        {
            bool fire=Aiming&&Vector2.Distance(screen,DragStart)>7;Aiming=false;if(fire) Fire();
        }
        public void Fire()
        {
            if(State!="playing"||Paused||Shots<=0||HasRocket||!Player) return;
            Shots--;ShotTime=0;QuietTime=0;Kills=0;
            var rocket=Spawn("rocket",PlayerPosition+AimDirection*.35f,new Vector2(.25f,.09f));
            rocket.Body.linearVelocity=AimDirection*Speed;
            Player.Body.AddForce(-AimDirection*.04f,ForceMode2D.Impulse);
            Vibrate();
        }
        void UpdateDots()
        {
            bool drawing=Aiming&&Player;
            Vector2 origin=PlayerPosition+AimDirection*.35f,previous=origin;
            for(int i=0;i<Dots.Length;i++)
            {
                float time=(i+1)*.035f;
                Vector2 point=origin+AimDirection*Speed*time+Physics2D.gravity*.5f*time*time;
                if(drawing&&LevelPhysics.Raycast(previous,point-previous,Vector2.Distance(previous,point),1<<0).collider) drawing=false;
                Dots[i].gameObject.SetActive(drawing);
                if(drawing) Dots[i].position=new Vector3(point.x,point.y,-.5f);
                previous=point;
            }
        }
        void FixedUpdate()
        {
            if(Paused||!World)return;
            if(LevelPhysics.IsValid())LevelPhysics.Simulate(Time.fixedDeltaTime);
            if(State!="playing")return;
            ShotTime+=Time.fixedDeltaTime;
            bool moving=World.GetComponentsInChildren<Rigidbody2D>().Any(b=>b.bodyType==RigidbodyType2D.Dynamic&&b.linearVelocity.magnitude>.16f&&(!b.TryGetComponent<Actor>(out var a)||a.Kind!="debris"));
            QuietTime=moving||HasRocket?0:QuietTime+Time.fixedDeltaTime;
            bool busy=HasRocket||ShotTime<2||(QuietTime<1.2f&&ShotTime<12);
            if(!PlayerAlive) Finish("lost");else if(EnemyCount==0) Finish("won");else if(Shots<=0&&!busy) Finish("lost");
        }
        void Finish(string state)
        {
            State=state;Aiming=false;
            if(state=="won")
            {
                string key=ScoreKey(Index);int used=Levels[Index].shots-Shots;
                if(!PlayerPrefs.HasKey(key)) Coins+=100+Shots*25;
                PlayerPrefs.SetInt(key,Mathf.Min(used,PlayerPrefs.GetInt(key,99)));Save();
            }
            StartCoroutine(ResultAfter(state=="won"?1.3f:0,Epoch));
        }
        IEnumerator ResultAfter(float seconds,int epoch) {yield return new WaitForSeconds(seconds);if(epoch==Epoch) UI.Result();}
        public void QueueBlast(Vector2 point,float radius,int epoch) {StartCoroutine(DeferredBlast(point,radius,epoch));}
        IEnumerator DeferredBlast(Vector2 point,float radius,int epoch) {yield return new WaitForFixedUpdate();if(epoch==Epoch) Explode(point,radius);}
        public void Explode(Vector2 point,float radius=1.12f)
        {
            ShotTime=0;QuietTime=0;
            if(Sound) Audio.PlayOneShot(BlastSound,.6f);
            Vibrate();
            foreach(var terrain in World.GetComponentsInChildren<TerrainBody>()) terrain.Carve(point,radius*.54f);
            foreach(var actor in World.GetComponentsInChildren<Actor>())
            {
                if(actor.Dead||actor.Kind=="rocket") continue;
                float distance=Mathf.Max(0,Vector2.Distance(point,actor.Body.position)-actor.Size.magnitude*.25f);
                float power=Mathf.Clamp01(1-distance/radius);
                if(power<=0) continue;
                Vector2 direction=(actor.Body.position-point).normalized;
                actor.Body.AddForce((direction+Vector2.up*.45f)*power*4.8f*Mathf.Sqrt(actor.Body.mass),ForceMode2D.Impulse);
                actor.Body.AddTorque(RandomRange(-1f,1f)*power,ForceMode2D.Impulse);
                actor.Damage(power*190);
            }
            StartCoroutine(BlastEffect(point,radius));
        }
        IEnumerator BlastEffect(Vector2 point,float radius)
        {
            var effect=Visuals.Part(World,new Vector3(point.x,point.y,-.5f),Vector3.one,Visuals.Hex("ffbb36"));
            float age=0;
            while(age<.4f&&effect) {age+=Time.deltaTime;effect.localScale=new Vector3(1,1,.15f)*radius*(1-age/.4f);yield return null;}
            if(effect) Destroy(effect.gameObject);
        }
        public void EnemyKilled() {Kills++;if(Kills>=2) UI.Feedback(EnemyCount==0?"TOTAL ANNIHILATION!":"DOUBLE KILL!");}
        public void Ragdoll(Vector2 point,Vector2 velocity,Color color)
        {
            Vector2[] offsets={new Vector2(0,.2f),Vector2.zero,new Vector2(-.11f,-.02f),new Vector2(.11f,-.02f),new Vector2(-.06f,-.18f),new Vector2(.06f,-.18f)};
            var parts=new Actor[offsets.Length];
            for(int i=0;i<parts.Length;i++)
            {
                parts[i]=Spawn("debris",point+offsets[i],i==0?new Vector2(.16f,.16f):new Vector2(.08f,.2f),color);
                parts[i].Body.linearVelocity=velocity+new Vector2(RandomRange(-.25f,.25f),.5f);
            }
            for(int i=0;i<parts.Length;i++) if(i!=1)
            {
                var joint=parts[i].gameObject.AddComponent<HingeJoint2D>();joint.connectedBody=parts[1].Body;
                joint.autoConfigureConnectedAnchor=false;joint.anchor=-offsets[i]/2;joint.connectedAnchor=offsets[i]/2;joint.enableCollision=false;
            }
        }
        public void Pause(bool value) {Paused=value;Aiming=false;Time.timeScale=value?0:1;}
        public void Save() {PlayerPrefs.SetInt(SavePrefix+"sound",Sound?1:0);PlayerPrefs.SetInt(SavePrefix+"haptics",Haptics?1:0);PlayerPrefs.SetInt(SavePrefix+"coins",Coins);PlayerPrefs.Save();}
        void Vibrate()
        {
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
            if(Haptics) Handheld.Vibrate();
#endif
        }
        void OnApplicationFocus(bool focus) {if(!focus) Aiming=false;}
        void OnDestroy() {Time.timeScale=1;if(BlastSound) Destroy(BlastSound);if(ContactMaterial) Destroy(ContactMaterial);}
    }
}
