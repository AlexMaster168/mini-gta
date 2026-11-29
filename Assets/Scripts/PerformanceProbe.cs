using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Unity.Profiling;
using UnityEngine;
using Debug=UnityEngine.Debug;
namespace SunsetState
{
    public sealed partial class GameRoot
    {
        IEnumerator RunPerformanceProbe()
        {
            Application.runInBackground=true;
            bool high=Array.IndexOf(Environment.GetCommandLineArgs(),"-sunset-perf-high")>=0;
            if(high){RuntimeSettings.Data.Quality=2;RuntimeSettings.Apply();}
            SelectRole(0);Panel="";Time.timeScale=1;Wanted=0;
            // Optional isolation switches: -sunset-perf-without shadows|pedestrians|blocks
            string without=Argument("-sunset-perf-without")??"";
            if(without.Contains("shadows"))QualitySettings.shadows=ShadowQuality.Disable;
            if(without.Contains("pedestrians"))foreach(var person in FindObjectsByType<Pedestrian>(FindObjectsSortMode.None))person.gameObject.SetActive(false);
            if(without.Contains("blocks"))foreach(var filter in FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))if(filter.name=="Merged street geometry")filter.gameObject.SetActive(false);
            Player.Teleport(new Vector3(0,2,0));
            var camera=Camera.main;camera.transform.position=new Vector3(8,6,-12);camera.transform.LookAt(new Vector3(0,1,25));
            // Hidden windows may stop presenting frames. Render explicitly and wait for the GPU
            // so the high-quality measurement includes real shadows, geometry and antialiasing.
            var target=new RenderTexture(Screen.width,Screen.height,24){antiAliasing=Mathf.Max(1,QualitySettings.antiAliasing)};target.Create();
            var pixel=new Texture2D(1,1,TextureFormat.RGB24,false);
            var renderCamera=new GameObject("Performance render camera").AddComponent<Camera>();renderCamera.CopyFrom(camera);renderCamera.enabled=false;renderCamera.targetTexture=target;
            int originalMask=camera.cullingMask;camera.cullingMask=0;
            void RenderFrame(){renderCamera.transform.SetPositionAndRotation(camera.transform.position,camera.transform.rotation);renderCamera.Render();RenderTexture.active=target;pixel.ReadPixels(new Rect(0,0,1,1),0,0,false);RenderTexture.active=null;}
            var output=new List<string>{"stage,median_ms,p95_ms,fps,draw_calls,main_thread_ms"};
            using(var draws=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count"))
            using(var main=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread"))
            {
                foreach(string stage in new[]{"menu","city_idle","driving","vice_idle","vice_driving"})
                {
                    Playing=stage!="menu";
                    if(stage.StartsWith("vice")&&!OnVice)
                    {visaUntil=Time.realtimeSinceStartup+1200;FlyVice(true);Player.Teleport(ViceCityIsland.Center);camera.transform.position=ViceCityIsland.Center+new Vector3(8,6,-12);camera.transform.LookAt(ViceCityIsland.Center+new Vector3(0,1,25));}
                    VehicleMotor car=null;
                    if(stage.Contains("driving"))
                    {car=WorldBuilder.SpawnCar(this,OnVice?ViceCityIsland.Center:new Vector3(0,2,0),"Performance drive",Color.gray,false,0);Player.Enter(car);car.TestControls=new Vector2(0,.6f);}
                    for(int i=0;i<15;i++){RenderFrame();yield return null;}
                    var samples=new List<double>();double drawTotal=0,mainTotal=0;long previous=Stopwatch.GetTimestamp();
                    for(int i=0;i<60;i++)
                    {
                        if(car){camera.transform.position=car.transform.position+new Vector3(8,6,-12);camera.transform.LookAt(car.transform.position+Vector3.up);}
                        RenderFrame();yield return null;
                        long now=Stopwatch.GetTimestamp();samples.Add((now-previous)*1000.0/Stopwatch.Frequency);previous=now;
                        drawTotal+=draws.Valid?draws.LastValue:0;mainTotal+=main.Valid?main.LastValue/1000000.0:0;
                    }
                    samples.Sort();double median=samples[30],p95=samples[56];
                    string row=FormattableString.Invariant($"{stage},{median:F2},{p95:F2},{1000/median:F1},{drawTotal/60:F0},{mainTotal/60:F2}");output.Add(row);Debug.Log("SUNSET_PERF "+row+" sleeping="+WorldSimulation.DormantVehicles);
                    if(car){Player.Teleport(OnVice?ViceCityIsland.Center:new Vector3(0,2,0));Cars.Remove(car);car.gameObject.SetActive(false);Destroy(car.gameObject);}
                }
            }
            Playing=false;
            camera.cullingMask=originalMask;renderCamera.targetTexture=null;Destroy(renderCamera.gameObject);target.Release();Destroy(target);Destroy(pixel);
            string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../..","Builds/Performance"));Directory.CreateDirectory(folder);
            string tag=Array.IndexOf(Environment.GetCommandLineArgs(),"-sunset-baseline")>=0?"baseline":"optimized";
            if(high)tag+="-high-"+Screen.width+"x"+Screen.height;
            File.WriteAllLines(Path.Combine(folder,tag+".csv"),output);
            Debug.Log("SUNSET_PERF_OK "+SystemInfo.graphicsDeviceName+" / "+Screen.width+"x"+Screen.height);
        }
    }
}
