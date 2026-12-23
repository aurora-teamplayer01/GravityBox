using UnityEngine;
using static UnityEngine.Mathf;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        enum Aid { None, Power, Shield, Oxygen, Checkpoint }
        // The opening rooms have no Tank. These points sit on swept flight
        // arcs in lane millimetres, above the floor, away from the cure pill.
        static readonly Vector2[] BoostMm={
            default,default,new(120,715),new(575,-245),new(-64,-226),
            new(-944,-146),new(32,-165),new(50,-42),new(800,-65),new(-1340,-620)
        };
        static readonly int[] BeforeBoost={0,0,0,5,0,0,0,0,2,4};
        static Aid FirstAid(int room)=>room switch {
            3 or 4 or 9 or 10=>Aid.Power,
            5 or 6 or 7 or 8=>Aid.Shield,
            _=>Aid.None
        };

        // One-based route numbers, 0 means no socket. Earlier power and
        // shield sockets precede a hazard; backups are on the common route.
        // A shield refill replaces spent plates, it never stacks past three.
        readonly struct Sockets {
            public readonly int Power,Shield,Backup,Refill;
            public readonly ulong Lasers;
            public Sockets(int power,int shield,int backup,int refill,params int[] lasers){
                Power=power;Shield=shield;Backup=backup;Refill=refill;
                Lasers=0;
                foreach(var pad in lasers)Lasers|=1UL<<(pad-1);
            }
        }
        // C03–10, Ad Lab. These are horizontal surfaces on the route, not
        // arbitrary points on a recorded flight. C09 has a separate rest.
        static readonly Sockets[] EarlyPads={
            default,default,new(3,0,0,0),new(2,0,0,0),new(0,1,0,0),
            new(4,3,0,0),new(2,1,0,0),new(2,1,0,0),new(3,0,0,0),new(5,0,0,0)
        };
        static readonly Sockets[] BoostLayout={
            // power, shield, second chance, recharge, then laser platforms
            new(4,2,13,16,9,17,24),        // 21. Never use a fork, lift or save for a laser
            new(4,2,13,16,8,19,25),
            new(4,3,15,17,8,23,26),
            new(4,3,12,16,8,18,25,28),
            new(5,3,14,17,9,19,25,29),
            new(4,2,12,14,8,18,26,30),
            new(4,2,13,15,9,19,26,30),
            new(3,5,15,19,9,13,21,27,32),
            new(4,2,11,18,16,22,28,32,34),
            new(3,5,9,22,7,24,26,29,31,34),
            // C31–40. Common, stationary ledges only.
            new(4,2,18,23,9,16,24,28,33,37),
            new(4,2,19,24,5,11,15,23,27,32,38),
            new(4,2,19,25,9,13,21,26,30,34,39),
            new(4,2,19,25,8,12,15,21,26,30,35,40),
            new(4,2,19,26,9,13,18,24,29,31,36,41),
            new(4,2,20,26,14,16,22,24,28,32,38,42),
            new(4,2,20,26,15,19,25,29,32,36,39,43),
            new(4,2,21,28,5,11,14,17,24,30,33,40,44),
            new(4,2,20,27,12,17,18,29,33,38,40,43,46),
            new(4,2,22,31,6,10,17,20,32,37,41,43,46,47)
        };
#if UNITY_EDITOR
        // Fail while authoring, before a player can be offered a three-second
        // wait on a fuse, on a moving platform or on only one fork.
        public static void CheckFieldRoute(GlassCircuit c){
            if(c.Free){c.Free.CheckSupplies(c);return;}
            var t=c.Tank;
            if(!t || t.Poles==null || t.Poles.Length==0)return;
            int room=t.Number,count=t.Marks.Length;
            var sockets=BoostLayout[room-21];
            if(count>63 || (sockets.Lasers>>count)!=0)
                throw new System.InvalidOperationException($"C{room} invalid landing mask");
            ulong used=0;
            void Reserve(int n,string reason){
                int i=n-1;
                if(i<0 || i>=count || ((used>>i)&1)!=0 || t.HasAlt(i) ||
                   t.Marks[i].Car>=0 || t.Marks[i].Amber || c.Normals[i].y<.99f ||
                   t.Marks[i].Kind is "brush" or "fan" or "jet")
                    throw new System.InvalidOperationException($"C{room} M{n} unsafe {reason}");
                used|=1UL<<i;
            }
            Reserve(sockets.Power,"power");
            Reserve(sockets.Shield,"shield");
            Reserve(sockets.Backup,"power reserve");
            Reserve(sockets.Refill,"shield refill");
            if(t.Flooded)Reserve(1,"oxygen");
            Reserve(t.RecallPad(c)+1,"checkpoint");
            for(int j=0;j<3;j++){
                string key=FoundryStarKeys[room-21,j];
                Reserve(System.Array.FindIndex(t.Marks,a=>a.Key==key)+1,"star");
            }
            for(int i=0;i<count;i++){
                if(t.HasAlt(i) && Abs(t.AltPoints[i].y-c.Points[i].y)<.300f)
                    throw new System.InvalidOperationException($"C{room} M{i+1} fork headroom");
                if((sockets.Lasers&(1UL<<i))==0)continue;
                Reserve(i+1,"laser");
                if(t.Marks[i].Air)throw new System.InvalidOperationException($"C{room} laser on recovery");
            }
            Debug.Log($"PET_FIELD C{room} pads={count} poles={t.Poles.Length} recall={t.RecallPad(c)+1} sockets=ok");
        }
#endif
        // Earliest contact on a sweep. Projecting to the nearest point alone
        // cannot resolve "hit the bug first" and "caught the filter first".
        static float BoostTouch(Vector2 from,Vector2 to,Vector2 centre,float reach){
            Vector2 d=to-from, offset=from-centre;
            float c=offset.sqrMagnitude-reach*reach;
            if(c<=0)return 0;
            float a=d.sqrMagnitude,b=Vector2.Dot(d,offset);
            if(a<=.00000001f || b>=0)return float.PositiveInfinity;
            float delta=b*b-a*c;
            if(delta<0)return float.PositiveInfinity;
            float t=(-b-Sqrt(delta))/a;
            return t<=1 ? Max(0,t) : float.PositiveInfinity;
        }
    }
}
