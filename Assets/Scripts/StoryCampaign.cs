using UnityEngine;

namespace SunsetState
{
    public sealed class StoryDefinition
    {
        public string Name,Contact,EndingA,EndingB;public StoryChapter[] Chapters;
        public StoryDefinition(string name,string contact,string endingA,string endingB,StoryChapter[] chapters){Name=name;Contact=contact;EndingA=endingA;EndingB=endingB;Chapters=chapters;}
        public string Title(int chapter)=>Chapters[Mathf.Clamp(chapter,0,Chapters.Length-1)].Title;
        public string Brief(int chapter,int choice=0){var c=Chapters[Mathf.Clamp(chapter,0,Chapters.Length-1)];return choice==1&&c.BriefAlt!=null?c.BriefAlt:c.Brief;}
        public bool HasChoice(int chapter)=>chapter>=0&&chapter<Chapters.Length&&Chapters[chapter].ChoiceA!=null;
    }
    public static class StoryBook
    {
        public const int ChapterCount=10,MidChoice=4;public const int FinalChoiceMask=1<<16;public const int ChoiceMask=(1<<17)-1;
        static StoryDefinition[] stories;
        public static StoryDefinition[] Stories=>stories??=StoryArcs.Build();
    }
    public sealed partial class GameRoot
    {
        public int[] StoryProgress=new int[18],StoryChoices=new int[18];
        int activeCampaignRole=-1,finishedStoryRole;bool storyTab=true,storyReset;
        string StoryMarkerPath=>SavePath+".story2";
        int StoryChoiceFor(int role,int chapter)=>chapter>=StoryBook.ChapterCount-1?((StoryChoices[role]&StoryBook.FinalChoiceMask)!=0?1:0):chapter>=StoryBook.MidChoice?(StoryChoices[role]&1):0;
        Mission MakeStoryMission(int role,int chapter,int choice)
        {
            if(OnVice)return MakeViceStoryMission(role,Mathf.Clamp(chapter,0,ViceContracts.Chapters-1),choice);
            chapter=Mathf.Clamp(chapter,0,StoryBook.ChapterCount-1);
            var story=StoryBook.Stories[role];int previousRole=RoleIndex;RoleIndex=role;Mission mission;
            // Chapters that reuse a role's signature system: court hearings, mafia captives, the prison finale.
            if(role==15&&chapter%5==4)mission=MakeLawyerMission(chapter,choice);
            else if(role==16&&(chapter==2||chapter==6))mission=MakeMafiaMission(chapter,choice);
            else if(role==13&&chapter==StoryBook.ChapterCount-1){mission=PrisonMission(choice==1?0:2);mission.Release=choice==0;}
            else mission=StoryMission("","",0,story.Chapters[chapter].Beats(choice));
            RoleIndex=previousRole;
            mission.Title=story.Title(chapter);mission.Description=story.Brief(chapter,chapter>=StoryBook.MidChoice+1?(StoryChoices[role]&1):0);
            mission.Reward=1400+chapter*320+Roles[role].Pay;
            return mission;
        }
        void BeginStory(int choice)
        {
            if(OnVice){BeginViceStory(choice);return;}
            int chapter=StoryProgress[RoleIndex];if(chapter>=StoryBook.ChapterCount)return;
            if(chapter==StoryBook.MidChoice)StoryChoices[RoleIndex]=(StoryChoices[RoleIndex]&~1)|(choice&1);
            if(chapter==StoryBook.ChapterCount-1)StoryChoices[RoleIndex]=(StoryChoices[RoleIndex]&~StoryBook.FinalChoiceMask)|((choice&1)!=0?StoryBook.FinalChoiceMask:0);
            var mission=MakeStoryMission(RoleIndex,chapter,StoryChoiceFor(RoleIndex,chapter));
            activeCampaignRole=-1;ActivateMission(mission);if(ActiveMission==mission)activeCampaignRole=RoleIndex;Save();
        }
        void CompleteStoryChapter(int role)
        {
            StoryProgress[role]=Mathf.Clamp(StoryProgress[role]+1,0,StoryBook.ChapterCount);finishedStoryRole=role;Panel="story-finish";Time.timeScale=0;SetCursor(false);
        }
        bool DrawStoryJobs(float left,float h)
        {
            if(!storyTab)return false;
            if(OnVice)return DrawViceStoryJobs(left,h);
            var story=StoryBook.Stories[RoleIndex];int chapter=StoryProgress[RoleIndex];
            Label(left,85,950,45,"МОЯ ИСТОРИЯ / "+Roles[RoleIndex].Name.ToUpper(),heading);
            if(Button(new Rect(left+785,88,295,38),"ОБЫЧНЫЕ ПОДРАБОТКИ"))storyTab=false;
            GUI.color=Roles[RoleIndex].Color;Label(left,138,1060,60,story.Name,title);GUI.color=Color.white;
            Label(left,200,1050,30,story.Contact+"   /   Глав пройдено: "+chapter+" из "+StoryBook.ChapterCount,body);
            for(int i=0;i<StoryBook.ChapterCount;i++)
            {
                float x=left+(i%5)*216,y=240+(i/5)*44;RectBox(new Rect(x,y,208,38),i==chapter?new Color(.2f,.3f,.18f):new Color(.1f,.16f,.12f));
                GUI.color=i<chapter?Roles[0].Color:i==chapter?Color.white:new Color(.6f,.65f,.6f);Label(x+8,y+9,196,26,(i<chapter?"✓ ":(i+1)+". ")+story.Title(i),small);
            }
            GUI.color=Color.white;
            if(chapter>=StoryBook.ChapterCount)
            {
                Label(left,350,1030,110,(StoryChoices[RoleIndex]&StoryBook.FinalChoiceMask)==0?story.EndingA:story.EndingB,heading);
                DrawFinalePanel(left,470);
                Label(left,h-90,1050,45,"История роли завершена. Общий финал, уличные встречи «?», гонки и подработки ждут. Tab — другая роль.",small);return true;
            }
            RectBox(new Rect(left,345,1080,190),new Color(.1f,.16f,.12f));
            GUI.color=Roles[RoleIndex].Color;Label(left+20,355,1040,34,"Глава "+(chapter+1)+" · "+story.Title(chapter),heading);GUI.color=Color.white;
            Label(left+20,395,1040,135,story.Brief(chapter,chapter>StoryBook.MidChoice?(StoryChoices[RoleIndex]&1):0),body);
            if(FinaleOpen)Label(left,668,1080,30,"Открыт общий финал «Последний закат» — в журнале завершённой роли.",small);
            Label(left,545,1050,50,story.HasChoice(chapter)?"Выбор определит, как пойдёт история дальше.":"Этапы: погони, слежка, перестрелки, доставка на время — подсказки внизу экрана. Новое задание заменит текущее.",small);
            if(story.HasChoice(chapter))
            {
                var c=story.Chapters[chapter];
                if(Button(new Rect(left,605,525,55),c.ChoiceA+" →"))BeginStory(0);
                if(Button(new Rect(left+550,605,530,55),c.ChoiceB+" →"))BeginStory(1);
            }
            else if(Button(new Rect(left,605,540,55),chapter==0?"НАЧАТЬ МОЮ ИСТОРИЮ →":"ПРОДОЛЖИТЬ ИСТОРИЮ →"))BeginStory(0);
            return true;
        }
        void DrawStoryFinish(float left,float h)
        {
            var story=StoryBook.Stories[finishedStoryRole];int chapter=StoryProgress[finishedStoryRole];bool done=chapter>=StoryBook.ChapterCount;
            Label(left,110,1050,70,done?"ТВОЯ ИСТОРИЯ ЗАВЕРШЕНА":"ГЛАВА "+chapter+" ЗАВЕРШЕНА",title);
            GUI.color=Roles[finishedStoryRole].Color;Label(left,220,1000,40,story.Name+" / "+Roles[finishedStoryRole].Name,heading);GUI.color=Color.white;
            Label(left,295,1000,200,done?((StoryChoices[finishedStoryRole]&StoryBook.FinalChoiceMask)==0?story.EndingA:story.EndingB):story.Contact+" выходит на связь.\n\nДалее: «"+story.Title(chapter)+"».\n"+story.Brief(chapter,chapter>StoryBook.MidChoice?(StoryChoices[finishedStoryRole]&1):0),heading);
            if(Button(new Rect(left,535,500,60),"ВЕРНУТЬСЯ В ГОРОД →")){Panel="";Time.timeScale=1;SetCursor(true);}
            Label(left,625,1050,40,"Прогресс каждой роли сохраняется отдельно. Tab — другая роль · J — сюжет и подработки.",small);
        }
    }
}
