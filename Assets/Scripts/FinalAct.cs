using UnityEngine;
namespace SunsetState
{
    // «Последний закат»: the shared finale. It opens once any role has finished its own story and brings
    // every contact together against Viktor Salen. Progress lives in the activity file, shared by all roles.
    public static class FinalAct
    {
        public const int Chapters=5;
        public const string Contact="Общий канал · Анна, Коул, Волков";
        static Vector3 J(int x,int z)=>new Vector3(x*200,1,z*200);
        static Vector3 H(int role)=>WorldBuilder.Places[role].Position;
        static readonly Vector3 Oro=new Vector3(200,1,600);
        public static readonly string[] Titles={"Совет у фонтана","Деньги уходят ночью","Ночь пожаров","Человек в мэрии","Последний закат"};
        public static readonly string[] Briefs={
            "Все, кто хоть раз переходил дорогу «Оро», впервые собираются вместе. Анна, агент Коул и майор Волков ждут у мэрии. Сален знает об этом — и уже прислал наблюдателей.",
            "Сален понял, что круг сжимается, и выводит деньги из государственного банка. Инкассаторская машина уходит к пустынному аэродрому, где ждёт самолёт.",
            "В ответ «Оро» поджигает дома тех, кто дал показания. Три района, одна ночь. Пожарные не успевают — успеть должен ты.",
            "Каждый раз Сален узнаёт о планах заранее. Утечка идёт из мэрии: заместитель мэра Гаранин. Сегодня он едет на встречу с Саленом.",
            "Гаранин сдал всё: Сален сидит в офисе «Оро» с остатками охраны и ждёт вертолёт. Это последняя ночь «Нового горизонта»."};
        public const string ChoiceA="Сдать Салена суду",ChoiceB="Отпустить в обмен на счета";
        public const string EndingA="Суд над Виктором Саленом шёл три месяца и транслировался на весь штат. Выселенные семьи вернулись в свои дома, а на стене у мэрии теперь висит граффити Тима — его так и не закрасили.";
        public const string EndingB="Сален улетел той же ночью, оставив коды от всех своих счетов. Деньги вернулись жильцам и больницам до последнего цента. Никто не знает, где он теперь, — и иногда тебе кажется, что он знает, где ты.";
        public static Beat[] Beats(int chapter,int choice)
        {
            switch(chapter)
            {
                case 0:return new[]{Beat.Go(H(10),"Приезжай на совет к мэрии","Мы у мэрии. Не опаздывай."),Beat.Watch(H(10)+new Vector3(0,0,-30),25,"Найди наблюдателей «Оро» в толпе","Кто-то снимает нас из машины. Смотри внимательно."),Beat.Chase(H(10),"Догони машину наблюдателей","Они уезжают с записью!","Машина наблюдателей")};
                case 1:return new[]{Beat.Tail(StateBank.Entrance!=null?StateBank.Entrance.Door+Vector3.back*6:StateBank.Location,StateBuilder.DesertAirfield+new Vector3(0,0,-80),"Проследи за инкассатором до аэродрома","Пусть привезёт нас к самолёту.","Инкассатор «Оро»",VehicleKind.SUV),Beat.Fight(StateBuilder.DesertAirfield+new Vector3(0,0,-80),7,"Сорви погрузку денег"),Beat.Defend(StateBuilder.DesertAirfield+new Vector3(0,0,-80),40,4,"Держи самолёт, пока едет Коул","Коул в пяти минутах. Не дай им взлететь.")};
                case 2:return new[]{Beat.Rush(J(-2,-2),120,"Успей к первому пожару — квартал Анны","Горит дом жильцов с Вязовой!"),Beat.Rush(J(2,1),120,"Второй пожар — у больницы","Там пациенты!"),Beat.Defend(J(-3,1),45,5,"Защити последний дом от поджигателей","Они вернулись добить начатое.")};
                case 3:return new[]{Beat.Tail(H(10),J(3,3),"Проследи за машиной Гаранина","Он думает, что его никто не видит.","Седан Гаранина"),Beat.Watch(J(3,3),20,"Запиши встречу Гаранина"),Beat.Chase(J(3,3),"Не дай Гаранину уйти","Он нас заметил!","Седан Гаранина"),Beat.Escape(H(10),2,"Уйди от патрулей, которых купил Сален")};
                default:
                    var last=choice==0?Beat.Go(H(15),"Доставь Салена в суд",null,true):Beat.Go(new Vector3(-940,1,200),"Отвези Салена к причалу",null,true);
                    return new[]{Beat.Fight(Oro,8,"Прорвись через охрану «Оро»","Все на позициях. Начинаем."),Beat.Defend(Oro,45,6,"Удержи офис до прибытия своих","Подкрепление в пути. Держись!"),Beat.Chase(Oro,"Сален уходит на купе — догони","Он прорвался к машине!","Купе Салена",VehicleKind.Sport),last};
            }
        }
    }
    public sealed partial class GameRoot
    {
        bool FinaleOpen{get{for(int i=0;i<StoryProgress.Length;i++)if(StoryProgress[i]>=StoryBook.ChapterCount)return true;return false;}}
        public int FinaleProgress=>activities.Finale;
        Mission MakeFinaleMission(int chapter,int choice)
        {
            chapter=Mathf.Clamp(chapter,0,FinalAct.Chapters-1);
            var mission=StoryMission(FinalAct.Titles[chapter],FinalAct.Briefs[chapter],2600+chapter*700,FinalAct.Beats(chapter,choice));mission.Contact=FinalAct.Contact;
            mission.Done=()=>
            {
                activities.Finale=Mathf.Clamp(chapter+1,activities.Finale,FinalAct.Chapters);if(chapter==FinalAct.Chapters-1)activities.FinaleChoice=choice;SaveActivities();
                Panel="finale-finish";Time.timeScale=0;SetCursor(false);
            };
            return mission;
        }
        void BeginFinale(int choice)
        {
            int chapter=activities.Finale;if(chapter>=FinalAct.Chapters)return;
            activeCampaignRole=-1;ActivateMission(MakeFinaleMission(chapter,choice));Save();
        }
        void DrawFinalePanel(float left,float y)
        {
            int chapter=activities.Finale;
            RectBox(new Rect(left,y,1080,200),new Color(.2f,.1f,.06f));
            GUI.color=new Color(1,.62f,.3f);Label(left+20,y+10,1040,34,"ПОСЛЕДНИЙ ЗАКАТ · ОБЩИЙ ФИНАЛ · "+Mathf.Min(chapter+1,FinalAct.Chapters)+" / "+FinalAct.Chapters,heading);GUI.color=Color.white;
            if(chapter>=FinalAct.Chapters){Label(left+20,y+50,1040,140,activities.FinaleChoice==0?FinalAct.EndingA:FinalAct.EndingB,body);return;}
            Label(left+20,y+50,1040,90,"«"+FinalAct.Titles[chapter]+"». "+FinalAct.Briefs[chapter],small);
            if(chapter==FinalAct.Chapters-1)
            {
                if(Button(new Rect(left+20,y+140,500,50),FinalAct.ChoiceA+" →"))BeginFinale(0);
                if(Button(new Rect(left+540,y+140,520,50),FinalAct.ChoiceB+" →"))BeginFinale(1);
            }
            else if(Button(new Rect(left+20,y+140,500,50),chapter==0?"НАЧАТЬ ФИНАЛ →":"ПРОДОЛЖИТЬ ФИНАЛ →"))BeginFinale(0);
        }
        void DrawFinaleFinish(float left,float h)
        {
            bool done=activities.Finale>=FinalAct.Chapters;
            Label(left,110,1050,70,done?"ШТАТ ПЕРЕЖИЛ ЗАКАТ":"ФИНАЛ · ГЛАВА "+activities.Finale+" ИЗ "+FinalAct.Chapters,title);
            Label(left,220,1000,260,done?(activities.FinaleChoice==0?FinalAct.EndingA:FinalAct.EndingB):"Далее: «"+FinalAct.Titles[activities.Finale]+"».\n"+FinalAct.Briefs[activities.Finale],heading);
            if(Button(new Rect(left,535,500,60),"ВЕРНУТЬСЯ В ГОРОД →")){Panel="";Time.timeScale=1;SetCursor(true);}
            Label(left,625,1050,40,"Финал общий для всех ролей · J — сюжет · ENTER у «?» на карте — уличные встречи.",small);
        }
    }
}
