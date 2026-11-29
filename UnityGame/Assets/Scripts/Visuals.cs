using System.Collections.Generic;
using UnityEngine;

namespace BlastPuzzle
{
    public static class Visuals
    {
        static readonly Dictionary<Color,Material> Materials=new Dictionary<Color,Material>();
        public static Material Material(Color color)
        {
            if(Materials.TryGetValue(color,out var material)) return material;
            var template=Resources.Load<Material>("Standard");
            material=template?new Material(template):new Material(Shader.Find("Standard")); material.color=color;
            material.SetFloat("_Glossiness",0.25f); Materials[color]=material;
            return material;
        }
        public static Color Hex(string hex) { ColorUtility.TryParseHtmlString("#"+hex,out var color); return color; }
        public static Transform Primitive(Transform parent,PrimitiveType type,Vector3 position,Vector3 scale,Color color)
        {
            var obj=GameObject.CreatePrimitive(type); obj.transform.SetParent(parent,false);
            obj.transform.localPosition=position; obj.transform.localScale=scale;
            Object.Destroy(obj.GetComponent<Collider>());
            obj.GetComponent<Renderer>().sharedMaterial=Material(color);
            return obj.transform;
        }
        public static Transform Part(Transform parent,Vector3 point,Vector3 size,Color color)
            => Primitive(parent,PrimitiveType.Sphere,point,size,color);
        public static Transform Box(Transform parent,Vector3 point,Vector3 size,Color color)
            => Primitive(parent,PrimitiveType.Cube,point,size,color);

        public static Transform Person(Transform parent,bool player)
        {
            var model=new GameObject("Toy figure").transform; model.SetParent(parent,false);
            Color color=Hex(player?"273edc":"e53722");
            Part(model,new Vector3(0,.20f,0),new Vector3(.18f,.21f,.18f),color);
            Part(model,new Vector3(0,.02f,0),new Vector3(.16f,.26f,.13f),color);
            Part(model,new Vector3(-.065f,-.15f,0),new Vector3(.075f,.21f,.075f),color).localRotation=Quaternion.Euler(0,0,-12);
            Part(model,new Vector3(.065f,-.15f,0),new Vector3(.075f,.21f,.075f),color).localRotation=Quaternion.Euler(0,0,12);
            Part(model,new Vector3(-.075f,-.23f,-.02f),new Vector3(.1f,.055f,.13f),color);
            Part(model,new Vector3(.085f,-.23f,-.02f),new Vector3(.1f,.055f,.13f),color);
            Part(model,new Vector3(-.09f,.01f,-.03f),new Vector3(.065f,.20f,.065f),color).localRotation=Quaternion.Euler(0,0,-25);
            Part(model,new Vector3(.10f,.015f,-.06f),new Vector3(.065f,.19f,.065f),color).localRotation=Quaternion.Euler(0,0,30);
            var gun=new GameObject("Gun").transform; gun.SetParent(model,false);
            gun.localPosition=new Vector3(0,0,-.14f);
            if(player)
            {
                Primitive(gun,PrimitiveType.Cylinder,new Vector3(.04f,0,0),new Vector3(.09f,.24f,.09f),Hex("456a25")).localRotation=Quaternion.Euler(0,0,90);
                Primitive(gun,PrimitiveType.Cylinder,new Vector3(.32f,0,0),new Vector3(.19f,.05f,.19f),Hex("456a25")).localRotation=Quaternion.Euler(0,0,90);
                Box(gun,new Vector3(-.17f,0,0),new Vector3(.05f,.13f,.13f),Hex("547b2d"));
                Box(gun,new Vector3(.10f,-.08f,0),new Vector3(.05f,.13f,.05f),Hex("34551c"));
            }
            else
            {
                Box(gun,new Vector3(.04f,0,0),new Vector3(.37f,.045f,.045f),Hex("20292b"));
                Box(gun,new Vector3(0,-.05f,0),new Vector3(.06f,.11f,.04f),Hex("20292b"));
                gun.localRotation=Quaternion.Euler(0,0,10);
            }
            return model;
        }
    }
}
