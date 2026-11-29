using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Random=UnityEngine.Random;
namespace SunsetState
{
    // Free-roam activities that give the open world something to do between story missions:
    // hidden caches, stunt ramps, street races against AI rivals and car export contracts.
    [Serializable] public sealed class ActivityData{public int Version=1;public int[] Caches=new int[0];public int[] Ramps=new int[0];public float[] Best=new float[0];public int Exports,Stunts,Wins;public int[] Encounters=new int[0];public int Finale,FinaleChoice;}
    public sealed class RaceTrack{public string Name;public Vector3[] Points;public float Gold,Silver;public int Reward;}
    public sealed class StuntRamp{public Vector3 Lip,Direction;}
    public static class StreetActivities
    {
        public static readonly List<Vector3> Caches=new List<Vector3>();
        public static readonly List<GameObject> CacheObjects=new List<GameObject>();
        public static readonly List<StuntRamp> Ramps=new List<StuntRamp>();
        public static RaceTrack[] Races=new RaceTrack[0];
        public static readonly Vector3 MainDrop=new Vector3(-832,0,100);
        public static Vector3 ViceDrop=>ViceCityIsland.Center+new Vector3(-770,-1,-300);
        static Vector3 V(Vector3 origin,float x,float z,float y=0)=>new Vector3(origin.x+x,y,origin.z+z);
        public static void Build(GameRoot game,Transform root)
        {
            Ramps.Clear();Physics.SyncTransforms();
            var sf=StateBuilder.SanFierro;var lv=StateBuilder.LasVenturas;var vice=ViceCityIsland.Center;
            Ramp(root,new Vector3(400,0,-896),Vector3.back);Ramp(root,new Vector3(-400,0,-896),Vector3.back);
            Ramp(root,new Vector3(896,0,400),Vector3.right);Ramp(root,new Vector3(-400,0,896),Vector3.forward);
            Ramp(root,V(lv,50,600,.07f),Vector3.forward);Ramp(root,V(sf,150,620,.07f),Vector3.forward);
            Ramp(root,V(StateBuilder.DesertAirfield,500,-450),Vector3.forward);Ramp(root,V(StateBuilder.EastPort,160,-412),Vector3.back);
            Ramp(root,V(StateBuilder.NorthDistrict,0,412),Vector3.forward);Ramp(root,V(StateBuilder.WestVillage,-160,-412),Vector3.back);
            Vector3 a=StateBuilder.Routes[1][1],b=StateBuilder.Routes[1][2],dir=(b-a).normalized;Ramp(root,a+(b-a)*.45f+Vector3.Cross(Vector3.up,dir)*24-Vector3.up*a.y,dir);
            Ramp(root,V(vice,-500,800,.25f),Vector3.right);Ramp(root,V(vice,300,-810,.25f),Vector3.left);
            Races=new[]{
                Track("Южный объезд",1600,new Vector3(-600,0,-800),new Vector3(800,0,-800),new Vector3(800,0,0),new Vector3(1400,0,0),new Vector3(2300,0,1480),new Vector3(2300,0,1720)),
                Track("Кольцо Сан-Карло",1100,V(sf,-320,-320),V(sf,320,-320),V(sf,320,320),V(sf,-320,320),V(sf,-320,-320)),
                Track("Неоновая полоса",1200,V(lv,-480,-480),V(lv,-480,480),V(lv,0,480),V(lv,0,-480),V(lv,480,-480),V(lv,480,480)),
                Track("Коралловое кольцо",1500,V(vice,722,0),V(vice,722,722),V(vice,-722,722),V(vice,-722,-722),V(vice,722,-722),V(vice,722,-10))};
            foreach(var race in Races)
            {
                Vector3 start=race.Points[0],next=race.Points[1],heading=(next-start).normalized;float ground=Ground(start);
                for(int i=0;i<6;i++)WorldBuilder.Box("Race start grid",new Vector3(start.x,ground+.08f,start.z)+heading*(i*1.6f-4)+Vector3.Cross(Vector3.up,heading)*(i%2==0?-2:2),new Vector3(2,.02f,2),i%2==0?Color.white:new Color(.08f,.08f,.08f),root,false);
                var post=WorldBuilder.Box("Race banner post",new Vector3(start.x,ground+3,start.z)+Vector3.Cross(Vector3.up,heading)*15,new Vector3(.3f,6,.3f),Color.white,root);
                InteriorSystem.Label(post.transform.position+Vector3.up*3.6f,"ГОНКА · "+race.Name.ToUpper()+" · ENTER",root,.06f);
            }
            Garage(root,MainDrop,"ЭКСПОРТ · ПРИЁМ МАШИН");Garage(root,ViceDrop+Vector3.up*.25f,"ЭКСПОРТ · КОРАЛЛ-БЭЙ");
            CityFill.Reserve(MainDrop,new Vector2(26,26));CityFill.Reserve(ViceDrop,new Vector2(26,26));
        }
        static float Ground(Vector3 p)=>ViceCityIsland.Contains(p)?.25f:Vector3.Distance(p,StateBuilder.SanFierro)<900||Vector3.Distance(p,StateBuilder.LasVenturas)<900?.07f:0;
        static RaceTrack Track(string name,int reward,params Vector3[] points)
        {
            float length=0;for(int i=1;i<points.Length;i++)length+=Vector3.Distance(points[i-1],points[i]);
            return new RaceTrack{Name=name,Points=points,Gold=length/30f,Silver=length/23f,Reward=reward};
        }
        static void Ramp(Transform root,Vector3 lip,Vector3 dir)
        {
            dir.y=0;dir.Normalize();const float length=14,pitch=14;float rise=Mathf.Sin(pitch*Mathf.Deg2Rad)*length;
            Vector3 center=lip-dir*(length*.5f*Mathf.Cos(pitch*Mathf.Deg2Rad))+Vector3.up*(rise*.5f-.29f);
            if(Physics.CheckBox(center+Vector3.up*1.5f,new Vector3(5,1.4f,8),Quaternion.LookRotation(dir),~(1<<2),QueryTriggerInteraction.Ignore))return;
            var ramp=WorldBuilder.Box("Stunt ramp",center,new Vector3(8,.6f,length),new Color(.95f,.55f,.15f),root);ramp.transform.rotation=Quaternion.LookRotation(dir)*Quaternion.Euler(-pitch,0,0);
            var stripe=WorldBuilder.Box("Ramp stripe",Vector3.zero,new Vector3(.8f,.62f,length),new Color(.1f,.1f,.1f),null,false);stripe.transform.SetParent(ramp.transform,false);stripe.transform.localPosition=new Vector3(0,.01f,0);stripe.transform.localScale=new Vector3(.12f,1.02f,1);stripe.transform.SetParent(root,true);
            foreach(int side in new[]{-1,1})WorldBuilder.Box("Ramp support",lip-dir*1.2f+Vector3.Cross(Vector3.up,dir)*side*3.4f+Vector3.up*(rise*.5f-.2f),new Vector3(.4f,rise,.4f),new Color(.3f,.3f,.3f),root,false);
            Ramps.Add(new StuntRamp{Lip=lip,Direction=dir});CityFill.Reserve(center,new Vector2(18,22));
        }
        static void Garage(Transform root,Vector3 at,string title)
        {
            WorldBuilder.Box("Export yard",at+Vector3.up*.05f,new Vector3(18,.06f,18),new Color(.18f,.2f,.22f),root,false);
            WorldBuilder.Box("Export shed",at+new Vector3(0,3,-10.5f),new Vector3(16,6,3),new Color(.35f,.38f,.42f),root);
            WorldBuilder.Box("Export stripe",at+Vector3.up*.09f,new Vector3(14,.02f,.4f),new Color(1,.8f,.2f),root,false);
            InteriorSystem.Label(at+new Vector3(0,6.8f,-8.9f),title,root,.06f);
        }
        // Caches go into back courtyards after the buildings exist, each on reachable ground.
        public static void PlaceCaches(Transform root)
        {
            Caches.Clear();CacheObjects.Clear();Physics.SyncTransforms();
            void Scatter(StreetGrid g,int count)
            {
                for(int n=0,tries=0;n<count&&tries<count*30;tries++)
                {
                    int bx=Random.Range(-g.Half,g.Half),bz=Random.Range(-g.Half,g.Half);
                    Vector3 p=g.Center+new Vector3(bx*g.Spacing+Random.Range(g.Setback+4,g.Spacing-g.Setback-4),g.Ground+1.5f,bz*g.Spacing+Random.Range(g.Setback+4,g.Spacing-g.Setback-4));
                    if(!SpawnSafety.TryPlayerPosition(p,out var safe)||Vector3.Distance(safe,p)>6)continue;
                    bool near=false;foreach(var c in Caches)if(Vector3.Distance(c,safe)<120)near=true;if(near)continue;
                    var box=WorldBuilder.Box("Hidden cache",safe+Vector3.up*.45f,new Vector3(.7f,.7f,.7f),new Color(1,.78f,.15f),root,false);
                    box.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                    Caches.Add(safe);CacheObjects.Add(box);n++;
                }
            }
            Scatter(WorldBuilder.MainGrid,20);Scatter(StateBuilder.CityGrid(StateBuilder.SanFierro),8);Scatter(StateBuilder.CityGrid(StateBuilder.LasVenturas),8);Scatter(ViceCityIsland.Grid,10);
        }
    }
    public sealed partial class GameRoot
    {
        ActivityData activities=new ActivityData();
        RaceTrack race;int raceIndex=-1,raceCheckpoint;float raceClock,raceCountdown;readonly List<VehicleMotor> rivals=new List<VehicleMotor>();readonly List<int> rivalCheckpoint=new List<int>();GameObject raceMarker;VehicleMotor raceCar;
        VehicleMotor exportTarget;float exportOffer=150,exportUntil;GameObject exportMarker;
        float airborne,airStartTime,groundedFor;Vector3 airStart;int airRamp=-1;VehicleMotor lastVehicle;float nearRampUntil;int nearRamp=-1;
        public bool RaceActive=>race!=null;
        public int CachesFound{get{int n=0;foreach(int c in activities.Caches)n+=c;return n;}}
        string ActivityPath=>Path.Combine(Path.GetDirectoryName(SavePath),SmokeMode?"sunset-smoke-activities.json":PreviewMode?"sunset-preview-activities.json":"sunset-activities.json");
        void LoadActivities(bool load)
        {
            activities=new ActivityData();
            if(load)try{if(File.Exists(ActivityPath))activities=JsonUtility.FromJson<ActivityData>(File.ReadAllText(ActivityPath))??new ActivityData();}catch(Exception e){Debug.LogWarning("Activity progress unavailable: "+e.Message);activities=new ActivityData();}
            if(activities.Caches==null||activities.Caches.Length!=StreetActivities.Caches.Count)Array.Resize(ref activities.Caches,StreetActivities.Caches.Count);
            if(activities.Ramps==null||activities.Ramps.Length!=StreetActivities.Ramps.Count)Array.Resize(ref activities.Ramps,StreetActivities.Ramps.Count);
            if(activities.Best==null||activities.Best.Length!=StreetActivities.Races.Length)Array.Resize(ref activities.Best,StreetActivities.Races.Length);
            if(activities.Encounters==null||activities.Encounters.Length!=StreetEncounters.All.Length)Array.Resize(ref activities.Encounters,StreetEncounters.All.Length);
            for(int i=0;i<StreetActivities.CacheObjects.Count;i++)if(StreetActivities.CacheObjects[i])StreetActivities.CacheObjects[i].SetActive(activities.Caches[i]==0);
            AbortRace(null);ClearExport();
            if(storyReset){storyReset=false;PhoneMessage("Sunset State","Сюжет переписан: у каждой роли теперь десять глав общей истории «Закат штата». Истории начинаются заново, деньги, опыт и покупки сохранены.");}
        }
        void SaveActivities(){try{SaveStore.AtomicWrite(ActivityPath,JsonUtility.ToJson(activities),false);}catch(Exception e){Debug.LogWarning("Activity progress not saved: "+e.Message);}}
        void UpdateActivities()
        {
            if(!Player||InInterior)return;
            TrafficPool.Update(this);
            foreach(var cache in StreetActivities.CacheObjects)if(cache&&cache.activeSelf)cache.transform.Rotate(0,90*Time.deltaTime,0);
            for(int i=0;i<StreetActivities.Caches.Count;i++)if(activities.Caches[i]==0&&(Player.Position-StreetActivities.Caches[i]).sqrMagnitude<6.5f)CollectCache(i);
            UpdateCarjack();UpdateStunts();UpdateRace();UpdateExport();UpdateEncounters();
        }
        public void CollectCache(int index)
        {
            if(index<0||index>=activities.Caches.Length||activities.Caches[index]!=0)return;
            activities.Caches[index]=1;if(StreetActivities.CacheObjects[index])StreetActivities.CacheObjects[index].SetActive(false);
            int found=CachesFound,total=StreetActivities.Caches.Count,reward=250+(found%10==0?2500:0)+(found==total?10000:0);Money+=reward;
            Notify("Тайник "+found+" / "+total+" · +$"+reward+(found%10==0?" · бонус за десяток!":""));SaveActivities();Save();
        }
        // ---------- carjacking ----------
        void UpdateCarjack()
        {
            var car=Player.Vehicle;if(car==lastVehicle)return;lastVehicle=car;
            if(!car||!car.AmbientTraffic||LawEnforcement)return;
            car.AmbientTraffic=false;
            var driver=new GameObject("Водитель без машины");driver.transform.position=car.transform.position-car.transform.right*2.4f+Vector3.up*.5f;
            CharacterModels.Create(driver.transform,0,Color.HSVToRGB(Random.value,.4f,.7f),Random.value<.5f,Random.Range(0,3));driver.AddComponent<Pedestrian>();Destroy(driver,60);
            bool witnessed=false;foreach(var other in Cars)if(other&&other!=car&&(other.Faction==1||other.Faction==2)&&Vector3.Distance(other.transform.position,car.transform.position)<90){witnessed=true;break;}
            if(witnessed&&Wanted<2){Wanted=Mathf.Max(Wanted,1);wantedTimer=0;Notify("Угон на глазах у полиции · розыск 1");}
            else Notify("Ты угнал машину. Водитель остался на тротуаре.");
        }
        // ---------- stunts ----------
        void UpdateStunts()
        {
            var car=Player.Vehicle;if(!car||car.Wheels==null||car.Flying||car.OnWater){airborne=0;airRamp=-1;return;}
            for(int i=0;i<StreetActivities.Ramps.Count;i++)if((car.transform.position-StreetActivities.Ramps[i].Lip).sqrMagnitude<400){nearRamp=i;nearRampUntil=Time.time+1.5f;}
            bool grounded=false;foreach(var wheel in car.Wheels)if(wheel.isGrounded){grounded=true;break;}
            if(!grounded)
            {
                if(airborne==0){airStart=car.transform.position;airStartTime=Time.time;airRamp=Time.time<nearRampUntil?nearRamp:-1;}
                airborne+=Time.deltaTime;groundedFor=0;return;
            }
            groundedFor+=Time.deltaTime;if(airborne==0||groundedFor<.15f)return;
            float time=airborne;airborne=0;int ramp=airRamp;airRamp=-1;if(ramp<0||time<.9f)return;
            Vector3 flat=car.transform.position-airStart;flat.y=0;FinishStunt(ramp,flat.magnitude,time,car.transform.up.y>.5f);
        }
        public int FinishStunt(int ramp,float distance,float time,bool upright)
        {
            if(!upright){Notify("Прыжок: "+Mathf.RoundToInt(distance)+" м · неудачное приземление");return 0;}
            int reward=Mathf.RoundToInt(distance*12+time*80);bool first=ramp>=0&&ramp<activities.Ramps.Length&&activities.Ramps[ramp]==0;
            if(first){activities.Ramps[ramp]=1;reward+=750;}
            activities.Stunts++;Money+=reward;SaveActivities();
            int done=0;foreach(int r in activities.Ramps)done+=r;
            Notify((first?"Новый трамплин "+done+" / "+activities.Ramps.Length+" · ":"Прыжок · ")+Mathf.RoundToInt(distance)+" м · "+time.ToString("F1")+" с · +$"+reward);return reward;
        }
        // ---------- races ----------
        int NearbyRace(){if(Player.Vehicle==null||Player.Vehicle.Flying||Player.Vehicle.OnWater)return -1;for(int i=0;i<StreetActivities.Races.Length;i++)if(Vector3.Distance(Player.Position,StreetActivities.Races[i].Points[0])<20&&ViceCityIsland.Contains(StreetActivities.Races[i].Points[0])==OnVice)return i;return -1;}
        public bool StartRace(int index)
        {
            if(index<0||index>=StreetActivities.Races.Length||race!=null)return false;
            if(ActiveMission!=null){Notify("Сначала заверши текущее задание.");return false;}
            if(Wanted>0){Notify("Гонщики не стартуют, пока за тобой полиция.");return false;}
            var car=Player.Vehicle;if(!car){Notify("Для гонки нужна машина.");return false;}
            race=StreetActivities.Races[index];raceIndex=index;raceCheckpoint=1;raceClock=0;raceCountdown=3;raceCar=car;
            Vector3 start=race.Points[0],dir=(race.Points[1]-start).normalized,right=Vector3.Cross(Vector3.up,dir);
            car.Body.linearVelocity=Vector3.zero;car.Body.angularVelocity=Vector3.zero;
            Vector3 place=start+right*3+Vector3.up*(car.transform.position.y-start.y+.3f);car.transform.SetPositionAndRotation(new Vector3(place.x,car.transform.position.y+.3f,place.z),Quaternion.LookRotation(dir));car.Body.position=car.transform.position;car.Body.rotation=car.transform.rotation;
            var kinds=new[]{VehicleKind.Sport,VehicleKind.Supercar,VehicleKind.Electric};
            for(int i=0;i<3;i++)
            {
                Vector3 p=start+right*(i%2==0?-3:3)*(i==2?0:1)-dir*(9+i*8)+Vector3.up*1.2f;
                var rival=WorldBuilder.SpawnCar(this,p,"Соперник · "+race.Name,Color.HSVToRGB(i*.31f+.05f,.75f,.9f),false,Quaternion.LookRotation(dir).eulerAngles.y,kinds[i]);
                rival.AIControls=Vector2.zero;rival.SpeedMultiplier=.82f+i*.05f;rivals.Add(rival);rivalCheckpoint.Add(1);
            }
            if(!raceMarker){raceMarker=GameObject.CreatePrimitive(PrimitiveType.Cylinder);Destroy(raceMarker.GetComponent<Collider>());raceMarker.GetComponent<Renderer>().sharedMaterial=WorldBuilder.Mat(new Color(1,.35f,.85f));}
            raceMarker.SetActive(true);raceMarker.transform.localScale=new Vector3(12,.6f,12);MoveRaceMarker();
            PhoneMessage("Уличные гонки",race.Name+": "+(race.Points.Length-1)+" чекпоинтов. Золото — быстрее "+FormatTime(race.Gold)+".");Notify("Гонка «"+race.Name+"» · старт через 3…");return true;
        }
        void MoveRaceMarker(){if(race!=null&&raceMarker)raceMarker.transform.position=race.Points[raceCheckpoint]+Vector3.up*(Ground(race.Points[raceCheckpoint])+.4f);}
        static float Ground(Vector3 p)=>ViceCityIsland.Contains(p)?.25f:Vector3.Distance(p,StateBuilder.SanFierro)<900||Vector3.Distance(p,StateBuilder.LasVenturas)<900?.07f:0;
        static string FormatTime(float t)=>Mathf.FloorToInt(t/60)+":"+(t%60).ToString("00.0");
        void UpdateRace()
        {
            if(race==null)
            {
                if(Input.GetKeyDown(KeyCode.Return)){int index=NearbyRace();if(index>=0)StartRace(index);}
                return;
            }
            if(!Player.Vehicle||Player.Vehicle!=raceCar||raceCar.Durability<=0){AbortRace("Гонка сорвана: ты покинул машину.");return;}
            if(Input.GetKeyDown(KeyCode.Return)&&raceCountdown<=0){AbortRace("Ты сошёл с гонки.");return;}
            if(raceCountdown>0)
            {
                float before=raceCountdown;raceCountdown-=Time.deltaTime;raceCar.Body.linearVelocity=new Vector3(0,raceCar.Body.linearVelocity.y,0);
                if(Mathf.CeilToInt(before)!=Mathf.CeilToInt(raceCountdown))Notify(raceCountdown>0?"…"+Mathf.CeilToInt(raceCountdown):"СТАРТ!");
                foreach(var r in rivals)if(r)r.AIControls=new Vector2(0,-1);return;
            }
            raceClock+=Time.deltaTime;raceMarker.transform.Rotate(0,60*Time.deltaTime,0);
            for(int i=0;i<rivals.Count;i++)if(rivals[i])DriveRival(i);
            if(Vector3.Distance(Flat(Player.Position),Flat(race.Points[raceCheckpoint]))<16)
            {
                raceCheckpoint++;
                if(raceCheckpoint>=race.Points.Length){FinishRace();return;}
                MoveRaceMarker();Notify("Чекпоинт "+(raceCheckpoint-1)+" / "+(race.Points.Length-1)+" · "+FormatTime(raceClock)+" · место "+RacePosition());
            }
        }
        static Vector3 Flat(Vector3 p)=>new Vector3(p.x,0,p.z);
        void DriveRival(int i)
        {
            var car=rivals[i];int cp=rivalCheckpoint[i];if(cp>=race.Points.Length){car.AIControls=new Vector2(0,car.Speed>3?-1:0);return;}
            Vector3 target=race.Points[cp],delta=Flat(target)-Flat(car.transform.position);float distance=delta.magnitude;
            if(distance<18){rivalCheckpoint[i]=cp+1;return;}
            Vector3 local=car.transform.InverseTransformDirection(delta);float angle=Mathf.Atan2(local.x,local.z)*Mathf.Rad2Deg;
            float turnAhead=cp+1<race.Points.Length?Vector3.Angle(delta,race.Points[cp+1]-target):0;
            float limit=distance<70&&turnAhead>45?Mathf.Lerp(55,120,distance/70):190;
            // Rubber band: rivals far behind the player push harder, rivals far ahead ease off.
            float gap=RaceProgress(cp,car.transform.position)-RaceProgress(raceCheckpoint,Player.Position);
            car.SpeedMultiplier=Mathf.Clamp(.92f-gap*.00025f,.72f,1.08f);
            float throttle=car.Speed<limit?1:-.6f;if(Mathf.Abs(angle)>50&&car.Speed>45)throttle=-.4f;
            car.AIControls=new Vector2(Mathf.Clamp(angle/22,-1,1),throttle);
        }
        float RaceProgress(int checkpoint,Vector3 position){float sum=0;for(int i=1;i<checkpoint&&i<race.Points.Length;i++)sum+=Vector3.Distance(race.Points[i-1],race.Points[i]);if(checkpoint<race.Points.Length)sum+=Vector3.Distance(race.Points[checkpoint-1],race.Points[checkpoint])-Vector3.Distance(Flat(position),Flat(race.Points[checkpoint]));return sum;}
        int RacePosition(){float mine=RaceProgress(raceCheckpoint,Player.Position);int place=1;for(int i=0;i<rivals.Count;i++)if(rivals[i]&&RaceProgress(Mathf.Min(rivalCheckpoint[i],race.Points.Length-1),rivals[i].transform.position)+(rivalCheckpoint[i]>=race.Points.Length?100000:0)>mine)place++;return place;}
        void FinishRace()
        {
            int place=1;foreach(int cp in rivalCheckpoint)if(cp>=race.Points.Length)place++;
            int reward=place==1?race.Reward:place==2?race.Reward/2:place==3?race.Reward/5:0;string medal=raceClock<=race.Gold?"золото":raceClock<=race.Silver?"серебро":"бронза";
            bool record=activities.Best[raceIndex]<=0||raceClock<activities.Best[raceIndex];if(record){activities.Best[raceIndex]=raceClock;reward+=300;}
            if(place==1)activities.Wins++;Money+=reward;SaveActivities();Save();
            string text="Финиш «"+race.Name+"»: "+place+"-е место · "+FormatTime(raceClock)+" · "+medal+(record?" · рекорд!":"")+" · +$"+reward;
            PhoneMessage("Уличные гонки",text);AbortRace(text);
        }
        void AbortRace(string message)
        {
            foreach(var r in rivals)if(r){Cars.Remove(r);Destroy(r.gameObject);}rivals.Clear();rivalCheckpoint.Clear();
            if(raceMarker)raceMarker.SetActive(false);race=null;raceIndex=-1;raceCar=null;if(message!=null)Notify(message);
        }
        // ---------- export contracts ----------
        void UpdateExport()
        {
            if(IsTestRun)return;
            if(exportTarget==null&&exportMarker&&exportMarker.activeSelf)ClearExport();
            if(exportTarget==null)
            {
                if(ActiveMission!=null||race!=null||Wanted>0){exportOffer=Mathf.Max(exportOffer,40);return;}
                exportOffer-=Time.deltaTime;if(exportOffer>0)return;exportOffer=Random.Range(150,260);OfferExport();return;
            }
            if(exportTarget.Durability<=0){ClearExport();Notify("Заказ сорван: машина уничтожена.");return;}
            exportMarker.transform.position=exportTarget.transform.position+Vector3.up*4.5f;exportMarker.transform.Rotate(0,120*Time.deltaTime,0);
            if(Player.Vehicle!=exportTarget){if(Time.time>exportUntil){ClearExport();Notify("Заказчик нашёл другую машину.");}return;}
            Vector3 drop=OnVice?StreetActivities.ViceDrop:StreetActivities.MainDrop;
            if(Vector3.Distance(Flat(Player.Position),Flat(drop))<10&&exportTarget.Speed<8)
            {
                int pay=Mathf.RoundToInt((700+exportTarget.MaxDurability*.8f)*Mathf.Lerp(.35f,1,exportTarget.HealthFraction));Money+=pay;activities.Exports++;SaveActivities();Save();
                var car=exportTarget;ClearExport();Player.Exit();Cars.Remove(car);Destroy(car.gameObject,1);
                Notify("Машина сдана на экспорт · состояние "+Mathf.RoundToInt(car.HealthFraction*100)+"% · +$"+pay);
            }
        }
        void OfferExport()
        {
            VehicleMotor best=null;float bestScore=float.MaxValue;
            foreach(var car in Cars)
            {
                if(!car||car.Driver||car.Faction>=0||car.Flying||car.OnWater||!car.gameObject.activeInHierarchy||ViceCityIsland.Contains(car.transform.position)!=OnVice)continue;
                float d=Vector3.Distance(car.transform.position,Player.Position);if(d<120||d>650)continue;float score=Mathf.Abs(d-300)+Random.Range(0,120);if(score<bestScore){bestScore=score;best=car;}
            }
            if(!best)return;exportTarget=best;exportUntil=Time.time+240;
            if(!exportMarker){exportMarker=GameObject.CreatePrimitive(PrimitiveType.Cube);Destroy(exportMarker.GetComponent<Collider>());exportMarker.transform.localScale=new Vector3(1.2f,1.2f,1.2f);exportMarker.GetComponent<Renderer>().sharedMaterial=WorldBuilder.Mat(new Color(1,.85f,.1f));}
            exportMarker.SetActive(true);
            PhoneMessage("Экспорт","Нужна машина: "+best.Title+". Пригони её на причал экспорта (жёлтый ромб на карте). Чем целее — тем дороже. 4 минуты.");
            Notify("Заказ на машину: "+best.Title+" · отмечена на карте");
        }
        void ClearExport(){exportTarget=null;if(exportMarker)exportMarker.SetActive(false);}
        // ---------- HUD and map ----------
        void DrawActivitiesHud(float w,float h)
        {
            if(race!=null)
            {
                RectBox(new Rect(w/2-260,105,520,58),new Color(.12f,.03f,.12f,.88f));
                Label(w/2-245,110,490,26,"ГОНКА «"+race.Name.ToUpper()+"» · МЕСТО "+RacePosition()+" / "+(rivals.Count+1),small);
                Label(w/2-245,132,490,26,raceCountdown>0?"СТАРТ ЧЕРЕЗ "+Mathf.CeilToInt(raceCountdown):"ЧЕКПОИНТ "+raceCheckpoint+" / "+(race.Points.Length-1)+" · "+FormatTime(raceClock)+" · ENTER — сойти",small);
            }
            else if(exportTarget!=null)Label(w/2-245,110,490,26,Player.Vehicle==exportTarget?"ЭКСПОРТ: гони машину на причал (жёлтый ромб на карте)":"ЭКСПОРТ: найди "+exportTarget.Title+" · "+Mathf.CeilToInt(Mathf.Max(0,exportUntil-Time.time))+" с",small);
            DrawEncounterHud(w,h);
            Label(w-230,90,210,25,"Тайники: "+CachesFound+" / "+StreetActivities.Caches.Count,small);
            int nearby=race==null?NearbyRace():-1;
            if(nearby>0||nearby==0){RectBox(new Rect(w/2-260,h-215,520,38),new Color(.12f,.03f,.12f,.92f));Label(w/2-245,h-207,490,30,"ENTER — гонка «"+StreetActivities.Races[nearby].Name+"»"+(activities.Best[nearby]>0?" · рекорд "+FormatTime(activities.Best[nearby]):""));}
        }
        void DrawActivitiesMap(Rect rect,bool full)
        {
            foreach(var r in StreetActivities.Races){if(ViceCityIsland.Contains(r.Points[0])!=OnVice)continue;var p=MapPoint(rect,r.Points[0],full);if(rect.Contains(p)){RectBox(new Rect(p.x-5,p.y-5,10,10),Color.white);RectBox(new Rect(p.x-5,p.y-5,5,5),Color.black);RectBox(new Rect(p.x,p.y,5,5),Color.black);if(full)MapCaption(rect,p+new Vector2(8,-12),"Гонка");}}
            foreach(var ramp in StreetActivities.Ramps){if(ViceCityIsland.Contains(ramp.Lip)!=OnVice)continue;var p=MapPoint(rect,ramp.Lip,full);if(rect.Contains(p))RectBox(new Rect(p.x-3,p.y-3,7,7),new Color(1,.55f,.12f));}
            DrawEncounterMap(rect,full);
            if(race!=null){var p=MapPoint(rect,race.Points[raceCheckpoint],full);p.x=Mathf.Clamp(p.x,rect.x+6,rect.xMax-6);p.y=Mathf.Clamp(p.y,rect.y+6,rect.yMax-6);RectBox(new Rect(p.x-7,p.y-7,14,14),new Color(1,.35f,.85f));}
            if(exportTarget!=null)
            {
                Vector3 goal=Player.Vehicle==exportTarget?(OnVice?StreetActivities.ViceDrop:StreetActivities.MainDrop):exportTarget.transform.position;
                var p=MapPoint(rect,goal,full);p.x=Mathf.Clamp(p.x,rect.x+6,rect.xMax-6);p.y=Mathf.Clamp(p.y,rect.y+6,rect.yMax-6);
                var matrix=GUI.matrix;GUIUtility.RotateAroundPivot(45,p);RectBox(new Rect(p.x-6,p.y-6,12,12),new Color(1,.85f,.1f));GUI.matrix=matrix;
            }
        }
    }
}
