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
            new[]{"Островная администрация","Бюджет побережья","Безопасная марина","Поддержка клиники","Инвестиции отелей","Транспорт аэропорта","Программа порта","Встреча жителей","Совет острова","Мандат Vice City"}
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

    public sealed partial class GameRoot
    {
        public int[] ViceStoryProgress=new int[18],ViceJobsCompleted=new int[18];
        string CurrentContact=>OnVice?"Диспетчер Vice City · "+Roles[RoleIndex].Name:StoryBook.Stories[RoleIndex].Contact;
        int activeViceStoryRole=-1;
        Mission MakeViceStoryMission(int role,int chapter,int choice)
        {
            var mission=MakeViceMission(role,chapter);
            mission.Title="Vice City · глава "+(chapter+1)+" · "+ViceContracts.Titles[role][chapter];
            mission.Description="Отдельная островная история: "+Roles[role].Name+". "+mission.Description+" Прогресс материковой истории не изменяется.";
            mission.Reward+=chapter*100;
            if(role==13&&chapter==ViceContracts.Chapters-1){mission.Release=choice==0;mission.Escape=choice!=0;if(mission.Escape){mission.Points[2]=ViceCityIsland.Homes[9];mission.Steps[2]="Доберись до островного укрытия Grove";}}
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
            Notify("VICE CITY · глава завершена · "+ViceStoryProgress[role]+" / "+ViceContracts.Chapters+". J — продолжить островную историю.");
        }
        bool DrawViceStoryJobs(float left,float h)
        {
            int chapter=ViceStoryProgress[RoleIndex];
            Label(left,85,780,45,"VICE CITY / "+Roles[RoleIndex].Name.ToUpper(),heading);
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
