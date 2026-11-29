using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SunsetState
{
    public sealed partial class GameRoot
    {
        IEnumerator CheckViceRegion(Action<bool> result)
        {
            try
            {
                CancelMission();if(Call!=null)EndCall(false);Wanted=0;SelectRole(0);
                StoryProgress[0]=7;ViceStoryProgress[0]=0;ViceJobsCompleted[0]=0;
                gpsDestination=WorldBuilder.Places[1].Position;mapFocused=true;
                visaUntil=Time.realtimeSinceStartup+1200;FlyVice(true);
                Require(OnVice&&!gpsDestination.HasValue&&!mapFocused&&ActiveMission==null,"Flight clears mainland objectives and focused map");
                Require(RegionMapWidth==2200&&RegionMapDepth==2200,"Island uses its own map extent");
                Require(ViceCityIsland.Contains(ConvenienceStores.Locations[3]),"Island shop must be created on supported island ground");
                var rect=new Rect(0,0,600,600);var center=MapPoint(rect,ViceCityIsland.Center);
                Require(Vector2.Distance(center,rect.center)<.01f,"Island map centered on Коралл-Бэй");
                CreateViceMap();Require(viceMap.width==512,"Dedicated island map texture");
                for(int role=0;role<18;role++)
                {
                    var titles=new HashSet<string>();
                    for(int chapter=0;chapter<ViceContracts.Chapters;chapter++)
                    {
                        RoleIndex=role;var job=MakeMission(chapter);var story=MakeStoryMission(role,chapter,0);
                        Require(job.Vice&&story.Vice&&titles.Add(job.Title),"Ten distinct island jobs per role");
                        Require(story.Title.Contains("Коралл-Бэй")&&story.Description.Contains("Отдельная островная история"),"Distinct island story text");
                        foreach(var point in job.Points)
                        {
                            Require(ViceCityIsland.Contains(point),"Island job never points to mainland");
                            Require(SpawnSafety.TryPlayerPosition(point,out Vector3 safe)&&Vector3.Distance(safe,point)<8,"Island mission point must be physically reachable: "+role+" / "+chapter+" / "+point);
                        }
                        foreach(var point in story.Points)Require(ViceCityIsland.Contains(point),"Island chapter never points to mainland");
                    }
                    Require(ViceCityIsland.Contains(RoleHome(role)),"Island role spawn");
                }
                RoleIndex=0;BeginStory(0);
                Require(activeViceStoryRole==0&&activeCampaignRole<0,"Story selection starts only island campaign");
                int steps=0;
                while(ActiveMission!=null&&steps++<5){Player.Teleport(ActiveMission.Points[Step]);hold=3.1f;UpdateMission();}
                Require(ActiveMission==null&&ViceStoryProgress[0]==1&&ViceJobsCompleted[0]==1&&StoryProgress[0]==7,"Island chapter pays and advances only island progress");
                AcceptMission(1);steps=0;
                while(ActiveMission!=null&&steps++<5){Player.Teleport(ActiveMission.Points[Step]);hold=3.1f;UpdateMission();}
                Require(ActiveMission==null&&ViceStoryProgress[0]==1&&ViceJobsCompleted[0]==2&&StoryProgress[0]==7,"Island job completes without changing either story; step="+Step+" chapters="+ViceStoryProgress[0]+" jobs="+ViceJobsCompleted[0]);
                Save();ViceStoryProgress[0]=0;ViceJobsCompleted[0]=0;StoryProgress[0]=0;
                Require(Load()&&ViceStoryProgress[0]==1&&ViceJobsCompleted[0]==2&&StoryProgress[0]==7,"Separate island progress survives save and load");
                gpsDestination=null;SetGps(StateBank.Entrance.Door,"Mainland bank");Require(!gpsDestination.HasValue,"Foreign region GPS rejected");
                Require(RoadNavigation.Route(ViceCityIsland.Center,Vector3.zero).Count==0,"No invented cross-ocean driving route");
                var route=RoadNavigation.Route(ViceCityIsland.Sites[0],ViceCityIsland.Sites[2]);Require(route.Count>3,"Island route follows road graph");
                foreach(var point in route)Require(ViceCityIsland.Contains(point),"Island route stays on island");
                EnterBuilding(ViceCityIsland.BankEntrance);Require(OnVice&&InBank,"Island interiors retain region and local bank");ExitBuilding();
                SelectRole(2);StartOperation(6);Require(Call!=null&&ViceCityIsland.Contains(Call.Point),"Bank response stays on island");EndCall(false);
                StartOperation(0);Require(Call!=null&&ViceCityIsland.Contains(Call.Point),"Shop response stays on island");EndCall(false);
                SelectRole(13);CapturePlayer();Require(OnVice&&Vector3.Distance(Player.Position,ViceCityIsland.Homes[13])<15,"Island arrest uses island detention");
                var escape=MakeViceStoryMission(13,9,1);Require(escape.Escape&&ViceCityIsland.Contains(escape.Points[2]),"Island prison escape stays local");
                SelectRole(0);gpsDestination=ViceCityIsland.Bank;FlyVice(false);
                Require(!OnVice&&!gpsDestination.HasValue&&ActiveMission==null&&RegionMapDepth==MainlandMapDepth,"Return flight restores mainland map and clears island objective");
                Require(MakeStoryMission(0,7,0).Title==StoryBook.Stories[0].Title(7)&&StoryProgress[0]==7,"Mainland chapter resumes independently");
                Debug.Log("SUNSET_VICE_SEPARATE_MAP_180_JOBS_180_CHAPTERS_PROGRESS_SAVE_GPS_FLIGHTS_OPERATIONS_OK");
            }
            catch(Exception e){Debug.LogError("SUNSET_SMOKE_FAILED "+e);result(false);}
            CancelMission();if(Call!=null)EndCall(false);if(InInterior)ExitBuilding();Player.Teleport(new Vector3(0,2,0));SelectRole(0);Wanted=0;Panel="";Time.timeScale=1;
            yield return null;
        }
    }
}
