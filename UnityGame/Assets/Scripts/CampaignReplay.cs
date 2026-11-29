#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BlastPuzzle
{
    // Offline authoring/verification only; never compiled into the phone build.
    public class CampaignReplay:MonoBehaviour
    {
        [Serializable] public class Result
        {
            public int level,attempts,shotsUsed;
            public string id,name,error;
            public bool passed;
            public ShotData[] solutions;
        }
        [Serializable] public class Report
        {
            public string unityVersion,status,sourceSha256,rulesSha256;
            public int seed,from,to,step,authoredCount,passed,failed;
            public bool authoring;
            public List<Result> results=new List<Result>();
        }
        Game Game;
        bool Won,Unstable,Authoring,FinishHigh;
        List<ShotData> Played=new List<ShotData>();
        List<ShotData> Planned=new List<ShotData>();
        int Seed;
        void LateUpdate() {if(Game&&!Game.Paused)Time.timeScale=30;}
        static int Argument(string flag,int fallback)
        {
            var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,flag);
            return at>=0?int.Parse(args[at+1]):fallback;
        }
        IEnumerator Start()
        {
            yield return null;
            Game=FindFirstObjectByType<Game>();Game.Sound=false;Game.Haptics=false;
            int from=Argument("-blastFrom",1),to=Argument("-blastTo",Game.Levels.Length);
            int step=Argument("-blastStep",1);
            Seed=Argument("-blastSeed",47);
            if(from<1||to<from||to>Game.Levels.Length||step<1)throw new ArgumentOutOfRangeException("Campaign range");
            bool solve=Array.IndexOf(Environment.GetCommandLineArgs(),"-blastSolve")>=0;
            Authoring=solve;
            string path=Path.Combine(Application.dataPath,"../Logs/campaign-"+from+"-"+to+"-seed"+Seed+".json");
            string hash;
            using(var sha=System.Security.Cryptography.SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(Resources.Load<TextAsset>("levels").text))).Replace("-","").ToLowerInvariant();
            string rules;
            using(var bytes=new MemoryStream())
            {
                foreach(string file in Directory.GetFiles(Path.Combine(Application.dataPath,"Scripts"),"*.cs").Where(f=>!f.EndsWith("Replay.cs")).OrderBy(f=>Path.GetFileName(f),StringComparer.Ordinal))
                {
                    byte[] name=System.Text.Encoding.UTF8.GetBytes(Path.GetFileName(file)),code=System.Text.Encoding.UTF8.GetBytes(File.ReadAllText(file).Replace("\r\n","\n"));
                    bytes.Write(name,0,name.Length);bytes.WriteByte(0);bytes.Write(code,0,code.Length);bytes.WriteByte(0);
                }
                using(var sha=System.Security.Cryptography.SHA256.Create())rules=BitConverter.ToString(sha.ComputeHash(bytes.ToArray())).Replace("-","").ToLowerInvariant();
            }
            var report=new Report{unityVersion=Application.unityVersion,status="running",sourceSha256=hash,rulesSha256=rules,seed=Seed,from=from,to=to,step=step,authoredCount=Game.Levels.Length,authoring=solve};
            Save(report,path);
            for(int index=from-1;index<to;index+=step)
            {
                var level=Game.Levels[index];
                var result=new Result{level=index+1,id=level.id,name=level.name};
                var sequence=level.solutions;
                yield return Attempt(index,sequence);result.attempts++;
                if(!Won&&!Unstable&&solve)
                {
                    var targets=level.authoringTargets??level.enemies.Take(3).ToArray();
                    int n=targets.Length;
                    int[][] orders=n==1?new[]{new[]{0}}:n==2?new[]{new[]{0,1},new[]{1,0}}:new[]{new[]{0,1,2},new[]{2,1,0},new[]{1,0,2},new[]{1,2,0},new[]{2,0,1},new[]{0,2,1}};
                    foreach(var order in orders)
                    {
                        for(int mask=0;mask<(1<<n);mask++)
                        {
                            FinishHigh=(mask&1)!=0;
                            sequence=order.Select((target,slot)=>new ShotData{angle=Angle(Game.Position(level.player),Game.Position(targets[target]),(mask&(1<<slot))!=0),wait=6}).ToArray();
                            yield return Attempt(index,sequence);result.attempts++;
                            if(Won||Unstable)break;
                        }
                        if(Won||Unstable)break;
                    }
                }
                result.passed=Won;
                if(Won)
                {
                    result.shotsUsed=level.shots-Game.Shots;
                    result.solutions=Played.Concat(Planned.Skip(Played.Count)).Take(level.shots).ToArray();
                    report.passed++;
                }
                else
                {
                    result.error=Unstable?"Starting layout loses an enemy/player before input":"Saved input sequence did not win within ammo budget";
                    report.failed++;
                }
                report.results.Add(result);Save(report,path);
                Debug.Log("CAMPAIGN level="+(index+1)+" passed="+Won+" attempts="+result.attempts+" shots="+result.shotsUsed+" error="+result.error);
            }
            report.status=report.failed==0?"passed":"failed";Save(report,path);
            Debug.Log("CAMPAIGN SUMMARY passed="+report.passed+" failed="+report.failed+" report="+path);
            if(report.failed==0)Debug.Log("PASS: Unity campaign range "+from+"-"+to);
            SessionState.SetBool("BlastPuzzle.Validate",false);EditorApplication.Exit(report.failed==0?0:1);
        }
        IEnumerator Attempt(int index,ShotData[] sequence)
        {
            Won=false;Unstable=false;
            Played.Clear();
            Game.LoadLevel(index);Time.timeScale=30;
            if(Game.World.GetComponentsInChildren<Rigidbody2D>().Any(b=>b.gameObject.scene!=Game.World.gameObject.scene))throw new Exception("A level body escaped its isolated physics scene");
            Game.ResetSimulationRandom(Seed+index*31);
            for(int tick=0;tick<240;tick++)yield return new WaitForFixedUpdate();
            Unstable=Game.State!="playing"||Game.EnemyCount!=Game.Levels[index].enemies.Length;
            if(Unstable)
            {
                foreach(var body in Game.World.GetComponentsInChildren<Rigidbody2D>())Debug.LogWarning("UNSTABLE level="+(index+1)+" body="+body.name+" position="+body.position+" rotation="+body.rotation);
                yield break;
            }
            Planned=new List<ShotData>(sequence);
            if(Authoring&&Planned.Count<Game.Levels[index].shots)
            {
                var level=Game.Levels[index];
                foreach(var target in level.authoringTargets??level.enemies)
                {
                    float angle=Angle(Game.Position(level.player),Game.Position(target),false);
                    if(Planned.All(s=>Mathf.Abs(s.angle-angle)>.04f))Planned.Add(new ShotData{angle=angle,wait=6});
                    if(Planned.Count==level.shots)break;
                }
            }
            for(int slot=0;slot<Planned.Count;slot++)
            {
                var shot=Planned[slot];
                int before=Game.Shots;
                Vector2 target=Game.ScreenPoint(Game.PlayerPosition+new Vector2(Mathf.Cos(shot.angle),Mathf.Sin(shot.angle))*3);
                Game.BeginAim(target-new Vector2(10,0));Game.Aim(target);Game.EndAim(target);
                if(Game.Shots!=before-1)yield break;
                Played.Add(shot);
                int ticks=Mathf.RoundToInt(shot.wait/Time.fixedDeltaTime);
                for(int tick=0;tick<ticks&&Game.State=="playing";tick++)yield return new WaitForFixedUpdate();
                if(Game.State=="won") {Won=Game.PlayerAlive;yield break;}
                if(Game.State=="lost")yield break;
                if(slot==Planned.Count-1&&Authoring&&Game.Shots>0)
                {
                    var remaining=Game.World.GetComponentsInChildren<Actor>().Where(a=>a.Kind=="enemy"&&!a.Dead).OrderBy(a=>Vector2.Distance(a.Body.position,Game.PlayerPosition)).FirstOrDefault();
                    if(remaining)Planned.Add(new ShotData{angle=Angle(Game.PlayerPosition,remaining.Body.position,FinishHigh),wait=6});
                }
            }
        }
        static float Angle(Vector2 origin,Vector2 target,bool high)
        {
            float dx=target.x-origin.x,dy=target.y-origin.y,v2=Game.Speed*Game.Speed,g=3.2f;
            float root=Mathf.Sqrt(Mathf.Max(0,v2*v2-g*(g*dx*dx+2*dy*v2)));
            float elevation=Mathf.Atan2(v2+(high?root:-root),g*Mathf.Abs(dx));
            return dx>=0?elevation:Mathf.PI-elevation;
        }
        static void Save(Report report,string path) {Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,JsonUtility.ToJson(report,true));}
    }
}
#endif
