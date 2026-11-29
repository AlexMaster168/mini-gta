using UnityEngine;

namespace SunsetState
{
    public static partial class StateBuilder
    {
        public static readonly Vector3 SanFierro=new Vector3(-2400,1,2100);
        public static readonly Vector3 LasVenturas=new Vector3(2300,1,2200);
        public static readonly Vector3[][] Routes={
            new[]{new Vector3(0,0,800),new Vector3(0,0,1100),new Vector3(-2400,0,1450),new Vector3(-2400,0,1620)},
            new[]{new Vector3(800,0,0),new Vector3(1400,0,0),new Vector3(2300,0,1480),new Vector3(2300,0,1720)},
            new[]{new Vector3(-1840,0,2100),new Vector3(1740,0,2200)}};
        public static string City(Vector3 p)=>ViceCityIsland.Contains(p)?"КОРАЛЛ-БЭЙ":Vector3.Distance(p,SanFierro)<950?"САН-КАРЛО":Vector3.Distance(p,LasVenturas)<1000?"МИРАЖ-СИТИ":Mathf.Abs(p.x)<1250 && p.z<1100?"САН-ОРО":"ТРАССЫ SAN ORO";
        public static void Build(GameRoot game,Transform root)
        {
            City(game,root,SanFierro,false);City(game,root,LasVenturas,true);
            for(int r=0;r<Routes.Length;r++)for(int i=0;i<Routes[r].Length-1;i++)Highway(Routes[r][i],Routes[r][i+1],root,new[]{"LS — SF","LS — LV","SF — LV"}[r]);
            // An original red suspension bridge on the San Fierro route.
            Vector3 bridge=Vector3.Lerp(Routes[0][1],Routes[0][2],.56f);Vector3 direction=(Routes[0][2]-Routes[0][1]).normalized;Vector3 side=Vector3.Cross(Vector3.up,direction);
            for(int tower=-1;tower<=1;tower+=2)for(int bank=-1;bank<=1;bank+=2)
            {
                Vector3 pos=bridge+direction*tower*55+side*bank*15;
                WorldBuilder.Box("San Fierro bridge tower",pos+Vector3.up*20,new Vector3(3,40,3),new Color(.65f,.22f,.15f),root);
                var beam=WorldBuilder.Box("Bridge cable",pos+direction*30+Vector3.up*26,new Vector3(1,1,100),new Color(.6f,.24f,.16f),root,false);beam.transform.rotation=Quaternion.LookRotation(direction)*Quaternion.Euler(15*tower,0,0);
            }
            Sign(new Vector3(-18,9,25),"SAN ORO",root);
            Sign(SanFierro+new Vector3(0,9,35),"SAN CARLO",root);
            Sign(LasVenturas+new Vector3(0,9,35),"MIRAGE CITY",root);
            BuildExpansion(game,root);
        }
        static void Highway(Vector3 a,Vector3 b,Transform root,string title)
        {
            Vector3 delta=b-a;delta.y=0;Vector3 center=(a+b)/2;
            var road=WorldBuilder.Box(title,center+Vector3.up*.065f,new Vector3(26,.12f,delta.magnitude),new Color(.19f,.21f,.22f),root);road.transform.rotation=Quaternion.LookRotation(delta);
            var line=WorldBuilder.Box("Highway center line",center+Vector3.up*.135f,new Vector3(.25f,.02f,delta.magnitude),new Color(.95f,.79f,.3f),root,false);line.transform.rotation=road.transform.rotation;
            Vector3 side=Vector3.Cross(Vector3.up,delta.normalized);
            for(float distance=300;distance<delta.magnitude-300;distance+=450)
            {
                var location=a+delta.normalized*distance+side*22;
                Sign(location+Vector3.up*6,title+"  →",root);
            }
        }
        static void City(GameRoot game,Transform root,Vector3 origin,bool desert)
        {
            Color ground=desert?new Color(.7f,.61f,.42f):new Color(.4f,.48f,.38f);
            WorldBuilder.Box(desert?"Venturas desert":"San Fierro district",origin+Vector3.down*.98f,new Vector3(1700,.1f,1700),ground,root);
            // Streets only; buildings, props, traffic and pedestrians are added by WorldBuilder.Populate
            // after every landmark exists, so the city fills around them instead of through them.
            CityFill.Streets(root,CityGrid(origin),"City avenue");
            if(!desert)
            {
                WorldBuilder.Box("San Fierro harbour",origin+new Vector3(-670,-.8f,0),new Vector3(220,.4f,850),new Color(.36f,.39f,.4f),root);
                for(int i=0;i<18;i++)WorldBuilder.Box("Harbour container",origin+new Vector3(-660+(i%3)*22,2,(i/3)*48-150),new Vector3(12,5,30),Color.HSVToRGB(i*.13f,.5f,.65f),root);
                for(int i=0;i<5;i++)
                {
                    var hill=GameObject.CreatePrimitive(PrimitiveType.Sphere);hill.name="San Fierro hills";hill.transform.SetParent(root);hill.transform.position=origin+new Vector3(-650+i*310,-20,780);hill.transform.localScale=new Vector3(350,150+i*15,350);hill.GetComponent<Renderer>().sharedMaterial=WorldBuilder.Mat(new Color(.35f,.45f,.31f));
                }
            }
            else
            {
                for(int i=-5;i<=5;i++)
                {
                    Vector3 p=origin+new Vector3(i*100,0,650);
                    WorldBuilder.Box("Desert cactus",p+Vector3.up*3,new Vector3(1.2f,6,1.2f),new Color(.3f,.4f,.22f),root);
                }
            }
            WorldBuilder.SpawnCar(game,origin+new Vector3(-7,0,12),desert?"Mirage Sport":"Carlo Roadster",desert?new Color(.85f,.65f,.25f):new Color(.25f,.55f,.7f),false,90,desert?VehicleKind.Sport:VehicleKind.Motorcycle);
            var heli=WorldBuilder.SpawnCar(game,origin+new Vector3(0,0,-35),"Городской Kestrel",new Color(.7f,.7f,.68f),false,0,VehicleKind.Helicopter);
        }
        public static StreetGrid CityGrid(Vector3 origin)=>new StreetGrid{Center=new Vector3(origin.x,0,origin.z),Half=3,Spacing=160,RoadWidth=24,Length=1120,Ground=.07f,Walk=6,Asphalt=new Color(.19f,.21f,.22f),Pavement=new Color(.57f,.56f,.5f),Markings=true};
        // True when a point lies within radius of any intercity highway centre line.
        public static bool NearHighway(Vector2 p,float radius)
        {
            foreach(var set in new[]{Routes,ExpansionRoutes})foreach(var route in set)for(int i=0;i+1<route.Length;i++)
            {Vector2 a=new Vector2(route[i].x,route[i].z),b=new Vector2(route[i+1].x,route[i+1].z),d=b-a;float t=Mathf.Clamp01(Vector2.Dot(p-a,d)/d.sqrMagnitude);if(Vector2.Distance(p,a+d*t)<radius)return true;}
            return false;
        }
        public static void Sign(Vector3 position,string text,Transform parent)
        {
            var obj=new GameObject(text);obj.transform.position=position;obj.transform.SetParent(parent);obj.transform.rotation=Quaternion.Euler(0,180,0);
            var label=obj.AddComponent<TextMesh>();label.text=text;label.fontSize=50;label.characterSize=.13f;label.anchor=TextAnchor.MiddleCenter;label.color=new Color(.9f,.96f,.85f);
            WorldBuilder.SetFont(label);
        }
    }
}
