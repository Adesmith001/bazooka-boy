using UnityEngine;

namespace BlastPuzzle
{
    public class Actor:MonoBehaviour
    {
        public string Kind;
        public Vector2 Size;
        public float Health=60;
        public Rigidbody2D Body;
        public Transform Model;
        public Game Game;
        public bool Dead;
        int Epoch;
        float Age;

        public void Initialize(Game game,string kind,Vector2 size,Color? tint=null)
        {
            Game=game; Epoch=game.Epoch; Kind=kind; Size=size;
            Body=gameObject.AddComponent<Rigidbody2D>();
            Body.mass=kind=="enemy"||kind=="player"?.8f:Mathf.Max(.4f,size.x*size.y/.18f);
            if(kind=="debris")Body.mass=.03f;
            Body.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
            Body.linearDamping=kind=="rocket"?0:.1f;
            Body.angularDamping=.5f;
            Collider2D collider;
            if(kind=="boulder")
            {
                var circle=gameObject.AddComponent<CircleCollider2D>();circle.radius=size.x/2;collider=circle;
                Visuals.Primitive(transform,PrimitiveType.Sphere,Vector3.zero,new Vector3(size.x,size.y,size.x),Visuals.Hex("777da2"));
                Health=100000;
            }
            else
            {
                var rectangle=gameObject.AddComponent<BoxCollider2D>(); rectangle.size=size; collider=rectangle;
                switch(kind)
                {
                    case "enemy":case "player":
                        Body.constraints=RigidbodyConstraints2D.FreezeRotation;
                        Model=Visuals.Person(transform,kind=="player");
                        if(kind=="player") gameObject.layer=8;
                        break;
                    case "barrel":
                        Visuals.Primitive(transform,PrimitiveType.Cylinder,Vector3.zero,new Vector3(.26f,.21f,.26f),Visuals.Hex("c8301d"));
                        Visuals.Box(transform,new Vector3(0,0,-.14f),new Vector3(.12f,.12f,.01f),Visuals.Hex("ffce51"));
                        foreach(float y in new[]{-.13f,.13f}) Visuals.Primitive(transform,PrimitiveType.Cylinder,new Vector3(0,y,0),new Vector3(.28f,.018f,.28f),Visuals.Hex("743326"));
                        break;
                    case "rocket":
                        gameObject.layer=9;
                        Visuals.Primitive(transform,PrimitiveType.Capsule,Vector3.zero,new Vector3(.09f,.125f,.09f),Visuals.Hex("35422b")).localRotation=Quaternion.Euler(0,0,90);
                        break;
                    default:
                        if(kind=="debris")gameObject.layer=10;
                        Color color=tint??Visuals.Hex(kind=="stone"?"8586a5":"a4703e");
                        if(kind=="stone") Health=150;
                        if(kind=="debris") Visuals.Part(transform,Vector3.zero,new Vector3(size.x,size.y,.08f),color);
                        else Visuals.Box(transform,Vector3.zero,new Vector3(size.x,size.y,.18f),color);
                        break;
                }
            }
            collider.sharedMaterial=Game.ContactMaterial;
            if(kind=="rocket")collider.isTrigger=true;
        }

        void FixedUpdate()
        {
            if(Dead||Epoch!=Game.Epoch) return;
            Age+=Time.fixedDeltaTime;
            if(Kind=="rocket")
            {
                Body.SetRotation(Mathf.Atan2(Body.linearVelocity.y,Body.linearVelocity.x)*Mathf.Rad2Deg);
                if(Age>5||transform.position.x< -1.2f||transform.position.x>6.6f||transform.position.y< -11) Detonate();
            }
            else if(transform.position.y< -11)
            {
                if(Kind=="enemy"||Kind=="player") Damage(999);
                else Destroy(gameObject);
            }
            if(Kind=="debris"&&Age>5) Destroy(gameObject);
            if(Model)
            {
                Vector2 target=Kind=="player"?Game.AimDirection:Game.PlayerPosition-(Vector2)transform.position;
                bool right=target.x>=0;
                Model.localRotation=Quaternion.Euler(0,right?0:180,0);
                if(Kind=="player") Model.Find("Gun").localRotation=Quaternion.Euler(0,0,right?Game.AimAngle*Mathf.Rad2Deg:180-Game.AimAngle*Mathf.Rad2Deg);
            }
        }
        void OnCollisionEnter2D(Collision2D collision)
        {
            if(Dead||Epoch!=Game.Epoch) return;
            if(Kind=="rocket") {Detonate();return;}
            bool cosmetic=collision.gameObject.TryGetComponent<Actor>(out var other)&&other.Kind=="debris";
            if(!cosmetic&&Age>.6f&&(Kind=="enemy"||Kind=="player"||Kind=="barrel")&&collision.relativeVelocity.magnitude>1.15f)
            {
#if UNITY_EDITOR
                if(UnityEditor.SessionState.GetBool("BlastPuzzle.Validate",false))
                    Debug.Log("UNITY IMPACT actor="+Kind+" other="+collision.gameObject.name+" speed="+collision.relativeVelocity.magnitude+" position="+Body.position);
#endif
                Damage((collision.relativeVelocity.magnitude-.8f)*110);
            }
        }
        void OnTriggerEnter2D(Collider2D other)
        {
            if(Kind=="rocket"&&!Dead&&Epoch==Game.Epoch)Detonate();
        }
        public void Damage(float amount)
        {
            if(Dead||Kind=="boulder"||Epoch!=Game.Epoch||!gameObject.activeInHierarchy) return;
            Health-=amount;
#if UNITY_EDITOR
            if(Kind=="player"&&UnityEditor.SessionState.GetBool("BlastPuzzle.Validate",false))
                Debug.Log("UNITY PLAYER damage="+amount+" health="+Health+" position="+Body.position);
#endif
            if(Health>0) return;
            Dead=true;
            if(Kind=="barrel") Game.QueueBlast(transform.position,1.45f,Epoch);
            else if(Kind=="enemy"||Kind=="player")
            {
                if(Kind=="player") Game.PlayerAlive=false; else Game.EnemyKilled();
                Game.Ragdoll(transform.position,Body.linearVelocity,Visuals.Hex(Kind=="player"?"273edc":"e53722"));
            }
            else if(Kind!="debris")
                for(int i=0;i<4;i++)
                {
                    var bit=Game.Spawn("debris",transform.position,new Vector2(.07f,.12f));
                    bit.Body.linearVelocity=new Vector2(Game.RandomRange(-1.7f,1.7f),Game.RandomRange(.5f,1.8f));
                }
            gameObject.SetActive(false);Destroy(gameObject);
        }
        void Detonate()
        {
            if(Dead) return;
            Dead=true; Game.QueueBlast(transform.position,1.12f,Epoch);
            gameObject.SetActive(false);Destroy(gameObject);
        }
    }
}
