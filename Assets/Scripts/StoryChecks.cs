using System;
using System.Collections;
using UnityEngine;
namespace SunsetState
{
    public sealed partial class GameRoot
    {
        // Plays real story stages: a chase target flees and can be caught, a tail fails when too close,
        // a firefight spawns enemies, an escape raises the wanted level, a theft completes on entry,
        // and an observation finishes after its timer.
        IEnumerator CheckStoryBeats(Action<bool> result)
        {
            void Fail(Exception e){Debug.LogError("SUNSET_SMOKE_FAILED "+e);result(false);}
            int[] savedProgress=(int[])StoryProgress.Clone(),savedChoices=(int[])StoryChoices.Clone();
            // Chase: police chapter 4.
            SelectRole(1);Panel="";Time.timeScale=1;Wanted=0;StoryProgress[1]=3;
            Player.Teleport(new Vector3(200,2,-610));var cruiser=WorldBuilder.SpawnCar(this,new Vector3(206,2,-610),"Story check car",Color.white,false,0);
            yield return new WaitForSeconds(.4f);Player.Enter(cruiser);BeginStory(0);yield return null;yield return null;
            Vector3 fled=Vector3.zero;
            try{Require(ActiveMission!=null&&ActiveMission.Beats!=null&&ActiveMission.Beats[0].Kind==BeatKind.Chase&&storyCar&&beatStep==0,"Chase stage must spawn a target");fled=storyCar.transform.position;}catch(Exception e){Fail(e);}
            yield return new WaitForSeconds(4);
            try{Require(storyCar&&Vector3.Distance(fled,storyCar.transform.position)>8,"Chase target must drive away");}catch(Exception e){Fail(e);}
            if(storyCar)
            {
                storyCar.Durability=storyCar.MaxDurability*.2f;yield return new WaitForSeconds(2);
                Vector3 beside=storyCar.transform.position-storyCar.transform.right*4+Vector3.up*.5f;cruiser.transform.position=beside;cruiser.Body.position=beside;cruiser.Body.linearVelocity=Vector3.zero;
                yield return new WaitForSeconds(4.5f);
                try{Require(ActiveMission!=null&&Step==1,"Caught chase target must complete the stage: step="+Step);}catch(Exception e){Fail(e);}
            }
            CancelMission();
            // Tail: FBI chapter 3 fails when the player sits on the target's bumper.
            SelectRole(2);Panel="";Time.timeScale=1;StoryProgress[2]=2;BeginStory(0);yield return null;yield return null;
            var watcher=WorldBuilder.SpawnCar(this,storyCar?storyCar.transform.position-storyCar.transform.forward*8+Vector3.up:Player.Position,"Tail check car",Color.gray,false,0);
            yield return new WaitForSeconds(.4f);Player.Enter(watcher);
            for(float t=0;t<9&&ActiveMission!=null;t+=Time.deltaTime){if(storyCar&&watcher){Vector3 p=storyCar.transform.position-storyCar.transform.forward*7+Vector3.up*.3f;watcher.transform.position=p;watcher.Body.position=p;}yield return null;}
            try{Require(ActiveMission==null,"Tail must fail when the player is spotted");}catch(Exception e){Fail(e);}
            if(Player.Vehicle)Player.Exit();Cars.Remove(watcher);Destroy(watcher.gameObject);Cars.Remove(cruiser);Destroy(cruiser.gameObject);
            // Firefight: police chapter 3, second stage.
            SelectRole(1);Panel="";Time.timeScale=1;StoryProgress[1]=2;BeginStory(0);Step=1;Player.Teleport(ActiveMission.Points[1]+Vector3.back*25);yield return null;yield return null;
            try{Require(MissionThreatsRemain,"Firefight stage must spawn enemies");foreach(var enemy in Enemies)if(enemy&&enemy.MissionEnemy)enemy.TakeDamage(10000);Require(!MissionThreatsRemain,"Neutralized enemies clear the stage");}catch(Exception e){Fail(e);}
            CancelMission();
            // Escape: gang chapter 1, second stage raises the wanted level.
            SelectRole(9);Panel="";Time.timeScale=1;Wanted=0;StoryProgress[9]=0;BeginStory(0);Step=1;yield return null;yield return null;
            try{Require(Wanted>=2,"Escape stage must raise the wanted level");}catch(Exception e){Fail(e);}
            CancelMission();Wanted=0;ClearWantedResponse();if(pursuer){var old=pursuer;pursuer=null;DismissWantedCar(old);}
            // Theft: civilian chapter 4 completes as soon as the marked car is entered.
            SelectRole(0);Panel="";Time.timeScale=1;StoryProgress[0]=3;BeginStory(0);yield return null;yield return null;
            if(storyCar){Player.Teleport(storyCar.transform.position-storyCar.transform.right*2.5f);yield return new WaitForSeconds(.3f);Player.Enter(storyCar);}
            yield return null;yield return null;
            try{Require(ActiveMission!=null&&Step==1,"Entering the marked car must complete the theft stage: step="+Step+" car="+(storyCar?storyCar.name+" at "+storyCar.transform.position:"none")+" in="+(Player.Vehicle?Player.Vehicle.name:"none")+" mission="+(ActiveMission!=null?ActiveMission.Title:"none")+" player="+Player.Position);}catch(Exception e){Fail(e);}
            if(Player.Vehicle)Player.Exit();CancelMission();Wanted=0;ClearWantedResponse();
            // Observation: civilian chapter 2, second stage.
            SelectRole(0);Panel="";Time.timeScale=1;StoryProgress[0]=1;BeginStory(0);Step=1;Player.Teleport(ActiveMission.Points[1]+Vector3.right*4);yield return null;yield return null;
            beatTimer=.5f;yield return new WaitForSeconds(4.5f);
            try{Require(ActiveMission!=null&&Step==2,"Finished observation must complete the stage: step="+Step);}catch(Exception e){Fail(e);}
            CancelMission();
            // Defence: the graffiti encounter spawns attacker waves, fails when abandoned and completes when held.
            SelectRole(0);Panel="";Time.timeScale=1;Wanted=0;int[] savedEncounters=(int[])activities.Encounters.Clone();int graffiti=2;activities.Encounters[graffiti]=0;
            Player.Teleport(StreetEncounters.All[graffiti].Anchor);yield return new WaitForSeconds(.3f);
            try{Require(NearbyEncounter()==graffiti,"Encounter must be offered next to its person");}catch(Exception e){Fail(e);}
            StartEncounter(graffiti);yield return null;yield return null;
            try{Require(ActiveMission!=null&&ActiveMission.Beats[0].Kind==BeatKind.Defend&&ActiveMission.Contact==StreetEncounters.All[graffiti].Person,"Encounter must start a defence stage");}catch(Exception e){Fail(e);}
            beatTimer=6;nextWave=0;yield return new WaitForSeconds(.5f);
            try{Require(MissionThreatsRemain,"Defence must send attackers");}catch(Exception e){Fail(e);}
            foreach(var enemy in Enemies)if(enemy&&enemy.MissionEnemy)enemy.TakeDamage(10000);
            yield return new WaitForSeconds(9.5f);
            try{Require(ActiveMission!=null&&Step==1,"Held defence must complete the stage: step="+Step);}catch(Exception e){Fail(e);}
            Step=ActiveMission!=null?ActiveMission.Points.Length-1:0;if(ActiveMission!=null){ActiveMission.Points[Step]=Player.Position;}
            foreach(var enemy in Enemies)if(enemy&&enemy.MissionEnemy)enemy.TakeDamage(10000);
            yield return new WaitForSeconds(4);
            try{Require(ActiveMission==null&&activities.Encounters[graffiti]==1&&NearbyEncounter()<0,"Finished encounter must be recorded and hidden: "+(ActiveMission!=null?"step "+Step:"done="+activities.Encounters[graffiti]));}catch(Exception e){Fail(e);}
            // Abandoned defence fails.
            activities.Encounters[graffiti]=0;StartEncounter(graffiti);yield return null;yield return null;
            Player.Teleport(StreetEncounters.All[graffiti].Anchor+new Vector3(120,0,0));
            for(float t=0;t<14&&ActiveMission!=null;t+=Time.deltaTime)yield return null;
            try{Require(ActiveMission==null,"Leaving the defence point must fail the stage");}catch(Exception e){Fail(e);}
            CancelMission();ClearMissionEnemies();activities.Encounters=savedEncounters;
            // Finale chapter one builds from the shared journal.
            try{var finale=MakeFinaleMission(4,1);Require(finale.Beats.Length==4&&finale.Contact==FinalAct.Contact&&finale.Done!=null,"Finale chapter must be a story mission");}catch(Exception e){Fail(e);}
            StoryProgress=savedProgress;StoryChoices=savedChoices;SelectRole(0);
            Debug.Log("SUNSET_STORY_CHASE_TAIL_FIGHT_ESCAPE_THEFT_WATCH_DEFEND_ENCOUNTER_OK");
        }
    }
}
