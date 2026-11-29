using UnityEngine;
namespace SunsetState
{
    // A drivable bridge from the desert airfield district to the island. The island keeps its visa rules:
    // a checkpoint barrier at the island end opens only with a valid visa (or when leaving the island).
    public static class CoralBridge
    {
        public const float Z=5880,LandStart=2760,RampUp=3080,DeckStart=3150,DeckEnd=3470,IslandLanding=3540,RingEdge=3566;
        public const float DeckTop=3.2f,IslandTop=.32f,Width=16;
        public static readonly Vector3 Checkpoint=new Vector3(3553,0,Z);
        // Road-graph link: district junction → bridge → first island junction.
        public static readonly Vector3[] Route={new Vector3(2760,0,5360),new Vector3(2760,0,Z),new Vector3(3660,0,Z)};
        public static void Build(Transform root)
        {
            var asphalt=new Color(.2f,.22f,.24f);var concrete=new Color(.62f,.6f,.56f);var rail=new Color(.85f,.86f,.84f);
            // Approach road on land: north from the district grid, then east to the shore.
            WorldBuilder.Box("Bridge approach",new Vector3(LandStart,.02f,(5625+Z)*.5f+5),new Vector3(22,.1f,Z-5625+10),asphalt,root);
            WorldBuilder.Box("Bridge approach",new Vector3((LandStart+11+RampUp)*.5f,.02f,Z),new Vector3(RampUp-LandStart-11,.1f,Width),asphalt,root);
            Slope(root,RampUp,.07f,DeckStart,DeckTop,asphalt);
            WorldBuilder.Box("Bridge deck",new Vector3((DeckStart+DeckEnd)*.5f,DeckTop-.25f,Z),new Vector3(DeckEnd-DeckStart+.5f,.5f,Width),asphalt,root);
            Slope(root,DeckEnd,DeckTop,IslandLanding,IslandTop,asphalt);
            WorldBuilder.Box("Bridge approach",new Vector3((IslandLanding+RingEdge)*.5f,IslandTop-.05f,Z),new Vector3(RingEdge-IslandLanding+.5f,.1f,Width),asphalt,root);
            // Railings with colliders so cars do not drop into the sea, pillars, lamps and two towers.
            foreach(int side in new[]{-1,1})
            {
                for(float x=RampUp;x<IslandLanding;x+=20)
                {
                    float top=Height(x),next=Height(Mathf.Min(x+20,IslandLanding));
                    var bar=WorldBuilder.Box("Bridge railing",new Vector3(x+10,(top+next)*.5f+.55f,Z+side*(Width*.5f+.15f)),new Vector3(20.2f,1.1f,.3f),rail,root);
                    bar.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(next-top,20)*Mathf.Rad2Deg);
                }
                for(float x=DeckStart;x<=DeckEnd;x+=40)
                {
                    WorldBuilder.Box("Bridge pillar",new Vector3(x,(DeckTop-.5f-6)*.5f,Z+side*5),new Vector3(2.2f,DeckTop-.5f+6,2.2f),concrete,root);
                    WorldBuilder.Box("Street lamp",new Vector3(x+20,DeckTop+3.4f,Z+side*(Width*.5f-.5f)),new Vector3(.22f,6.8f,.22f),new Color(.22f,.24f,.25f),root);
                    WorldBuilder.Box("Lamp head",new Vector3(x+20,DeckTop+6.8f,Z+side*(Width*.5f-1.3f)),new Vector3(.5f,.22f,1.7f),new Color(1,.9f,.62f),root,false);
                }
                foreach(float x in new[]{DeckStart+70,DeckEnd-70})
                {
                    WorldBuilder.Box("Bridge tower",new Vector3(x,DeckTop+11,Z+side*(Width*.5f+1.6f)),new Vector3(2.4f,22,2.4f),new Color(.95f,.55f,.45f),root);
                    WorldBuilder.Box("Bridge cable",new Vector3((DeckStart+DeckEnd)*.5f,DeckTop+15,Z+side*(Width*.5f+1.6f)),new Vector3(DeckEnd-DeckStart-140,.4f,.4f),new Color(.95f,.55f,.45f),root,false);
                }
            }
            foreach(float x in new[]{DeckStart+70,DeckEnd-70})WorldBuilder.Box("Bridge tower beam",new Vector3(x,DeckTop+21.5f,Z),new Vector3(2.4f,1.6f,Width+5.6f),new Color(.95f,.55f,.45f),root);
            StateBuilder.Sign(new Vector3(DeckStart+70,DeckTop+18,Z),"КОРАЛЛОВЫЙ МОСТ",root);
            // Visa checkpoint at the island end.
            WorldBuilder.Box("Checkpoint booth",Checkpoint+new Vector3(0,IslandTop+1.5f,Width*.5f+3.5f),new Vector3(4,3,4),new Color(.3f,.62f,.68f),root);
            WorldBuilder.Box("Checkpoint roof",Checkpoint+new Vector3(0,IslandTop+5,0),new Vector3(6,.3f,Width+8),new Color(.18f,.24f,.28f),root,false);
            foreach(int side in new[]{-1,1})WorldBuilder.Box("Checkpoint post",Checkpoint+new Vector3(0,IslandTop+2.5f,side*(Width*.5f+.5f)),new Vector3(.4f,5,.4f),Color.gray,root,false);
            InteriorSystem.Label(Checkpoint+new Vector3(-3.2f,IslandTop+4.2f,0),"КПП КОРАЛЛ-БЭЙ · ВИЗА · E",root,.06f);
            var gate=new GameObject("Bridge visa gate");gate.transform.position=Checkpoint+new Vector3(0,IslandTop+1.1f,-Width*.5f);// Kept outside the static world root: batched meshes cannot move.
            var arm=WorldBuilder.Box("Visa barrier",Checkpoint+new Vector3(0,IslandTop+1.1f,0),new Vector3(.25f,.25f,Width),new Color(.95f,.25f,.2f),null,true);arm.transform.SetParent(gate.transform,true);
            gate.AddComponent<VisaBarrier>().Arm=arm.transform;
            CityFill.Reserve(new Vector3((LandStart+IslandLanding)*.5f,0,Z),new Vector2(IslandLanding-LandStart,Width+30));
        }
        public static float Height(float x)=>x<=RampUp?.07f:x<DeckStart?Mathf.Lerp(.07f,DeckTop,(x-RampUp)/(DeckStart-RampUp)):x<=DeckEnd?DeckTop:x<IslandLanding?Mathf.Lerp(DeckTop,IslandTop,(x-DeckEnd)/(IslandLanding-DeckEnd)):IslandTop;
        static void Slope(Transform root,float x0,float y0,float x1,float y1,Color color)
        {
            float length=Mathf.Sqrt((x1-x0)*(x1-x0)+(y1-y0)*(y1-y0)),angle=Mathf.Atan2(y1-y0,x1-x0)*Mathf.Rad2Deg;
            var ramp=WorldBuilder.Box("Bridge ramp",new Vector3((x0+x1)*.5f,(y0+y1)*.5f-.25f,Z),new Vector3(length+.6f,.5f,Width),color,root);
            ramp.transform.rotation=Quaternion.Euler(0,0,angle);
        }
    }
    public sealed class VisaBarrier:MonoBehaviour
    {
        public Transform Arm;float angle;
        void Update()
        {
            var game=GameRoot.Instance;if(!game||!game.Playing||game.Panel!=""||!game.Player)return;
            bool near=Vector3.Distance(game.Player.Position,transform.position)<35;
            bool open=near&&(game.VisaRemaining>0||game.OnVice);
            angle=Mathf.MoveTowards(angle,open?80:0,Time.deltaTime*70);transform.localRotation=Quaternion.Euler(-angle,0,0);
        }
    }
}
