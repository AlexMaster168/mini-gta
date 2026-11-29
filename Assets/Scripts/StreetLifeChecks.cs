using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace SunsetState
{
    public sealed partial class GameRoot
    {
        static readonly HashSet<string> BuildingNames=new HashSet<string>{"City building","City block","San Fierro townhouse","Casino district building"};
        IEnumerator CheckStreetLife(Action<bool> result)
        {
            void Fail(Exception e){Debug.LogError("SUNSET_SMOKE_FAILED "+e);result(false);}
            int pedestrians=FindObjectsByType<Pedestrian>(FindObjectsSortMode.None).Length,traffic=0;foreach(var c in Cars)if(c&&c.AmbientTraffic)traffic++;
            Debug.Log("STREET_LIFE buildings="+CityFill.Buildings+" lamps="+CityFill.Lamps+" traffic="+traffic+" pedestrians="+pedestrians+" caches="+StreetActivities.Caches.Count+" ramps="+StreetActivities.Ramps.Count+" cars="+Cars.Count);
            try
            {
                Require(CityFill.Buildings>900,"Cities must be densely built: "+CityFill.Buildings);
                Require(CityFill.Lamps>300,"Streets need lamps and furniture: "+CityFill.Lamps);
                Require(traffic>=90,"Lane traffic must populate every city: "+traffic);
                Require(pedestrians>=180,"Sidewalks must be busy: "+pedestrians);
                Require(StreetActivities.Caches.Count>=36&&StreetActivities.Ramps.Count>=10&&StreetActivities.Races.Length==4,"Free-roam activities must exist");
                // No generated building may stand on a road or sidewalk of the grid it belongs to.
                int checkedBuildings=0;
                foreach(var item in FindObjectsByType<WorldDestructible>(FindObjectsSortMode.None))
                {
                    if(!BuildingNames.Contains(item.name)||!item.Shape)continue;var b=item.Shape.bounds;
                    foreach(var g in CityFill.Grids)
                    {
                        float span=g.Half*g.Spacing;Vector3 local=b.center-g.Center;if(Mathf.Abs(local.x)>span||Mathf.Abs(local.z)>span)continue;
                        float band=g.RoadHalf+g.Walk-.05f;checkedBuildings++;
                        for(int i=-g.Half;i<=g.Half;i++){float line=i*g.Spacing;
                            Require(b.max.x-g.Center.x<line-band||b.min.x-g.Center.x>line+band,"Building on north-south street at "+b.center);
                            Require(b.max.z-g.Center.z<line-band||b.min.z-g.Center.z>line+band,"Building on east-west street at "+b.center);}
                    }
                }
                Require(checkedBuildings>600,"Street clearance must cover generated blocks: "+checkedBuildings);
            }
            catch(Exception e){Fail(e);}
            // Ambient traffic drives and keeps to the right lane around downtown.
            SelectRole(0);Panel="";Time.timeScale=1;Wanted=0;Player.Teleport(new Vector3(100,2,100));
            // Give the traffic pool time to gather cars around the player.
            yield return new WaitForSeconds(16);
            var watched=new List<VehicleMotor>();var start=new List<Vector3>();
            foreach(var c in Cars)if(c&&c.AmbientTraffic&&!c.SimulationDormant&&Vector3.Distance(c.transform.position,Player.Position)<300){watched.Add(c);start.Add(c.transform.position);}
            yield return new WaitForSeconds(8);
            try
            {
                int moved=0,onLane=0;
                for(int i=0;i<watched.Count;i++)
                {
                    var c=watched[i];if(!c)continue;Vector3 p=c.transform.position;if(Vector3.Distance(p,start[i])>12)moved++;
                    float dx=Mathf.Abs(p.x-Mathf.Round(p.x/200)*200),dz=Mathf.Abs(p.z-Mathf.Round(p.z/200)*200);
                    if(Mathf.Abs(dx-RoadFollower.Lane)<4.5f||Mathf.Abs(dz-RoadFollower.Lane)<4.5f||dx<14&&dz<14)onLane++;
                }
                Debug.Log("TRAFFIC_CHECK watched="+watched.Count+" moved="+moved+" onLane="+onLane);
                Require(watched.Count>=10,"Downtown must have awake traffic: "+watched.Count);
                Require(moved>=watched.Count*.6f,"Traffic must actually drive: "+moved+"/"+watched.Count);
                Require(onLane>=watched.Count*.75f,"Traffic must stay in lanes: "+onLane+"/"+watched.Count);
            }
            catch(Exception e){Fail(e);}
            // Caches pay once and survive a reload.
            try
            {
                int wallet=Money;CollectCache(0);Require(Money==wallet+250&&activities.Caches[0]==1&&!StreetActivities.CacheObjects[0].activeSelf,"Cache must pay and hide");
                wallet=Money;CollectCache(0);Require(Money==wallet,"Cache must pay only once");
                SaveActivities();activities.Caches[0]=0;LoadActivities(true);Require(activities.Caches[0]==1&&CachesFound==1,"Cache progress must persist");
                wallet=Money;int first=FinishStunt(0,40,2,true),second=FinishStunt(0,40,2,true);
                Require(first==second+750&&Money==wallet+first+second&&activities.Ramps[0]==1,"First ramp jump earns a bonus once");
                Require(FinishStunt(1,40,2,false)==0,"Crash landings earn nothing");
            }
            catch(Exception e){Fail(e);}
            // Carjacking without police nearby stays quiet; in front of a patrol it raises the wanted level.
            Player.Teleport(new Vector3(3500,2,-2000));var victim=WorldBuilder.SpawnCar(this,new Vector3(3505,2,-2000),"Городской автомобиль",Color.gray,true,0);victim.AmbientTraffic=true;
            yield return new WaitForSeconds(.5f);Player.Enter(victim);yield return null;yield return null;
            try{Require(Wanted==0&&!victim.AmbientTraffic,"Unwitnessed carjack must not add wanted level");}catch(Exception e){Fail(e);}
            Player.Exit();var patrol=WorldBuilder.SpawnCar(this,new Vector3(3520,2,-2010),"Patrol witness",Color.blue,false,0);patrol.Faction=1;
            var secondCar=WorldBuilder.SpawnCar(this,new Vector3(3490,2,-2000),"Городской автомобиль",Color.gray,true,0);secondCar.AmbientTraffic=true;
            yield return new WaitForSeconds(.5f);Player.Enter(secondCar);yield return null;yield return null;
            try{Require(Wanted==1,"Carjack in front of police must raise wanted level");}catch(Exception e){Fail(e);}
            Player.Exit();Wanted=0;ClearWantedResponse();if(pursuer){var old=pursuer;pursuer=null;DismissWantedCar(old);}
            foreach(var car in new[]{victim,patrol,secondCar}){Cars.Remove(car);Destroy(car.gameObject);}
            // A street race runs through every checkpoint and pays the finisher.
            var track=StreetActivities.Races[0];Player.Teleport(track.Points[0]+Vector3.up*2);
            var racer=WorldBuilder.SpawnCar(this,track.Points[0]+Vector3.up*1.2f,"Race check",Color.red,false,90,VehicleKind.Sport);
            yield return new WaitForSeconds(.5f);Player.Enter(racer);yield return null;
            {Vector3 grid=track.Points[0]+Vector3.up*1.2f;racer.transform.position=grid;racer.Body.position=grid;racer.Body.linearVelocity=Vector3.zero;yield return null;}
            bool started=false;try{started=NearbyRace()==0&&StartRace(0);Require(started&&RaceActive&&rivals.Count==3,"Race must start with three rivals: "+notice);}catch(Exception e){Fail(e);}
            if(started)
            {
                yield return new WaitForSeconds(3.3f);int wallet=Money;
                for(int i=1;i<track.Points.Length&&RaceActive;i++)
                {
                    Vector3 p=track.Points[i]+Vector3.up*1.2f;racer.transform.position=p;racer.Body.position=p;racer.Body.linearVelocity=Vector3.zero;
                    yield return null;yield return null;yield return null;
                }
                try{Require(!RaceActive&&Money>wallet&&activities.Best[0]>0&&rivals.Count==0,"Race must finish, pay, record a time and remove rivals");}catch(Exception e){Fail(e);}
            }
            if(Player.Vehicle)Player.Exit();Cars.Remove(racer);Destroy(racer.gameObject);
            // The island bridge is continuous drivable ground and its checkpoint sells the visa.
            try
            {
                Physics.SyncTransforms();
                for(float x=CoralBridge.LandStart+20;x<CoralBridge.RingEdge;x+=12)
                {
                    bool found=Physics.Raycast(new Vector3(x,6.5f,CoralBridge.Z+4),Vector3.down,out RaycastHit floor,15,~(1<<2),QueryTriggerInteraction.Ignore);
                    Require(found&&Mathf.Abs(floor.point.y-CoralBridge.Height(x))<.45f,"Bridge surface must be continuous at x="+x+" hit="+(found?floor.collider.name+" "+floor.point.y:"none"));
                }
                visaUntil=0;Player.Teleport(CoralBridge.Checkpoint+Vector3.left*6+Vector3.up*1.5f);Require(TryTravelAction()&&Panel=="travel","Bridge checkpoint must offer the visa");Panel="";Time.timeScale=1;
            }
            catch(Exception e){Fail(e);}
            Debug.Log("SUNSET_STREET_LIFE_TRAFFIC_LANES_DENSITY_CACHES_STUNTS_CARJACK_RACE_BRIDGE_OK");
        }
    }
}
