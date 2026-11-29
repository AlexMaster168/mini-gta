using System;
using UnityEngine;
namespace SunsetState
{
    // Hand-written street encounters: people around the state who need help. They show up as "?" on the
    // map, start with ENTER next to the person and play through the same stages as story chapters.
    public sealed class Encounter
    {
        public string Title,Person,Hook,Thanks;public Vector3 Anchor;public int Reward;public Func<Vector3,Beat[]> Beats;
    }
    public static class StreetEncounters
    {
        static Vector3 Corner(StreetGrid g,int x,int z){float o=g.RoadHalf+g.Walk*.5f;return g.Center+new Vector3(x*g.Spacing+o,g.Ground+1,z*g.Spacing+o);}
        static Vector3 J(StreetGrid g,int x,int z)=>g.Center+new Vector3(x*g.Spacing,g.Ground+1,z*g.Spacing);
        static Encounter E(string title,string person,Vector3 anchor,int reward,string hook,string thanks,Func<Vector3,Beat[]> beats)=>new Encounter{Title=title,Person=person,Anchor=anchor,Reward=reward,Hook=hook,Thanks=thanks,Beats=beats};
        static Beat[] Of(params Beat[] beats)=>beats;
        static Encounter[] all;
        public static Encounter[] All=>all??=Build();
        static Encounter[] Build()
        {
            var m=WorldBuilder.MainGrid;var v=ViceCityIsland.Grid;var bay=StateBuilder.CityGrid(StateBuilder.SanFierro);var mirage=StateBuilder.CityGrid(StateBuilder.LasVenturas);
            return new[]{
                E("Сумка на светофоре","Тамара Ильинична",Corner(m,1,1),600,
                    "У меня вырвали сумку! Парень на мопеде, туда, к центру! Там пенсия и фотографии внука.",
                    "Ой, сынок… Фотографии целы. Держи, это от души — и не спорь.",
                    a=>Of(Beat.Chase(a,"Догони вора на мопеде","Он сворачивает к центру!","Мопед вора",VehicleKind.Motorcycle),Beat.Go(a,"Верни сумку Тамаре Ильиничне"))),
                E("Последний рейс","Таксист Гоша",Corner(m,-2,-1),750,
                    "Машина встала, а у меня пассажир на рейс. Самолёт через три минуты. Бери мою — она бежит, если не жалеть.",
                    "Успели! Пассажир оставил чаевые на двоих. Твоя половина.",
                    a=>Of(Beat.Steal(a,"Садись в такси Гоши","Ключи в замке.","Такси Гоши",VehicleKind.Sedan),Beat.Rush(new Vector3(0,1,-900),180,"Довези пассажира в аэропорт","Рейс не ждёт!"))),
                E("Стена правды","Художник Тим",Corner(m,-1,2),900,
                    "Я дорисовываю «ОРО — ВОРЫ» на их заборе. Охрана уже звонит своим. Мне нужна минута — прикрой.",
                    "Готово. Завтра это увидит весь город. Спасибо, что остался.",
                    a=>Of(Beat.Defend(a,50,5,"Прикрой Тима, пока он рисует","Они идут с двух сторон!"),Beat.Go(a,"Проверь, цел ли Тим"))),
                E("Кольцо жениха","Шафер Дэн",Corner(bay,0,1),1100,
                    "Жених забыл кольцо в Мираж-Сити, в отеле! Регистрация через четыре минуты. Ты же водишь?",
                    "Кольцо успело раньше невесты. Тебя зовут на банкет — и вот твой конверт.",
                    a=>Of(Beat.Rush(J(mirage,0,0),210,"Забери кольцо в Мираж-Сити","Портье ждёт у входа."),Beat.Rush(a,210,"Верни кольцо к ЗАГСу в Сан-Карло","Гости уже сели!"))),
                E("Где ты, Бакс?","Девочка Мила",Corner(m,2,-2),500,
                    "Бакс убежал от салюта. Он большой, рыжий и боится машин. Его видели у парка и у стройки.",
                    "БАКС! Мама, он нашёлся! Дядя, вот, это всё из копилки…",
                    a=>Of(Beat.Go(J(m,2,-1),"Поищи Бакса у парка"),Beat.Watch(J(m,3,-1),15,"Подожди тихо — Бакс прячется","Говорят, он боится шума. Постой тихо."),Beat.Go(a,"Приведи Бакса к Миле"))),
                E("Фургон с подвохом","Перекупщик Рустам",Corner(m,-3,-2),1000,
                    "Я продал фургон, а он оказался угнан с площадки «Оро». Покупатель требует деньги, «Оро» — фургон. Верни его до утра, пока все не пришли ко мне.",
                    "Фургон на месте, номера сняты, вопросов нет. Ты меня спас, брат.",
                    a=>Of(Beat.Steal(J(m,-3,-3),"Забери фургон со двора покупателя","Он во дворе, ключ под ковриком.","Белый фургон",VehicleKind.SUV),Beat.Escape(a,1,"Сбрось хвост — покупатель вызвал полицию"),Beat.Go(a,"Пригони фургон Рустаму",null,true))),
                E("Сорванный сет","Диджей Луна",Corner(mirage,1,0),1300,
                    "Промоутер забрал выручку за вечер и свалил. Я знаю его машину. Проследи — и поговорим с ним вместе.",
                    "Деньги вернулись музыкантам. Приходи в субботу — для тебя всегда вход бесплатный.",
                    a=>Of(Beat.Tail(a,J(mirage,-2,2),"Проследи за промоутером","Чёрный купе. Не дыши ему в затылок.","Купе промоутера",VehicleKind.Sport),Beat.Fight(J(mirage,-2,2),3,"Разберись с охраной промоутера"),Beat.Go(a,"Верни выручку Луне"))),
                E("Дом на Вязовой","Семья Карташовых",Corner(m,-3,1),1200,
                    "Приставы «Оро» выносят наши вещи. Суд ещё не решил! Нам нужно продержаться, пока юрист везёт бумагу.",
                    "Юрист успел. Выселение отменили. Мы этого не забудем.",
                    a=>Of(Beat.Defend(a,60,6,"Не дай вынести вещи, пока едет юрист","Юрист будет через минуту. Держись!"),Beat.Go(a,"Встреть юриста у дома"))),
                E("Последний заезд","Гонщик Фёдор Карпов",Corner(bay,-1,-1),1500,
                    "Сорок лет назад я выиграл на этой машине кубок штата. Музей в Мираж-Сити закрывается через пять минут. Довези её — и ни царапины.",
                    "Она снова стоит под софитами. Знаешь, ты водишь почти как я в молодости.",
                    a=>Of(Beat.Steal(a,"Сядь в кубковую машину","Она стояла сорок лет, но мотор живой.","Кубковый купе",VehicleKind.Sport),Beat.Rush(J(mirage,0,-1),300,"Довези машину до музея в Мираж-Сити","Ни царапины, слышишь?"))),
                E("Бочки в пустыне","Эколог Нина",StateBuilder.DesertAirfield+new Vector3(14,1,-60),1400,
                    "Каждую ночь сюда приезжает грузовик и сливает бочки в пески. Сними его на камеру и перехвати — нам нужен водитель.",
                    "Водитель назвал заказчика: «Оро». Это первое дело, которое они не смогут замять.",
                    a=>Of(Beat.Watch(a,25,"Сними слив бочек на камеру","Не высовывайся, пусть работают."),Beat.Chase(a,"Перехвати грузовик","Заметили! Уходят!","Грузовик с бочками",VehicleKind.Truck))),
                E("Пропавший серфер","Спасатель Рико",Corner(v,3,-2),900,
                    "Ученик ушёл за волной и не вернулся. Доска выброшена у пирса. Помоги объехать берег — и быстрее, вода холодная.",
                    "Он сидел на камнях, весь синий, но живой. Ты сегодня спас человека.",
                    a=>Of(Beat.Go(J(v,4,-3),"Осмотри берег у пирса",null,true),Beat.Watch(J(v,4,-1),12,"Высматривай его в воде"),Beat.Rush(a,120,"Довези серфера до вышки спасателей"))),
                E("Яхта без хозяина","Капитан Марго",Corner(v,-2,2),1600,
                    "На моей яхте нашли ящики «Оро». Через минуту за ними придут люди Салена. Мне нужно, чтобы яхта дождалась береговую охрану.",
                    "Охрана опечатала ящики. Теперь у Салена проблемы и на острове.",
                    a=>Of(Beat.Defend(a,55,6,"Удержи причал до береговой охраны","Катер охраны в пути!"),Beat.Go(a,"Передай ящики охране")))};
        }
    }
    public sealed partial class GameRoot
    {
        int activeEncounter=-1;GameObject encounterPerson;int encounterPersonIndex=-1;
        public int EncountersDone{get{int n=0;if(activities.Encounters!=null)foreach(int e in activities.Encounters)n+=e;return n;}}
        bool EncounterAvailable(int i)=>activities.Encounters!=null&&i<activities.Encounters.Length&&activities.Encounters[i]==0&&ViceCityIsland.Contains(StreetEncounters.All[i].Anchor)==OnVice;
        int NearbyEncounter(){if(ActiveMission!=null||race!=null||InInterior)return -1;for(int i=0;i<StreetEncounters.All.Length;i++)if(EncounterAvailable(i)&&Vector3.Distance(Player.Position,StreetEncounters.All[i].Anchor)<12)return i;return -1;}
        Mission MakeEncounterMission(int index)
        {
            var e=StreetEncounters.All[index];var mission=StoryMission(e.Title,e.Hook,e.Reward,e.Beats(e.Anchor));mission.Contact=e.Person;
            mission.Done=()=>{if(index<activities.Encounters.Length)activities.Encounters[index]=1;SaveActivities();PhoneMessage(e.Person,e.Thanks);Notify("Встреча «"+e.Title+"» · "+EncountersDone+" / "+StreetEncounters.All.Length);activeEncounter=-1;};
            return mission;
        }
        public void StartEncounter(int index)
        {
            activeCampaignRole=-1;var mission=MakeEncounterMission(index);ActivateMission(mission);
            if(ActiveMission==mission){activeEncounter=index;PhoneMessage(StreetEncounters.All[index].Person,StreetEncounters.All[index].Hook);}
        }
        void UpdateEncounters()
        {
            if(activeEncounter>=0&&ActiveMission==null)activeEncounter=-1;
            // One waiting person is spawned next to the nearest open encounter.
            int nearest=-1;float best=160;
            for(int i=0;i<StreetEncounters.All.Length;i++)if(EncounterAvailable(i)&&i!=activeEncounter){float d=Vector3.Distance(Player.Position,StreetEncounters.All[i].Anchor);if(d<best){best=d;nearest=i;}}
            if(nearest!=encounterPersonIndex)
            {
                if(encounterPerson)Destroy(encounterPerson);encounterPerson=null;encounterPersonIndex=nearest;
                if(nearest>=0)
                {
                    var spot=StreetEncounters.All[nearest].Anchor;if(SpawnSafety.TryPlayerPosition(spot,out var safe))spot=safe;
                    encounterPerson=new GameObject("Encounter · "+StreetEncounters.All[nearest].Person);encounterPerson.transform.position=spot;
                    CharacterModels.Create(encounterPerson.transform,0,new Color(.95f,.78f,.3f),nearest%2==0,nearest);
                    InteriorSystem.Label(spot+Vector3.up*2.6f,"?",encounterPerson.transform,.12f);
                }
            }
            if(encounterPerson)
            {
                var look=Player.Position-encounterPerson.transform.position;look.y=0;
                if(look.sqrMagnitude>1)encounterPerson.transform.rotation=Quaternion.Slerp(encounterPerson.transform.rotation,Quaternion.LookRotation(look),Time.deltaTime*3);
            }
            if(Input.GetKeyDown(KeyCode.Return)&&NearbyRace()<0){int index=NearbyEncounter();if(index>=0)StartEncounter(index);}
        }
        void DrawEncounterHud(float w,float h)
        {
            int index=NearbyEncounter();if(index<0||NearbyRace()>=0)return;var e=StreetEncounters.All[index];
            RectBox(new Rect(w/2-330,h-300,660,118),new Color(.16f,.12f,.03f,.94f));
            Label(w/2-315,h-293,630,72,e.Person+": «"+e.Hook+"»",small);
            Label(w/2-315,h-215,630,26,"ENTER — помочь · «"+e.Title+"» · $"+e.Reward,small);
        }
        void DrawEncounterMap(Rect rect,bool full)
        {
            for(int i=0;i<StreetEncounters.All.Length;i++)
            {
                if(!EncounterAvailable(i))continue;var p=MapPoint(rect,StreetEncounters.All[i].Anchor,full);if(!rect.Contains(p))continue;
                RectBox(new Rect(p.x-6,p.y-6,12,12),new Color(1,.78f,.2f));Label(p.x-4,p.y-9,14,18,"?",small);
                if(full)MapCaption(rect,p+new Vector2(8,-12),StreetEncounters.All[i].Title);
            }
        }
    }
}
