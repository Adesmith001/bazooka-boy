#if UNITY_EDITOR
using System.Collections;
using UnityEngine;
using UnityEditor;

namespace BlastPuzzle
{
    // Editor-only native physics validation. Never included in a phone build.
    public class CheckpointReplay:MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void CatchRuntimeErrors()
        {
            if(!SessionState.GetBool("BlastPuzzle.Validate",false))return;
            Application.logMessageReceived+=RuntimeError;
        }
        static void RuntimeError(string message,string stack,LogType type)
        {
            if(type!=LogType.Exception&&type!=LogType.Error)return;
            Application.logMessageReceived-=RuntimeError;
            string directory=System.IO.Path.Combine(Application.dataPath,"../Logs");
            System.IO.Directory.CreateDirectory(directory);
            System.IO.File.WriteAllText(System.IO.Path.Combine(directory,"ReplayFailure.txt"),message+"\n"+stack);
            SessionState.SetBool("BlastPuzzle.Validate",false);
            EditorApplication.delayCall+=()=>EditorApplication.Exit(1);
        }
        IEnumerator Start()
        {
            string[] arguments=System.Environment.GetCommandLineArgs();
            int selected=System.Array.IndexOf(arguments,"-blastLevel");
            int selectedLevel=selected>=0?int.Parse(arguments[selected+1])-1:-1;
            int capture=System.Array.IndexOf(arguments,"-blastCapture");
            Random.InitState(47);
            yield return null;
            var game=FindFirstObjectByType<Game>();
            if(!game||game.Levels==null||!game.Player||!game.World) {Fail("Game bootstrap did not complete");yield break;}
            if(selectedLevel>=game.Levels.Length) {Fail("Requested replay level does not exist");yield break;}
            game.Sound=false;game.Haptics=false;
            Time.timeScale=5;
            var rocket=game.Spawn("rocket",new Vector2(1.6f,-3),new Vector2(.25f,.09f));
            rocket.Body.linearVelocity=new Vector2(1.5f,1.5f);
            yield return new WaitForFixedUpdate();
            Vector2 origin=rocket.Body.position,velocity=rocket.Body.linearVelocity;
            for(int step=0;step<120;step++)yield return new WaitForFixedUpdate();
            Vector2 expected=origin+velocity+Physics2D.gravity*.5f;
            if(!rocket||Vector2.Distance(rocket.Body.position,expected)>.05f) {Fail("Rocket disagrees with preview trajectory");yield break;}
            Destroy(rocket.gameObject);
            var block=new GameObject("Crater validation");block.transform.SetParent(game.World,false);block.transform.position=new Vector2(2.7f,-3);
            var terrain=block.AddComponent<TerrainBody>();terrain.Initialize(game,new Vector2(2,1.6f),true);
            terrain.Carve(new Vector2(2.7f,-3),.58f);
            yield return new WaitForFixedUpdate();
            var collider=terrain.GetComponent<CompositeCollider2D>();
            if(collider.OverlapPoint(new Vector2(2.7f,-3))||!collider.OverlapPoint(new Vector2(3.34f,-3))) {Fail("Crater collision does not match visible geometry");yield break;}
            block.SetActive(false);Destroy(block);
            var targetActor=game.Spawn("enemy",new Vector2(1.5f,-7.35f),new Vector2(.18f,.5f));
            game.Spawn("boulder",new Vector2(1.5f,-5.6f),new Vector2(.56f,.56f));
            yield return new WaitForSeconds(2);
            if(targetActor&&!targetActor.Dead) {Fail("Falling boulder must crush an enemy");yield break;}
            game.LoadLevel(0);Time.timeScale=5;
            var protectedActor=game.Spawn("enemy",new Vector2(1.5f,-7.35f),new Vector2(.18f,.5f));
            yield return new WaitForSeconds(.8f);
            var cosmetic=game.Spawn("debris",new Vector2(1.5f,-6.6f),new Vector2(.07f,.12f));
            cosmetic.Body.linearVelocity=Vector2.down*4;
            yield return new WaitForSeconds(.7f);
            if(!protectedActor||protectedActor.Dead) {Fail("Cosmetic fragments must not kill a character");yield break;}
            Debug.Log("PASS: cosmetic fragments do not deal crushing damage");
            game.Aiming=true;game.Pause(true);
            if(game.Aiming) {Fail("Pause must cancel aiming");yield break;}
            game.Pause(false);
            Debug.Log("PASS: Unity trajectory, crater collision, crushing damage and pause cancellation");
            int replayCount=selectedLevel>=0?game.Levels.Length:Mathf.Min(game.Campaign.checkpointLevels,game.Levels.Length);
            for(int index=0;index<replayCount;index++)
            {
                if(selectedLevel>=0&&index!=selectedLevel)continue;
                game.LoadLevel(index);Time.timeScale=5;
                if(selectedLevel>=0&&capture>=0) {yield return null;Capture(arguments[capture+1]+".start.png");}
                yield return new WaitForSeconds(1.5f);
                if(game.State!="playing"||game.EnemyCount!=game.Levels[index].enemies.Length)
                {
                    foreach(var body in game.World.GetComponentsInChildren<Rigidbody2D>())Debug.Log("UNITY UNSTABLE body="+body.name+" position="+body.position+" velocity="+body.linearVelocity+" angle="+body.rotation);
                    if(capture>=0)Capture(arguments[capture+1]+".failure.png");
                    Fail("Level "+(index+1)+" is unstable before a shot ("+game.EnemyCount+" enemies, state="+game.State+")");yield break;
                }
                foreach(var shot in game.Levels[index].solutions)
                {
                    if(game.State=="won")break;
                    Vector2 target=game.ScreenPoint(game.PlayerPosition+new Vector2(Mathf.Cos(shot.angle),Mathf.Sin(shot.angle))*3);
                    game.BeginAim(target-new Vector2(10,0));game.Aim(target);game.EndAim(target);
                    yield return new WaitForSeconds(shot.wait);
                    Debug.Log("UNITY REPLAY level="+(index+1)+" ammo="+game.Shots+" enemies="+game.EnemyCount+" state="+game.State);
                }
                if(game.State!="won") {Fail("Level "+(index+1)+" solution needs Unity retuning");yield break;}
                Debug.Log("PASS: Unity level "+(index+1)+" completed via aiming input");
            }
            if(capture>=0)
            {
                game.LoadLevel(0);yield return new WaitForSeconds(1.5f);
                Vector2 target=game.ScreenPoint(game.PlayerPosition+new Vector2(2.5f,2));
                game.BeginAim(target-new Vector2(10,0));game.Aim(target);
                yield return null;
                Capture(arguments[capture+1]);
            }
            Debug.Log(selectedLevel<0?"PASS: Unity ten-level checkpoint replays":"PASS: selected Unity replay");
            SessionState.SetBool("BlastPuzzle.Validate",false);EditorApplication.Exit(0);
        }
        static void Capture(string path)
        {
            var camera=FindFirstObjectByType<Camera>();
            var canvas=FindFirstObjectByType<Canvas>();
            var oldRect=camera.rect;float oldScale=canvas.scaleFactor;
            var target=new RenderTexture(540,960,24);
            camera.targetTexture=target;camera.rect=new Rect(0,0,1,1);camera.aspect=540f/960;
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=.5f;canvas.scaleFactor=1;
            Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=target;
            var pixels=new Texture2D(540,960,TextureFormat.RGB24,false);
            pixels.ReadPixels(new Rect(0,0,540,960),0,0);pixels.Apply();
            System.IO.File.WriteAllBytes(path,pixels.EncodeToPNG());
            camera.targetTexture=null;camera.rect=oldRect;camera.ResetAspect();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.scaleFactor=oldScale;
            RenderTexture.active=null;Destroy(pixels);Destroy(target);
            Debug.Log("PASS: Unity playtest capture saved");
        }
        void Fail(string message)
        {
            Debug.LogError(message);SessionState.SetBool("BlastPuzzle.Validate",false);EditorApplication.Exit(1);
        }
    }
}
#endif
