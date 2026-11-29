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
            Application.logMessageReceived+=(message,stack,type)=>
            {
                if(type==LogType.Exception||type==LogType.Error)
                {SessionState.SetBool("BlastPuzzle.Validate",false);EditorApplication.Exit(1);}
            };
        }
        IEnumerator Start()
        {
            Random.InitState(47);
            yield return null;
            var game=FindFirstObjectByType<Game>();
            if(!game||game.Levels==null||!game.Player||!game.World) {Fail("Game bootstrap did not complete");yield break;}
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
            var collider=terrain.GetComponent<PolygonCollider2D>();
            if(collider.OverlapPoint(new Vector2(2.7f,-3))||!collider.OverlapPoint(new Vector2(3.34f,-3))) {Fail("Crater collision does not match visible geometry");yield break;}
            block.SetActive(false);Destroy(block);
            var targetActor=game.Spawn("enemy",new Vector2(1.5f,-7.35f),new Vector2(.18f,.5f));
            game.Spawn("boulder",new Vector2(1.5f,-5.6f),new Vector2(.56f,.56f));
            yield return new WaitForSeconds(2);
            if(targetActor&&!targetActor.Dead) {Fail("Falling boulder must crush an enemy");yield break;}
            game.Aiming=true;game.Pause(true);
            if(game.Aiming) {Fail("Pause must cancel aiming");yield break;}
            game.Pause(false);
            Debug.Log("PASS: Unity trajectory, crater collision, crushing damage and pause cancellation");
            for(int index=0;index<game.Levels.Length;index++)
            {
                game.LoadLevel(index);Time.timeScale=5;
                yield return new WaitForSeconds(1.5f);
                if(game.State!="playing"||game.EnemyCount!=game.Levels[index].enemies.Length)
                {Fail("Level "+(index+1)+" is unstable before a shot");yield break;}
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
            Debug.Log("PASS: Unity ten-level checkpoint replays");
            SessionState.SetBool("BlastPuzzle.Validate",false);EditorApplication.Exit(0);
        }
        void Fail(string message)
        {
            Debug.LogError(message);SessionState.SetBool("BlastPuzzle.Validate",false);EditorApplication.Exit(1);
        }
    }
}
#endif
