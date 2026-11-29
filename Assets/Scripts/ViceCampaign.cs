using System;
using System.IO;
using UnityEngine;

namespace SunsetState
{
    public static class ViceContracts
    {
        public const int Chapters=10;
        public static readonly string[][] Titles={
            new[]{"Письмо с побережья","Курьер Ocean Drive","Ключи от номера","Посылка в марину","Документы острова","Доставка на рынок","Почта аэропорта","Потерянный багаж","Заказ из отеля","Остров стал домом"},
            new[]{"Патруль Ocean Drive","Пропажа на рынке","След у марины","Проверка отелей","Ночной порт","Охрана набережной","Подозрительный груз","Патруль аэропорта","Операция на пляже","Безопасный остров"},
            new[]{"Источник у океана","Неоновый след","Реестр марины","Связной в отеле","Островной канал","Скрытая встреча","Архив порта","Свидетель на рейс","Закрытый причал","Дело «Остров»"},
            new[]{"Островной гарнизон","Морское снабжение","Запас для госпиталя","Периметр аэродрома","Защита конвоя","Смена караула","Резерв связи","Проверка склада","Последняя колонна","Гарнизон готов"},
            new[]{"Пляжный вызов","Пациент на рынке","Помощь в марине","Смена в отеле","Перегрев на пляже","Медицинская доставка","Вызов из аэропорта","Дежурство у порта","Ночная скорая","Золотой час острова"},
            new[]{"Тревога в марине","Склад у воды","Спасение на пляже","Пожар в отеле","Дым у рынка","Огненная набережная","Проверка аэродрома","Спасательный коридор","Последний очаг","Остров без огня"},
            new[]{"Первый островной тариф","Пассажир с пляжа","Отель — марина","Заказ на рынок","Ранний рейс","Ночной пассажир","Тур по Ocean Drive","Встреча в порту","Последний чемодан","Такси до рассвета"},
            new[]{"Снабжение острова","Груз для отелей","Контейнер марины","Поставка на рынок","Запас для клиники","Доставка в аэропорт","Островная логистика","Накладная порта","Ночной груз","Контракт побережья"},
            new[]{"Поломка у пляжа","Ремонт такси","Выезд в марину","Запчасть для отеля","Двигатель у рынка","Аэропортовый сервис","Портовая техника","Помощь на бульваре","Последний эвакуатор","Мастер острова"},
            new[]{"Новые улицы","Сделка у марины","Посылка Ocean Drive","Долг в отеле","След порта","Ночной рынок","Встреча на пляже","Контакт у рейса","Граница района","Свои на острове"},
            new[]{"Приёмная острова","Инспекция пляжа","Проверка марины","Жалобы отелей","Дороги рынка","Доступный аэропорт","Бюджет порта","Публичные слушания","Отчёт районов","Совет побережья"},
            new[]{"Островной экзамен","Знаки Ocean Drive","Проверка разметки","Маршрут марины","Учебная остановка","Лицензии порта","Экзамен у аэропорта","Безопасный рынок","Ремонт указателей","Право на остров"},
            new[]{"Караул острова","Журнал смены","Проверка пропусков","Пост у порта","Островной конвой","Осмотр склада","Резерв охраны","Передача документов","Проверка периметра","Надёжная смена"},
            new[]{"Островной распорядок","Поручение склада","Работа во дворе","Передача белья","Кухонная смена","Запись в журнале","Письмо адвокату","Проверка заявления","Подготовка выхода","Свобода у океана"},
            new[]{"Заказ на острове","Один у марины","Посылка без имени","Ночной отель","Рынок наличных","Портовая наводка","Встреча без свидетелей","Последняя доставка","Уход по бульвару","Одиночка у океана"},
            new[]{"Клиент с острова","Материалы марины","Показания в отеле","Защита работника","Документы порта","Свидетель с рынка","Островная экспертиза","Дело аэропорта","Последнее заседание","Право на побережье"},
            new[]{"Островная семья","Договор марины","Доля отелей","Контроль рынка","Груз на причале","Связи аэропорта","Чужая территория","Переговоры у океана","Раздел влияния","Хозяева неона"},
            new[]{"Островная администрация","Бюджет побережья","Безопасная марина","Поддержка клиники","Инвестиции отелей","Транспорт аэропорта","Программа порта","Встреча жителей","Совет острова","Мандат Коралл-Бэй"}
        };
        public static readonly string[][] Actions={
            new[]{"Получи посылку у островного контакта","Доставь посылку адресату"},new[]{"Проверь островной вызов","Сверь сведения со вторым постом"},
            new[]{"Собери улики у островного источника","Передай материалы защищённому контакту"},new[]{"Получи снабжение гарнизона","Доставь партию на островной пост"},
            new[]{"Окажи помощь пациенту · 8 / 0, затем 9 — носилки","Доставь пациента в островную больницу"},new[]{"Потуши очаг · 8 — огнетушитель, F — применить","Проверь безопасность второго адреса"},
            new[]{"Забери островного пассажира","Остановись у адреса высадки"},new[]{"Загрузи партию островного склада","Доставь груз получателю"},
            new[]{"Получи инструменты для выезда","Почини машину · 8 — ремкомплект, F — применить"},new[]{"Забери посылку своего района","Передай её островному посреднику"},
            new[]{"Прими обращения жителей острова","Проведи инспекцию по обращению"},new[]{"Проверь знаки учебного маршрута","Проведи контрольную остановку"},
            new[]{"Проверь островной пост охраны","Сверь журнал и пропуска"},new[]{"Получи поручение островной администрации","Выполни работу и получи отметку"},
            new[]{"Встреться с анонимным заказчиком","Доставь груз по островному адресу"},new[]{"Встреться с клиентом острова","Собери материалы для защиты"},
            new[]{"Встреться с островным партнёром","Передай материалы сделки"},new[]{"Получи доклад островного ведомства","Проверь исполнение программы"}
        };
    }

    // «Коралловый след»: the island chapter of the state story. Salen's money is laundered through an
    // island bank, a marina and a hotel; every role follows the trail with its own island progress.
    public static class IslandArc
    {
        static Vector3 V(int x,int z)=>ViceCityIsland.Center+new Vector3(x*160,0,z*160);
        static Vector3 Home(int role)=>ViceCityIsland.Homes[role];
        static StoryChapter C(string title,string brief,Func<int,Beat[]> beats)=>new StoryChapter{Title=title,Brief=brief,Beats=beats};
        public static readonly StoryChapter[] Chapters={
            C("Прилёт","Деньги «Оро» уходят на остров. Местная связная Марисоль знает, куда.",r=>new[]{Beat.Go(V(0,-2),"Встреться с Марисоль","Марисоль ждёт у фонтана на площади."),Beat.Go(Home(r),"Отметься в островном отделении")}),
            C("Курьер у отеля","Каждый вечер у отеля появляется курьер с одинаковой сумкой.",r=>new[]{Beat.Watch(V(4,3),25,"Понаблюдай за отелем"),Beat.Tail(V(4,3),ViceCityIsland.Bank,"Проследи за курьером","Не подъезжай близко.","Машина курьера")}),
            C("Островной банк","Курьер заносит сумки в банк. Кто его встречает?",r=>new[]{Beat.Watch(ViceCityIsland.Bank,30,"Посмотри, кто встречает курьера"),Beat.Go(Home(r),"Расскажи всё в отделении")}),
            C("Марина","Курьер понял, что за ним следят, и рванул к марине.",r=>new[]{Beat.Chase(V(4,0),"Догони курьера","Он уходит к причалам!","Машина курьера")}),
            C("Машина управляющего","Управляющий банком возит документы в багажнике.",r=>new[]{Beat.Steal(V(3,-3),"Забери машину управляющего","Он ушёл обедать.","Машина управляющего",VehicleKind.Supercar),Beat.Rush(Home(r),160,"Доставь машину в отделение")}),
            C("Свидетель","Кассир банка готова говорить, но к ней уже едут.",r=>new[]{Beat.Rush(V(-4,3),120,"Успей к кассиру"),Beat.Fight(V(-4,3),4,"Защити свидетеля"),Beat.Go(Home(r),"Отвези её в отделение")}),
            C("Ночной рынок","На рынке продают поддельные паспорта для людей Салена.",r=>new[]{Beat.Go(V(-4,1),"Осмотри ночной рынок"),Beat.Escape(V(-2,-4),2,"Уйди от охраны рынка")}),
            C("Рейс в никуда","Управляющий собирается улететь.",r=>new[]{Beat.Tail(V(-2,0),V(0,4),"Проследи за управляющим до аэропорта","Не спугни его.","Машина управляющего"),Beat.Go(V(0,4),"Осмотри стоянку аэропорта")}),
            C("Сейф в отеле","Документы перевода лежат в сейфе отеля.",r=>new[]{Beat.Watch(V(-2,3),25,"Дождись смены охраны отеля"),Beat.Go(V(-2,3),"Забери документы")}),
            C("Коралловый след","Управляющий бежит с последними деньгами Салена.",r=>new[]{Beat.Chase(ViceCityIsland.Bank,"Догони управляющего","Чёрное купе!","Купе управляющего",VehicleKind.Sport),Beat.Go(Home(r),"Вернись в отделение")})
        };
    }
    public sealed partial class GameRoot
    {
        public int[] ViceStoryProgress=new int[18],ViceJobsCompleted=new int[18];
        string CurrentContact=>ActiveMission!=null&&ActiveMission.Contact!=null?ActiveMission.Contact:OnVice?"Диспетчер Коралл-Бэй · "+Roles[RoleIndex].Name:StoryBook.Stories[RoleIndex].Contact;
        int activeViceStoryRole=-1;
        Mission MakeViceStoryMission(int role,int chapter,int choice)
        {
            chapter=Mathf.Clamp(chapter,0,ViceContracts.Chapters-1);var arc=IslandArc.Chapters[chapter];
            bool prisonFinale=role==13&&chapter==ViceContracts.Chapters-1;
            var mission=prisonFinale?MakeViceMission(role,chapter):StoryMission("","",0,arc.Beats(role));
            mission.Title="Коралл-Бэй · глава "+(chapter+1)+" · "+arc.Title;
            mission.Description="Отдельная островная история «Коралловый след»: "+arc.Brief+" Прогресс материковой истории не изменяется.";
            mission.Reward=1600+chapter*260+Roles[role].Pay;
            mission.Vice=true;
            if(prisonFinale){mission.Release=choice==0;mission.Escape=choice!=0;if(mission.Escape){mission.Points[2]=ViceCityIsland.Homes[9];mission.Steps[2]="Доберись до островного укрытия Сикамор";}}
            return mission;
        }
        void BeginViceStory(int choice)
        {
            int chapter=ViceStoryProgress[RoleIndex];if(chapter>=ViceContracts.Chapters)return;
            ActivateMission(MakeViceStoryMission(RoleIndex,chapter,choice));activeViceStoryRole=RoleIndex;Save();
        }
        void CompleteViceChapter(int role)
        {
            ViceStoryProgress[role]=Mathf.Min(ViceContracts.Chapters,ViceStoryProgress[role]+1);
            Notify("КОРАЛЛ-БЭЙ · глава завершена · "+ViceStoryProgress[role]+" / "+ViceContracts.Chapters+". J — продолжить островную историю.");
        }
        bool DrawViceStoryJobs(float left,float h)
        {
            int chapter=ViceStoryProgress[RoleIndex];
            Label(left,85,780,45,"КОРАЛЛ-БЭЙ / "+Roles[RoleIndex].Name.ToUpper(),heading);
            if(Button(new Rect(left+785,88,295,38),"ОСТРОВНЫЕ ПОДРАБОТКИ"))storyTab=false;
            Label(left,165,1050,70,"История побережья",title);
            Label(left,255,1050,90,"Островные главы: "+chapter+" / "+ViceContracts.Chapters+" · подработок выполнено: "+ViceJobsCompleted[RoleIndex]+"\nМатериковая история: "+StoryProgress[RoleIndex]+" / "+StoryBook.ChapterCount+" — отдельный прогресс",body);
            if(chapter>=ViceContracts.Chapters){Label(left,380,1040,110,"История этой роли на острове завершена. Доступны островные подработки и другие роли.",heading);return true;}
            var mission=MakeViceStoryMission(RoleIndex,chapter,0);
            Label(left,375,1050,55,mission.Title,heading);Label(left,450,1050,110,mission.Description,body);
            if(RoleIndex==13&&chapter==ViceContracts.Chapters-1)
            {if(Button(new Rect(left,610,525,55),"ЗАКОННОЕ ОСВОБОЖДЕНИЕ"))BeginViceStory(0);if(Button(new Rect(left+550,610,530,55),"ПОБЕГ НА ОСТРОВЕ"))BeginViceStory(1);}
            else if(Button(new Rect(left,610,1040,55),"ПРИНЯТЬ ОСТРОВНУЮ ГЛАВУ →"))BeginViceStory(0);
            return true;
        }
        void SaveViceProgress()=>SaveStore.Write(SavePath+".vice",new SaveData{Role=0,Health=100,Stories=ViceStoryProgress,Choices=ViceJobsCompleted});
        void LoadViceProgress()
        {
            ViceStoryProgress=new int[18];ViceJobsCompleted=new int[18];
            if(!File.Exists(SavePath+".vice")&&!File.Exists(SavePath+".vice.bak"))return;
            try
            {
                var data=SaveStore.Read(SavePath+".vice",out bool recovered);
                for(int i=0;i<18;i++)
                {ViceStoryProgress[i]=data.Stories!=null&&i<data.Stories.Length?Mathf.Clamp(data.Stories[i],0,ViceContracts.Chapters):0;ViceJobsCompleted[i]=data.Choices!=null&&i<data.Choices.Length?Mathf.Clamp(data.Choices[i],0,100000):0;}
                if(recovered)Notify("Островной прогресс восстановлен из резервной копии.");
            }
            catch(Exception e){Debug.LogWarning("Vice progress unavailable: "+e.Message);}
        }
    }
}
