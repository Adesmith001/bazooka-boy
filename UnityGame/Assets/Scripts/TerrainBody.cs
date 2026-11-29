using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using NVector=System.Numerics.Vector2;

namespace BlastPuzzle
{
    public class TerrainBody:MonoBehaviour
    {
        public List<List<NVector>> Pieces=new List<List<NVector>>();
        public Rigidbody2D Body { get; private set; }
        public bool Anchored;
        public float Bottom;
        Game Game;
        int Epoch;
        PolygonCollider2D Collider;
        CompositeCollider2D Surface;
        MeshFilter Filter;
        Mesh CurrentMesh;

        public void Initialize(Game game,Vector2 size,bool anchored,List<List<NVector>> pieces=null)
        {
            Game=game; Epoch=game.Epoch; Anchored=anchored; Bottom=-size.y/2;
            if(pieces!=null) Pieces=pieces;
            else for(float y=-size.y/2;y<size.y/2-.001f;y+=.4f)
                for(float x=-size.x/2;x<size.x/2-.001f;x+=.4f)
                {
                    float right=Mathf.Min(x+.4f,size.x/2),top=Mathf.Min(y+.4f,size.y/2);
                    Pieces.Add(new List<NVector>{new NVector(x,y),new NVector(right,y),new NVector(right,top),new NVector(x,top)});
                }
            Body=gameObject.AddComponent<Rigidbody2D>(); Body.bodyType=anchored?RigidbodyType2D.Static:RigidbodyType2D.Dynamic;
            Surface=gameObject.AddComponent<CompositeCollider2D>();
            Surface.geometryType=CompositeCollider2D.GeometryType.Polygons;
            Surface.generationType=CompositeCollider2D.GenerationType.Manual;
            Surface.vertexDistance=.0005f;Surface.sharedMaterial=game.ContactMaterial;
            Collider=gameObject.AddComponent<PolygonCollider2D>();
            // Merge cell boundaries so standing objects meet a continuous surface.
            Collider.compositeOperation=Collider2D.CompositeOperation.Merge;
            Filter=gameObject.AddComponent<MeshFilter>();
            gameObject.AddComponent<MeshRenderer>().sharedMaterial=Visuals.Material(Visuals.Hex("e7b15e"));
            Rebuild();
        }

        public void Carve(Vector2 point,float radius)
        {
            if(Epoch!=Game.Epoch || !gameObject.activeInHierarchy) return;
            var cutter=new List<NVector>();
            for(int i=0;i<32;i++)
            {
                float angle=i*Mathf.PI*2/32;
                Vector3 local=transform.InverseTransformPoint(point+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius);
                cutter.Add(new NVector(local.x,local.y));
            }
            float before=Pieces.Sum(BlastGeometry.Area);
            var remaining=new List<List<NVector>>();
            foreach(var polygon in Pieces) remaining.AddRange(BlastGeometry.Subtract(polygon,cutter));
            if(Mathf.Abs(before-remaining.Sum(BlastGeometry.Area))<.00001f) return;
            if(remaining.Count==0) {gameObject.SetActive(false); Destroy(gameObject);return;}
            var components=BlastGeometry.Components(remaining);
            Pieces=components[0].Select(i=>remaining[i]).ToList();
            for(int i=1;i<components.Count;i++)
            {
                var group=components[i].Select(index=>remaining[index]).ToList();
                if(Game.World.GetComponentsInChildren<TerrainBody>().Length>=48) {Pieces.AddRange(group);continue;}
                var fragment=new GameObject("Detached sand");UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(fragment,gameObject.scene);fragment.transform.SetParent(transform.parent,false);
                fragment.transform.SetPositionAndRotation(transform.position,transform.rotation);
                var terrain=fragment.AddComponent<TerrainBody>();
                terrain.Initialize(Game,new Vector2(1,-Bottom*2),Anchored&&TouchesBase(group),group);
                terrain.Bottom=Bottom;
                terrain.Body.linearVelocity=Body.linearVelocity; terrain.Body.angularVelocity=Body.angularVelocity;
            }
            Anchored=Anchored&&TouchesBase(Pieces);
            Body.bodyType=Anchored?RigidbodyType2D.Static:RigidbodyType2D.Dynamic;
            Rebuild(); Body.WakeUp();
        }

        bool TouchesBase(List<List<NVector>> pieces) => pieces.Any(p=>p.Any(v=>v.Y<=Bottom+.001f));

        void Rebuild()
        {
            Collider.pathCount=Pieces.Count;
            var vertices=new List<Vector3>(); var triangles=new List<int>();
            for(int index=0;index<Pieces.Count;index++)
            {
                var polygon=Pieces[index];
                Collider.SetPath(index,polygon.Select(v=>new Vector2(v.X,v.Y)).ToArray());
                int start=vertices.Count;
                foreach(var vertex in polygon) vertices.Add(new Vector3(vertex.X,vertex.Y,-.02f));
                for(int i=1;i<polygon.Count-1;i++) triangles.AddRange(new[]{start,start+i+1,start+i});
                for(int i=0;i<polygon.Count;i++)
                {
                    NVector a=polygon[i],b=polygon[(i+1)%polygon.Count]; int side=vertices.Count;
                    vertices.AddRange(new[]{new Vector3(a.X,a.Y,-.02f),new Vector3(b.X,b.Y,-.02f),new Vector3(a.X+.04f,a.Y+.05f,.33f),new Vector3(b.X+.04f,b.Y+.05f,.33f)});
                    triangles.AddRange(new[]{side,side+1,side+2,side+1,side+3,side+2});
                }
            }
            if(CurrentMesh) Destroy(CurrentMesh);
            CurrentMesh=new Mesh(); CurrentMesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            CurrentMesh.SetVertices(vertices); CurrentMesh.SetTriangles(triangles,0); CurrentMesh.RecalculateNormals(); CurrentMesh.RecalculateBounds();
            Filter.sharedMesh=CurrentMesh;
            Surface.GenerateGeometry();
            Body.mass=Mathf.Max(.6f,Pieces.Sum(BlastGeometry.Area)/.22f);
        }
        void FixedUpdate() { if(transform.position.y< -12) Destroy(gameObject); }
        void OnDestroy() { if(CurrentMesh) Destroy(CurrentMesh); }
    }
}
