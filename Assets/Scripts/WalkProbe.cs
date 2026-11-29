using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace SunsetState
{
    // -sunset-preview -sunset-walk-probe: walks the hero through every headquarters yard with the real
    // follow camera and reports camera snaps, height jumps, embedding rescues and twitching parked cars.
    public sealed partial class GameRoot
    {
        static bool WalkProbeMode=>Array.IndexOf(Environment.GetCommandLineArgs(),"-sunset-walk-probe")>=0;
        IEnumerator RunWalkProbe()
        {
            Application.runInBackground=true;SelectRole(0);Panel="";Time.timeScale=1;Wanted=0;Playing=true;
            var camera=Camera.main;var follow=camera.GetComponent<FollowCamera>();follow.enabled=true;camera.farClipPlane=3500;RenderSettings.fog=true;
            var spots=new List<(string name,Vector3 start)>{("street",new Vector3(19,1,-60))};
            for(int i=0;i<WorldBuilder.Places.Count;i++)if(i!=13)spots.Add((i+":"+WorldBuilder.Places[i].Name,WorldBuilder.Places[i].Position+new Vector3(-12,1,4)));
            var paths=new[]{new Vector2(0,1),new Vector2(1,0),new Vector2(0,-1),new Vector2(-1,0)};
            for(int role=0;role<Roles.Length;role++)if(role==0||role==1||role==2||role==9||role==16)spots.Add(("interior:"+role,new Vector3(float.NaN,role,0)));
            foreach(var spot in spots)
            {
                if(float.IsNaN(spot.start.x))
                {
                    int role=(int)spot.start.y;SelectRole(role);Panel="";Time.timeScale=1;BuildingEntrance hq=null;foreach(var entry in InteriorSystem.Entrances)if(entry.Role==role){hq=entry;break;}
                    EnterBuilding(hq);Physics.SyncTransforms();yield return new WaitForSeconds(.6f);
                }
                else{if(InInterior)ExitBuilding();Player.Teleport(spot.start);yield return new WaitForSeconds(.6f);}
                int rescues=PlayerMotor.EmbeddedRescues,snaps=0,hops=0,frames=0;float camTravel=0,worst=0;var blockers=new Dictionary<string,int>();
                float lastDist=Vector3.Distance(camera.transform.position,Player.Position),lastY=Player.Position.y;var parked=Cars.Where(c=>c&&!c.Traffic&&!c.Driver&&Vector3.Distance(c.transform.position,spot.start)<60).ToList();var parkedStart=parked.Select(c=>c.transform.position).ToList();
                var frameTimes=new List<float>();
                foreach(var dir in paths)
                {
                    Player.TestMove=dir;
                    for(float t=0;t<2.5f;t+=Time.deltaTime)
                    {
                        yield return null;frames++;frameTimes.Add(Time.unscaledDeltaTime);
                        float d=Vector3.Distance(camera.transform.position,Player.Position),dy=Mathf.Abs(Player.Position.y-lastY);
                        float jump=Mathf.Abs(d-lastDist);camTravel+=jump;worst=Mathf.Max(worst,jump);if(jump>.35f)snaps++;if(dy>.12f&&dy<5)hops++;
                        lastDist=d;lastY=Player.Position.y;
                        var focus=Player.Position+Vector3.up*1.5f;var back=-camera.transform.forward;
                        foreach(var hit in Physics.SphereCastAll(focus,.25f,back,7,~(1<<2),QueryTriggerInteraction.Ignore)){if(hit.transform.IsChildOf(Player.transform))continue;string n=hit.collider.name;blockers[n]=blockers.TryGetValue(n,out int c)?c+1:1;}
                    }
                }
                Player.TestMove=null;
                float moved=0;for(int i=0;i<parked.Count;i++)if(parked[i])moved=Mathf.Max(moved,Vector3.Distance(parked[i].transform.position,parkedStart[i]));
                frameTimes.Sort();float median=frameTimes.Count>0?frameTimes[frameTimes.Count/2]*1000:0,p95=frameTimes.Count>0?frameTimes[(int)(frameTimes.Count*.95f)]*1000:0;
                string top=string.Join(", ",blockers.OrderByDescending(b=>b.Value).Take(5).Select(b=>b.Key+"×"+b.Value));
                Debug.Log(FormattableString.Invariant($"SUNSET_WALK {spot.name} frames={frames} median={median:F1}ms p95={p95:F1}ms camSnaps={snaps} camTravel={camTravel:F1} worst={worst:F2} hops={hops} rescues={PlayerMotor.EmbeddedRescues-rescues} parkedDrift={moved:F2} blockers=[{top}]"));
            }
            Playing=false;Debug.Log("SUNSET_WALK_OK");
        }
    }
}
