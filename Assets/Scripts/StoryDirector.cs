using UnityEngine;
namespace SunsetState
{
    public enum BeatKind { Go, Chase, Tail, Fight, Escape, Steal, Rush, Watch, Service, Defend }
    // One stage of a hand-written story chapter. Point is where the stage happens; To is the
    // destination of a tailed car. Say is the contact's line sent to the phone when the stage starts.
    public sealed class Beat
    {
        public BeatKind Kind;public Vector3 Point,To;public string Step,Say;public int Count;public float Seconds;public VehicleKind Car=VehicleKind.Sedan;public bool Vehicle;public string CarName;
        public static Beat Go(Vector3 p,string step,string say=null,bool car=false)=>new Beat{Kind=BeatKind.Go,Point=p,Step=step,Say=say,Vehicle=car};
        public static Beat Chase(Vector3 p,string step,string say=null,string car="Машина цели",VehicleKind kind=VehicleKind.Sedan)=>new Beat{Kind=BeatKind.Chase,Point=p,Step=step,Say=say,CarName=car,Car=kind,Vehicle=true};
        public static Beat Tail(Vector3 from,Vector3 to,string step,string say=null,string car="Машина под наблюдением",VehicleKind kind=VehicleKind.Sedan)=>new Beat{Kind=BeatKind.Tail,Point=from,To=to,Step=step,Say=say,CarName=car,Car=kind,Vehicle=true};
        public static Beat Fight(Vector3 p,int count,string step,string say=null)=>new Beat{Kind=BeatKind.Fight,Point=p,Count=count,Step=step,Say=say};
        public static Beat Escape(Vector3 hideout,int stars,string step,string say=null)=>new Beat{Kind=BeatKind.Escape,Point=hideout,Count=stars,Step=step,Say=say};
        public static Beat Steal(Vector3 p,string step,string say=null,string car="Нужная машина",VehicleKind kind=VehicleKind.Sedan)=>new Beat{Kind=BeatKind.Steal,Point=p,Step=step,Say=say,CarName=car,Car=kind};
        public static Beat Rush(Vector3 p,float seconds,string step,string say=null)=>new Beat{Kind=BeatKind.Rush,Point=p,Seconds=seconds,Step=step,Say=say,Vehicle=true};
        public static Beat Watch(Vector3 p,float seconds,string step,string say=null)=>new Beat{Kind=BeatKind.Watch,Point=p,Seconds=seconds,Step=step,Say=say};
        // Hold the point for Seconds while Count attackers arrive in waves.
        public static Beat Defend(Vector3 p,float seconds,int count,string step,string say=null)=>new Beat{Kind=BeatKind.Defend,Point=p,Seconds=seconds,Count=count,Step=step,Say=say};
        public static Beat Service(Vector3 p,string step,string say=null)=>new Beat{Kind=BeatKind.Service,Point=p,Step=step,Say=say};
    }
    public sealed partial class GameRoot
    {
        int beatStep=-1;VehicleMotor storyCar;float beatTimer,beatClock,lostFor,closeFor;bool tailArrived;int wavesLeft;float nextWave;
        public static Mission StoryMission(string title,string brief,int reward,Beat[] beats)
        {
            var points=new Vector3[beats.Length];var steps=new string[beats.Length];int service=-1;
            for(int i=0;i<beats.Length;i++){points[i]=beats[i].Kind==BeatKind.Tail?beats[i].To:beats[i].Point;steps[i]=beats[i].Step;if(beats[i].Kind==BeatKind.Service&&service<0)service=i;}
            return new Mission(title,brief,reward,false,points,steps){Beats=beats,ServiceStep=service};
        }
        void ResetStoryBeats(){beatStep=-1;tailArrived=false;lostFor=0;closeFor=0;if(storyCar&&Player.Vehicle!=storyCar){Cars.Remove(storyCar);Destroy(storyCar.gameObject);}else if(storyCar){storyCar.AIControls=null;storyCar.Traffic=false;}storyCar=null;}
        void FailStory(string reason){CancelMission();Notify("Глава провалена: "+reason+" J — попробовать снова.");PhoneMessage(CurrentContact,"Не вышло: "+reason);}
        void EnterBeat(int index)
        {
            var mission=ActiveMission;var beat=mission.Beats[index];beatStep=index;beatClock=0;lostFor=0;closeFor=0;tailArrived=false;
            if(!string.IsNullOrEmpty(beat.Say))PhoneMessage(CurrentContact,beat.Say);
            bool keepCar=beat.Kind==BeatKind.Rush&&storyCar&&Player.Vehicle==storyCar;
            if(!keepCar&&storyCar&&(beat.Kind==BeatKind.Chase||beat.Kind==BeatKind.Tail||beat.Kind==BeatKind.Steal)){if(Player.Vehicle!=storyCar){Cars.Remove(storyCar);Destroy(storyCar.gameObject);}storyCar=null;}
            switch(beat.Kind)
            {
                case BeatKind.Chase:case BeatKind.Tail:case BeatKind.Steal:
                {
                    var color=beat.Kind==BeatKind.Steal?new Color(.85f,.7f,.2f):new Color(.12f,.13f,.15f);
                    storyCar=WorldBuilder.SpawnCar(this,beat.Point+new Vector3(6,1,22),beat.CarName,color,false,0,beat.Car);storyCar.Traffic=false;
                    if(beat.Kind!=BeatKind.Steal)storyCar.AIControls=Vector2.zero;
                    break;
                }
                case BeatKind.Fight:
                    if(!Armed){Notify("Оружия нет — обойди противников стороной.");break;}
                    for(int i=0;i<beat.Count;i++)
                    {
                        float angle=i*Mathf.PI*2/beat.Count;Vector3 spot=beat.Point+new Vector3(Mathf.Cos(angle)*11,1,Mathf.Sin(angle)*11);
                        if(SpawnSafety.TryPlayerPosition(spot,out var safe))spot=safe;
                        var enemy=HostileAgent.Spawn(this,spot,IsLaw||RoleIndex==3?"Вооружённый подозреваемый":"Охрана «Оро»",false);enemy.MissionEnemy=true;
                    }
                    break;
                case BeatKind.Escape:Wanted=Mathf.Max(Wanted,beat.Count);wantedTimer=0;break;
                case BeatKind.Rush:beatTimer=beat.Seconds;break;
                case BeatKind.Watch:beatTimer=beat.Seconds;break;
                case BeatKind.Defend:beatTimer=beat.Seconds;wavesLeft=Mathf.Max(1,beat.Count);nextWave=3;break;
            }
        }
        // Blocks the shared marker logic until the current stage's own condition is met.
        bool StoryBeatBlocked()
        {
            var mission=ActiveMission;if(mission==null||mission.Beats==null)return false;
            if(beatStep!=Step)EnterBeat(Step);
            var beat=mission.Beats[Step];beatClock+=Time.deltaTime;
            if(beat.Vehicle&&!Player.Vehicle)return true;
            switch(beat.Kind)
            {
                case BeatKind.Chase:
                {
                    if(!storyCar){FailStory("цель исчезла.");return true;}
                    float distance=Vector3.Distance(Player.Position,storyCar.transform.position);
                    bool disabled=storyCar.HealthFraction<.35f;
                    storyCar.AIControls=distance<9||disabled?new Vector2(0,storyCar.Speed>2?-1:0):storyCar.FleeControls(Player.Position,distance<70?76:58);
                    mission.Points[Step]=storyCar.transform.position;marker.transform.position=storyCar.transform.position+Vector3.up*3.5f;
                    lostFor=distance>420?lostFor+Time.deltaTime:0;if(lostFor>10){FailStory("цель ушла.");return true;}
                    return beatClock<2;
                }
                case BeatKind.Tail:
                {
                    if(!storyCar){FailStory("машина пропала.");return true;}
                    float distance=Vector3.Distance(Player.Position,storyCar.transform.position);
                    if(!tailArrived)
                    {
                        storyCar.Road.Behaviour=RoadFollower.Mode.Seek;storyCar.Road.Goal=beat.To;
                        tailArrived=Vector3.Distance(storyCar.transform.position,beat.To)<28;
                        storyCar.AIControls=tailArrived?new Vector2(0,-1):storyCar.Road.Steer(44);
                        marker.transform.position=storyCar.transform.position+Vector3.up*3.5f;
                        if(beatClock>4){lostFor=distance>210?lostFor+Time.deltaTime:0;closeFor=distance<13?closeFor+Time.deltaTime:0;}
                        if(lostFor>7){FailStory("ты потерял машину.");return true;}
                        if(closeFor>3){FailStory("тебя заметили — держи дистанцию.");return true;}
                        if(tailArrived){MoveMarker();Notify("Машина остановилась. Подъедь к месту и осмотрись.");}
                        return true;
                    }
                    storyCar.AIControls=new Vector2(0,storyCar.Speed>1?-1:0);return false;
                }
                case BeatKind.Fight:return MissionThreatsRemain;
                case BeatKind.Escape:return Wanted>0;
                case BeatKind.Steal:
                    if(!storyCar){FailStory("машина уничтожена.");return true;}
                    mission.Points[Step]=storyCar.transform.position;marker.transform.position=storyCar.transform.position+Vector3.up*3.5f;
                    if(Player.Vehicle==storyCar){hold=3;return false;}return true;
                case BeatKind.Rush:
                    beatTimer-=Time.deltaTime;if(beatTimer<=0){FailStory("не успел вовремя.");return true;}
                    if(storyCar&&Player.Vehicle!=storyCar&&storyCar.Durability<=0){FailStory("машина уничтожена.");return true;}
                    return false;
                case BeatKind.Defend:
                {
                    float distance=Vector3.Distance(Player.Position,beat.Point);
                    if(distance<40)
                    {
                        beatTimer-=Time.deltaTime;nextWave-=Time.deltaTime;lostFor=0;
                        if(wavesLeft>0&&nextWave<=0)
                        {
                            int waves=Mathf.Max(1,beat.Count),size=Mathf.Clamp(Mathf.CeilToInt(beat.Count/(float)Mathf.Min(3,waves)),1,3);
                            nextWave=Mathf.Max(8,beat.Seconds/3.5f);
                            for(int i=0;i<size&&wavesLeft>0;i++,wavesLeft--)
                            {
                                float angle=Random.value*Mathf.PI*2;Vector3 spot=beat.Point+new Vector3(Mathf.Cos(angle)*30,1,Mathf.Sin(angle)*30);
                                if(SpawnSafety.TryPlayerPosition(spot,out var safe))spot=safe;
                                var enemy=HostileAgent.Spawn(this,spot,"Охрана «Оро»",false);enemy.MissionEnemy=true;
                            }
                        }
                    }
                    else if(beatClock>3){lostFor+=Time.deltaTime;if(lostFor>8){FailStory("ты бросил точку.");return true;}}
                    if(beatTimer>0)return true;
                    mission.Points[Step]=Player.Position;return false;
                }
                case BeatKind.Watch:
                    if(beatTimer>0){if(Vector3.Distance(Player.Position,beat.Point)<45)beatTimer-=Time.deltaTime;return true;}
                    // Observation finished: the stage completes where the player stands.
                    mission.Points[Step]=Player.Position;return false;
            }
            return false;
        }
        string StoryBeatPrompt()
        {
            var mission=ActiveMission;if(mission==null||mission.Beats==null||Step>=mission.Beats.Length||beatStep!=Step)return "";
            var beat=mission.Beats[Step];
            if(beat.Vehicle&&!Player.Vehicle)return "Нужна машина";
            switch(beat.Kind)
            {
                case BeatKind.Chase:return storyCar?"Погоня: прижми цель и останови её · "+Mathf.RoundToInt(Vector3.Distance(Player.Position,storyCar.transform.position))+" м":"";
                case BeatKind.Tail:return storyCar&&!tailArrived?"Слежка: не ближе 13 м и не дальше 210 м · сейчас "+Mathf.RoundToInt(Vector3.Distance(Player.Position,storyCar.transform.position))+" м":"";
                case BeatKind.Fight:return MissionThreatsRemain?"Нейтрализуй охрану":"";
                case BeatKind.Escape:return Wanted>0?"Сбрось розыск: уйди от полиции":"";
                case BeatKind.Steal:return "Сядь в отмеченную машину";
                case BeatKind.Rush:return "Успей: осталось "+Mathf.CeilToInt(Mathf.Max(0,beatTimer))+" с";
                case BeatKind.Defend:return Vector3.Distance(Player.Position,beat.Point)<40?"Оборона: продержись "+Mathf.CeilToInt(Mathf.Max(0,beatTimer))+" с":"Вернись к точке обороны!";
                case BeatKind.Watch:return Vector3.Distance(Player.Position,beat.Point)<45?"Наблюдение: "+Mathf.CeilToInt(Mathf.Max(0,beatTimer))+" с":"Подойди ближе к точке наблюдения";
            }
            return "";
        }
    }
}
