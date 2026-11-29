using UnityEngine;
namespace SunsetState
{
    // Drives a vehicle along the shared road graph: keeps the right lane, turns at junctions,
    // slows for corners and obstacles, and backs out when stuck. Used by ambient traffic,
    // fleeing mission targets and police units that have lost direct sight of the player.
    public sealed class RoadFollower
    {
        public enum Mode { Cruise, Flee, Seek }
        readonly VehicleMotor car;
        int from=-1,to=-1,next=-1;
        float stuck,reverse,lost,queued,overtake;
        public Mode Behaviour=Mode.Cruise;
        public Vector3 Goal;
        public const float Lane=6;
        public RoadFollower(VehicleMotor vehicle){car=vehicle;}
        // Lanes obstructed by static geometry (yard fences, parked service fleets) are avoided by AI drivers.
        static readonly System.Collections.Generic.Dictionary<long,bool> blocked=new System.Collections.Generic.Dictionary<long,bool>();
        static bool synced;
        public static void ResetLanes(){blocked.Clear();synced=false;}
        public static bool Blocked(int a,int b)
        {
            long key=(long)a*100000+b;if(blocked.TryGetValue(key,out bool value))return value;
            if(!synced){Physics.SyncTransforms();synced=true;}
            Vector3 pa=RoadNavigation.NodePosition(a),pb=RoadNavigation.NodePosition(b),dir=pb-pa;float len=dir.magnitude;dir/=Mathf.Max(.01f,len);Vector3 right=Vector3.Cross(Vector3.up,dir);
            value=false;var rotation=Quaternion.LookRotation(dir);
            for(float s=6;s<len-6&&!value;s+=5)
            {
                Vector3 c=pa+dir*s+right*Lane;float ground=0;
                if(Physics.Raycast(new Vector3(c.x,40,c.z),Vector3.down,out RaycastHit floor,60,~(1<<2),QueryTriggerInteraction.Ignore)&&floor.normal.y>.9f&&floor.point.y<2)ground=floor.point.y;
                foreach(var hit in Physics.OverlapBox(new Vector3(c.x,ground+1.3f,c.z),new Vector3(1.1f,.8f,2.4f),rotation,~(1<<2),QueryTriggerInteraction.Ignore))
                {
                    if(hit is CharacterController||hit.bounds.max.y<ground+.55f)continue;
                    var vehicle=hit.GetComponentInParent<VehicleMotor>();if(vehicle&&vehicle.AmbientTraffic)continue;
                    value=true;break;
                }
            }
            blocked[key]=value;return value;
        }
        public bool HasRoad=>from>=0&&to>=0;
        public Vector3 Heading=>HasRoad?(RoadNavigation.NodePosition(to)-RoadNavigation.NodePosition(from)).normalized:car.transform.forward;

        public void Acquire()
        {
            if(RoadNavigation.NodeCount==0)return;
            Vector3 p=car.transform.position;p.y=0;Vector3 forward=car.transform.forward;forward.y=0;forward.Normalize();
            int center=RoadNavigation.NearestNode(p);float best=float.MaxValue;
            // Consider every edge touching the nearest junction and its neighbours.
            foreach(int a in Candidates(center))foreach(int b in RoadNavigation.Neighbors(a))
            {
                Vector3 pa=RoadNavigation.NodePosition(a),pb=RoadNavigation.NodePosition(b),dir=(pb-pa);float len=dir.magnitude;if(len<1)continue;dir/=len;
                float t=Mathf.Clamp(Vector3.Dot(p-pa,dir),0,len);float distance=Vector3.Distance(p,pa+dir*t+Vector3.Cross(Vector3.up,dir)*Lane);
                float score=distance-Vector3.Dot(dir,forward)*12+(Blocked(a,b)?500:0);
                if(score<best){best=score;from=a;to=b;}
            }
            next=Choose(from,to);
        }
        static System.Collections.Generic.IEnumerable<int> Candidates(int center){yield return center;foreach(int n in RoadNavigation.Neighbors(center))yield return n;}
        int Choose(int previous,int current)
        {
            var options=RoadNavigation.Neighbors(current);if(options.Count==0)return previous;
            Vector3 here=RoadNavigation.NodePosition(current),incoming=(here-RoadNavigation.NodePosition(previous)).normalized;
            int pick=-1;float best=float.MinValue;
            foreach(int option in options)
            {
                if(option==previous && options.Count>1)continue;
                if(Blocked(current,option))continue;
                Vector3 there=RoadNavigation.NodePosition(option),dir=(there-here).normalized;
                float score;
                if(Behaviour==Mode.Flee)score=Vector3.Distance(there,Goal)+Random.Range(0,140f);
                else if(Behaviour==Mode.Seek)score=-Vector3.Distance(there,Goal)+Random.Range(0,25f);
                else score=Vector3.Dot(dir,incoming)*.9f+Random.value*1.4f;
                if(score>best){best=score;pick=option;}
            }
            return pick<0?previous:pick;
        }
        void Advance(){from=to;to=next;next=Choose(from,to);}

        // Returns throttle/steer for StepWheels-style control. cruise is in km/h.
        public Vector2 Steer(float cruise,int depth=0)
        {
            if(!HasRoad)Acquire();if(!HasRoad||depth>3)return Vector2.zero;
            float dt=Time.fixedDeltaTime,speed=car.Speed;
            Vector3 p=car.transform.position;p.y=0;
            Vector3 a=RoadNavigation.NodePosition(from),b=RoadNavigation.NodePosition(to);
            Vector3 dir=b-a;float len=dir.magnitude;dir/=Mathf.Max(.01f,len);Vector3 right=Vector3.Cross(Vector3.up,dir);
            float t=Vector3.Dot(p-a,dir),lateral=Vector3.Dot(p-a,right);
            if(t>len-7){Advance();return Steer(cruise,depth+1);}
            if(Mathf.Abs(lateral)>40||t<-40){lost+=dt;if(lost>1){lost=0;Acquire();}}else lost=0;
            Vector3 c=RoadNavigation.NodePosition(next),nextDir=(c-b).normalized;if(nextDir.sqrMagnitude<.01f)nextDir=-dir;
            float turn=Vector3.Angle(dir,nextDir),remaining=len-t;
            if(len>350)cruise=Mathf.Max(cruise,Behaviour==Mode.Cruise?72:cruise);
            if(turn>30&&remaining<40)cruise=Mathf.Min(cruise,Behaviour==Mode.Cruise?20:38);
            // While overtaking a stopped obstacle the car runs along the centre line, then returns to its lane.
            float lane=overtake>0?-1.2f:Lane;if(overtake>0)overtake-=dt;
            float look=7+speed*.22f;Vector3 target;
            if(t+look<=len)target=a+dir*(t+look)+right*lane;
            else{float over=t+look-len;target=b+nextDir*Mathf.Max(over,2)+Vector3.Cross(Vector3.up,nextDir)*Lane;}
            Vector3 local=car.transform.InverseTransformPoint(new Vector3(target.x,car.transform.position.y,target.z));
            float steer=Mathf.Clamp(Mathf.Atan2(local.x,local.z)*Mathf.Rad2Deg/26,-1,1);
            float desired=cruise;
            Vector3 probeDir=new Vector3(target.x-p.x,0,target.z-p.z).normalized;if(probeDir.sqrMagnitude<.01f)probeDir=car.transform.forward;
            Vector3 origin=car.transform.position+Vector3.up*.9f+car.transform.forward*(car.Dimensions.z*.5f+.6f);
            if(Physics.SphereCast(origin,.9f,probeDir,out RaycastHit hit,4+speed*.32f,~(1<<2),QueryTriggerInteraction.Ignore) && hit.normal.y<.7f && !hit.transform.IsChildOf(car.transform))
            {
                desired=Mathf.Min(desired,Mathf.Max(0,(hit.distance-2.5f)*3.2f));
                // Queued behind something that is not moving (abandoned car, debris): pull out and pass it.
                var body=hit.rigidbody;bool still=!(hit.collider is CharacterController)&&(!body||body.isKinematic||body.linearVelocity.magnitude<1);
                if(still&&speed<2&&remaining>25){queued+=dt;if(queued>3){queued=0;overtake=5;}}else queued=0;
            }
            else queued=0;
            float throttle=Mathf.Clamp((desired-speed)/9,-1,.85f);
            if(desired<1&&speed<2)throttle=0;
            if(reverse>0){reverse-=dt;return new Vector2(-steer,-.6f);}
            if(desired>8&&speed<1.5f){stuck+=dt;if(stuck>3){stuck=0;reverse=1.7f;}}else stuck=Mathf.Max(0,stuck-dt);
            return new Vector2(steer,throttle);
        }
        // Puts the car back on its lane at the start of the current edge; used for unseen stuck traffic.
        public void Respawn()
        {
            if(!HasRoad)return;Vector3 a=RoadNavigation.NodePosition(from),b=RoadNavigation.NodePosition(to),dir=(b-a).normalized;
            Vector3 spot=a+dir*18+Vector3.Cross(Vector3.up,dir)*Lane;
            if(!SpawnSafety.VehicleSpace(new Vector3(spot.x,car.transform.position.y,spot.z),car.Dimensions,Quaternion.LookRotation(dir),car))return;
            var body=car.Body;spot.y=Mathf.Max(car.transform.position.y,.5f)+.6f;
            car.transform.SetPositionAndRotation(spot,Quaternion.LookRotation(dir));body.position=spot;body.rotation=car.transform.rotation;body.linearVelocity=dir*5;body.angularVelocity=Vector3.zero;
        }
    }
    public sealed partial class VehicleMotor
    {
        RoadFollower road;float trafficIdle;
        public bool AmbientTraffic;
        public RoadFollower Road=>road??=new RoadFollower(this);
        Vector2 TrafficControls()
        {
            var controls=Road.Steer(Kind==VehicleKind.Truck||Kind==VehicleKind.Bus?34:42);
            // Traffic that has been wedged for a long time out of the player's sight is quietly reset.
            if(Speed<1.5f)trafficIdle+=Time.fixedDeltaTime;else trafficIdle=0;
            if(trafficIdle>18){trafficIdle=0;var game=GameRoot.Instance;if(game&&game.Player&&Vector3.Distance(game.Player.Position,transform.position)>90)Road.Respawn();}
            return controls;
        }
        // Police and chase units: drive straight at a visible nearby target, otherwise follow streets toward it.
        public Vector2 ChaseControls(Vector3 target,float topSpeed)
        {
            Vector3 delta=target-transform.position;delta.y=0;float distance=delta.magnitude;
            bool sight=false;
            if(distance<75)
            {
                if(!Physics.Linecast(transform.position+Vector3.up*1.2f,target+Vector3.up*1.2f,out RaycastHit hit,~(1<<2),QueryTriggerInteraction.Ignore))sight=true;
                else sight=hit.collider.attachedRigidbody||hit.collider is CharacterController;
            }
            if(sight||RoadNavigation.NodeCount==0)
            {
                Vector3 local=transform.InverseTransformDirection(delta);float angle=Mathf.Atan2(local.x,local.z)*Mathf.Rad2Deg;
                return new Vector2(Mathf.Clamp(angle/35,-1,1),distance>9?(Speed<topSpeed?.85f:0):Speed>3?-1:0);
            }
            if(Road.Behaviour!=RoadFollower.Mode.Seek){Road.Behaviour=RoadFollower.Mode.Seek;Road.Acquire();}
            Road.Goal=target;return Road.Steer(topSpeed);
        }
        public Vector2 FleeControls(Vector3 threat,float topSpeed)
        {
            if(Road.Behaviour!=RoadFollower.Mode.Flee){Road.Behaviour=RoadFollower.Mode.Flee;Road.Acquire();}
            Road.Goal=threat;return Road.Steer(topSpeed);
        }
    }
}
namespace SunsetState
{
    // Keeps ambient traffic around the player: sleeping cars far away are quietly moved to free lanes
    // near the player but out of sight, so any street has traffic with a fixed pool of vehicles.
    public static class TrafficPool
    {
        static readonly System.Collections.Generic.List<int[]> edges=new System.Collections.Generic.List<int[]>(),local=new System.Collections.Generic.List<int[]>();
        static float next;
        public const int Nearby=16;
        public static void Update(GameRoot game)
        {
            if(Time.time<next||!game.Player)return;next=Time.time+1.5f;
            if(edges.Count==0)for(int a=0;a<RoadNavigation.NodeCount;a++)foreach(int b in RoadNavigation.Neighbors(a))if(!RoadFollower.Blocked(a,b))edges.Add(new[]{a,b});
            for(int moved=0;moved<3;moved++)if(!Relocate(game))break;
        }
        static bool Relocate(GameRoot game)
        {
            Vector3 player=game.Player.Position;float wake=WorldSimulation.WakeRadius;int near=0;VehicleMotor spare=null;float spareDistance=0;
            foreach(var car in game.Cars)
            {
                if(!car||!car.AmbientTraffic||car.Driver)continue;float d=Vector3.Distance(car.transform.position,player);
                if(d<wake)near++;else if(d>wake+150&&(car.SimulationDormant||!RuntimeSettings.Data.LimitAmbient)&&d>spareDistance){spare=car;spareDistance=d;}
            }
            if(near>=Nearby||!spare)return false;
            var camera=Camera.main;local.Clear();
            foreach(var edge in edges){Vector3 m=(RoadNavigation.NodePosition(edge[0])+RoadNavigation.NodePosition(edge[1]))*.5f;if(Mathf.Abs(m.x-player.x)<wake+120&&Mathf.Abs(m.z-player.z)<wake+120)local.Add(edge);}
            if(local.Count==0)return false;
            for(int attempt=0;attempt<12;attempt++)
            {
                var e=local[Random.Range(0,local.Count)];Vector3 a=RoadNavigation.NodePosition(e[0]),b=RoadNavigation.NodePosition(e[1]);
                Vector3 dir=(b-a).normalized;float len=Vector3.Distance(a,b);Vector3 p=a+dir*Random.Range(25,len-25)+Vector3.Cross(Vector3.up,dir)*RoadFollower.Lane;
                float d=Vector3.Distance(new Vector3(p.x,0,p.z),new Vector3(player.x,0,player.z));if(d<110||d>wake-20)continue;
                if(camera&&Vector3.Dot(camera.transform.forward,(p-camera.transform.position).normalized)>.2f&&d<220)continue;
                if(!Physics.Raycast(new Vector3(p.x,40,p.z),Vector3.down,out RaycastHit floor,60,~(1<<2),QueryTriggerInteraction.Ignore)||floor.normal.y<.9f||floor.point.y>1)continue;
                p.y=floor.point.y+.6f;var rotation=Quaternion.LookRotation(dir);
                if(!SpawnSafety.VehicleSpace(p,spare.Dimensions,rotation,spare))continue;
                spare.Relocate(p,rotation);return true;
            }
            return false;
        }
    }
    public sealed partial class VehicleMotor
    {
        public void Relocate(Vector3 position,Quaternion rotation)
        {
            transform.SetPositionAndRotation(position,rotation);if(Body){Body.position=position;Body.rotation=rotation;}
            road=null;trafficIdle=0;RefreshSimulationBudget(true);if(Body&&!Body.isKinematic){Body.linearVelocity=rotation*Vector3.forward*6;Body.angularVelocity=Vector3.zero;}
        }
    }
}
