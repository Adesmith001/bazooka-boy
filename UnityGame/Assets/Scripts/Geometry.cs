using System;
using System.Collections.Generic;
using System.Numerics;

namespace BlastPuzzle
{
    // Engine-independent geometry: convex cells make circular subtraction hole-safe.
    public static class BlastGeometry
    {
        public static float Cross(Vector2 a, Vector2 b) => a.X*b.Y-a.Y*b.X;
        public static float Area(IReadOnlyList<Vector2> polygon)
        {
            float sum=0;
            for(int i=0;i<polygon.Count;i++) sum+=Cross(polygon[i],polygon[(i+1)%polygon.Count]);
            return Math.Abs(sum)*0.5f;
        }

        public static List<Vector2> HalfPlane(IReadOnlyList<Vector2> polygon,Vector2 a,Vector2 b,bool inside)
        {
            var result=new List<Vector2>();
            if(polygon.Count<3) return result;
            Vector2 previous=polygon[polygon.Count-1];
            float pd=Cross(b-a,previous-a)*(inside?1:-1);
            foreach(Vector2 current in polygon)
            {
                float cd=Cross(b-a,current-a)*(inside?1:-1);
                if((pd>=0)!=(cd>=0)) result.Add(previous+(current-previous)*(pd/(pd-cd)));
                if(cd>=0) result.Add(current);
                previous=current; pd=cd;
            }
            return result;
        }

        public static List<List<Vector2>> Subtract(IReadOnlyList<Vector2> subject,IReadOnlyList<Vector2> cutter,float minimumArea=0.0018f)
        {
            var remainder=new List<Vector2>(subject);
            var result=new List<List<Vector2>>();
            for(int i=0;i<cutter.Count && remainder.Count>=3;i++)
            {
                Vector2 a=cutter[i],b=cutter[(i+1)%cutter.Count];
                var outside=HalfPlane(remainder,a,b,false);
                if(outside.Count>=3 && Area(outside)>=minimumArea) result.Add(outside);
                remainder=HalfPlane(remainder,a,b,true);
            }
            return result;
        }

        public static List<Vector2> Circle(Vector2 center,float radius,int segments=32)
        {
            var result=new List<Vector2>();
            for(int i=0;i<segments;i++)
            {
                float angle=(float)(i*Math.PI*2/segments);
                result.Add(center+new Vector2((float)Math.Cos(angle),(float)Math.Sin(angle))*radius);
            }
            return result;
        }

        public static bool ShareEdge(IReadOnlyList<Vector2> a,IReadOnlyList<Vector2> b)
        {
            for(int i=0;i<a.Count;i++)
            {
                Vector2 start=a[i],direction=a[(i+1)%a.Count]-start;
                float length=direction.Length();
                if(length<0.0001f) continue;
                direction/=length;
                for(int j=0;j<b.Count;j++)
                {
                    Vector2 c=b[j]-start,d=b[(j+1)%b.Count]-start;
                    if(Math.Abs(Cross(direction,c))>0.0001f || Math.Abs(Cross(direction,d))>0.0001f) continue;
                    float low=Math.Max(0,Math.Min(Vector2.Dot(c,direction),Vector2.Dot(d,direction)));
                    float high=Math.Min(length,Math.Max(Vector2.Dot(c,direction),Vector2.Dot(d,direction)));
                    if(high-low>0.0002f) return true;
                }
            }
            return false;
        }

        public static List<List<int>> Components(IReadOnlyList<List<Vector2>> polygons)
        {
            var groups=new List<List<int>>();
            var seen=new bool[polygons.Count];
            for(int first=0;first<polygons.Count;first++)
            {
                if(seen[first]) continue;
                var group=new List<int>();
                var stack=new Stack<int>(); stack.Push(first); seen[first]=true;
                while(stack.Count>0)
                {
                    int index=stack.Pop(); group.Add(index);
                    for(int next=0;next<polygons.Count;next++)
                        if(!seen[next] && ShareEdge(polygons[index],polygons[next]))
                        { seen[next]=true; stack.Push(next); }
                }
                groups.Add(group);
            }
            return groups;
        }
    }
}
