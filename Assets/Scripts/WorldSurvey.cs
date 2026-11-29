using System;
using System.Collections;
using UnityEngine;
namespace SunsetState
{
    // -sunset-preview -sunset-survey [-sunset-out <folder>]: renders fixed street-level and aerial
    // frames of every region with in-game fog, so world density and seams can be compared between builds.
    public sealed partial class GameRoot
    {
        static string previewFolderOverride;
        static string Argument(string name){var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,name);return i>=0&&i+1<args.Length?args[i+1]:null;}
        static bool SurveyMode=>Array.IndexOf(Environment.GetCommandLineArgs(),"-sunset-survey")>=0;
        IEnumerator RunWorldSurvey()
        {
            previewFolderOverride=Argument("-sunset-out");
            var camera=Camera.main;RenderSettings.fog=true;camera.farClipPlane=3500;
            int pedestrians=FindObjectsByType<Pedestrian>(FindObjectsSortMode.None).Length,renderers=FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Length;
            Debug.Log("SUNSET_SURVEY_COUNTS cars="+Cars.Count+" pedestrians="+pedestrians+" entrances="+InteriorSystem.Entrances.Count+" renderers="+renderers+" startup="+Time.realtimeSinceStartup.ToString("F1"));
            SelectRole(0);Panel="";Time.timeScale=1;Wanted=0;
            IEnumerator Shot(string name,Vector3 from,Vector3 to,float fov=60)
            {Player.Teleport(new Vector3(from.x,from.y<40?from.y:2,from.z));camera.transform.position=from;camera.transform.LookAt(to);camera.fieldOfView=fov;yield return new WaitForSecondsRealtime(.6f);camera.transform.position=from;camera.transform.LookAt(to);yield return Snapshot(name);}
            yield return Shot("Survey_MainStreet",new Vector3(19,3.2f,-130),new Vector3(19,2,250));
            yield return Shot("Survey_Intersection",new Vector3(232,9,-170),new Vector3(200,0,-200));
            yield return Shot("Survey_Downtown",new Vector3(420,260,-560),new Vector3(0,0,0));
            yield return Shot("Survey_Suburb",new Vector3(-620,70,-760),new Vector3(-400,0,-400));
            yield return Shot("Survey_EdgeSouth",new Vector3(0,90,-900),new Vector3(0,40,-6000));
            yield return Shot("Survey_EdgeEast",new Vector3(4300,120,1000),new Vector3(9000,40,1000));
            yield return Shot("Survey_Bayport",StateBuilder.SanFierro+new Vector3(16,2.2f,-300),StateBuilder.SanFierro+new Vector3(16,1,300));
            yield return Shot("Survey_BayportAir",StateBuilder.SanFierro+new Vector3(300,220,-650),StateBuilder.SanFierro);
            yield return Shot("Survey_HighwayJoin",StateBuilder.SanFierro+new Vector3(40,30,-820),StateBuilder.SanFierro+new Vector3(0,0,-500));
            yield return Shot("Survey_Mirage",StateBuilder.LasVenturas+new Vector3(16,2.2f,-300),StateBuilder.LasVenturas+new Vector3(16,1,300));
            yield return Shot("Survey_District",StateBuilder.NorthDistrict+new Vector3(200,90,-380),StateBuilder.NorthDistrict);
            visaUntil=Time.realtimeSinceStartup+1200;FlyVice(true);Panel="";Time.timeScale=1;
            yield return Shot("Survey_CoralStreet",ViceCityIsland.Center+new Vector3(15,3,-500),ViceCityIsland.Center+new Vector3(15,2,200));
            yield return Shot("Survey_CoralAir",ViceCityIsland.Center+new Vector3(500,380,-1100),ViceCityIsland.Center);
            yield return Shot("Survey_CoralShore",ViceCityIsland.Center+new Vector3(-600,25,-980),ViceCityIsland.Center+new Vector3(0,0,-700));
            FlyVice(false);previewFolderOverride=null;Debug.Log("SUNSET_SURVEY_OK");
        }
    }
}
