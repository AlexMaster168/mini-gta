using System.Collections.Generic;
using UnityEngine;
namespace SunsetState
{
    // Building rules for one kind of neighbourhood.
    public struct Zone
    {
        public float MinHeight,MaxHeight,MinWidth,MaxWidth,MinDepth,MaxDepth,Gap,TowerChance;
        public Color[] Walls;public Color Glass;public float Floor,Bay,Fill;
        public bool Neon,Trees;
    }
    // Street grid description shared by roads, sidewalks, props, traffic and pedestrians.
    public struct StreetGrid
    {
        public Vector3 Center;public int Half;public float Spacing,RoadWidth,Length,Ground,Walk;public Color Asphalt,Pavement;public bool Markings;
        public float RoadHalf=>RoadWidth*.5f;public float Curb=>RoadHalf+Walk*.5f;public float Setback=>RoadHalf+Walk+1.5f;
    }
    public static class CityFill
    {
        static Material facadeBase,water;
        static readonly Dictionary<string,Material> facades=new Dictionary<string,Material>();
        static readonly Dictionary<long,Mesh> meshes=new Dictionary<long,Mesh>();
        static readonly List<Rect> reserved=new List<Rect>();
        static readonly List<Vector3> avoid=new List<Vector3>();
        public static int Buildings,Lamps;
        public static readonly List<StreetGrid> Grids=new List<StreetGrid>();
        const int Solid=~(1<<2);
        // Small street detail and low buildings get camera cull distances (see RuntimeSettings.Apply).
        public const int PropLayer=9,LowRiseLayer=10;
        static GameObject Prop(GameObject obj){obj.layer=PropLayer;var r=obj.GetComponent<Renderer>();if(r)r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;return obj;}
        static readonly Color[] Crowns={new Color(.18f,.35f,.2f),new Color(.24f,.4f,.21f),new Color(.3f,.45f,.22f)};
        static readonly Color[] NeonColors={new Color(1,.2f,.6f),new Color(.2f,.9f,1),new Color(1,.85f,.2f),new Color(.55f,.3f,1),new Color(.3f,1,.45f)};

        public static void Reset(){Buildings=0;Lamps=0;reserved.Clear();avoid.Clear();Grids.Clear();}
        public static void Avoid(Vector3 point){avoid.Add(point);}
        public static void Reserve(Vector3 center,Vector2 size){reserved.Add(new Rect(center.x-size.x*.5f,center.z-size.y*.5f,size.x,size.y));}

        // ---------- materials and meshes ----------
        public static Material Facade(Color wall,Color glass,float floor,float bay,float fill)
        {
            string key=ColorUtility.ToHtmlStringRGB(wall)+ColorUtility.ToHtmlStringRGB(glass)+floor.ToString("F1")+bay.ToString("F1")+fill.ToString("F2");
            if(facades.TryGetValue(key,out var material))return material;
            if(!facadeBase)facadeBase=Resources.Load<Material>("FacadeBase");
            material=facadeBase?new Material(facadeBase):new Material(WorldBuilder.Mat(wall));
            material.color=wall;material.SetColor("_Glass",glass);material.SetFloat("_Floor",floor);material.SetFloat("_Bay",bay);material.SetFloat("_Fill",fill);
            facades[key]=material;return material;
        }
        public static Material Water(Color deep,Color highlight)
        {
            if(!water){var source=Resources.Load<Material>("WaterBase");water=source?new Material(source):new Material(WorldBuilder.Mat(deep));}
            var material=new Material(water);material.color=deep;material.SetColor("_Shallow",highlight);return material;
        }
        public static GameObject AsWater(GameObject surface,Color deep,Color highlight){surface.GetComponent<Renderer>().sharedMaterial=Water(deep,highlight);return surface;}
        // Unit cube whose wall UVs are measured in metres, so windows keep a constant size on any building.
        static Mesh FacadeMesh(Vector3 size)
        {
            long key=((long)Mathf.RoundToInt(size.x*2)<<40)^((long)Mathf.RoundToInt(size.y*2)<<20)^Mathf.RoundToInt(size.z*2);
            if(meshes.TryGetValue(key,out var cached))return cached;
            var vertices=new List<Vector3>();var uvs=new List<Vector2>();var triangles=new List<int>();
            void Face(Vector3 normal,Vector3 u,Vector3 v,float width,float height,bool wall)
            {
                int i=vertices.Count;Vector3 c=normal*.5f;
                vertices.Add(c-u*.5f-v*.5f);vertices.Add(c+u*.5f-v*.5f);vertices.Add(c+u*.5f+v*.5f);vertices.Add(c-u*.5f+v*.5f);
                if(wall){uvs.Add(new Vector2(0,0));uvs.Add(new Vector2(width,0));uvs.Add(new Vector2(width,height));uvs.Add(new Vector2(0,height));}
                else for(int k=0;k<4;k++)uvs.Add(new Vector2(0,-1));
                if(Vector3.Dot(Vector3.Cross(vertices[i+1]-vertices[i],vertices[i+2]-vertices[i]),normal)>0)triangles.AddRange(new[]{i,i+1,i+2,i,i+2,i+3});
                else triangles.AddRange(new[]{i,i+2,i+1,i,i+3,i+2});
            }
            Face(Vector3.right,Vector3.forward,Vector3.up,size.z,size.y,true);Face(Vector3.left,Vector3.forward,Vector3.up,size.z,size.y,true);
            Face(Vector3.forward,Vector3.right,Vector3.up,size.x,size.y,true);Face(Vector3.back,Vector3.right,Vector3.up,size.x,size.y,true);
            Face(Vector3.up,Vector3.right,Vector3.forward,1,1,false);Face(Vector3.down,Vector3.right,Vector3.forward,1,1,false);
            var mesh=new Mesh{name="Facade"};mesh.SetVertices(vertices);mesh.SetUVs(0,uvs);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
            meshes[key]=mesh;return mesh;
        }
        public static GameObject Building(string name,Vector3 foot,Vector3 size,Color wall,Color glass,Transform parent,float floor=3.4f,float bay=3.2f,float fill=.62f)
        {
            var obj=WorldBuilder.Box(name,foot+Vector3.up*size.y*.5f,size,wall,parent);
            obj.GetComponent<MeshFilter>().sharedMesh=FacadeMesh(size);obj.GetComponent<MeshRenderer>().sharedMaterial=Facade(wall,glass,floor,bay,fill);
            Buildings++;return obj;
        }

        // ---------- streets ----------
        // Through roads run north-south; east-west roads are cut between them and sidewalks stop at
        // the kerb, so no two surfaces overlap (no flicker, no kerbs across junctions).
        public static void Streets(Transform root,StreetGrid g,string name)
        {
            Grids.Add(g);float span=g.Half*g.Spacing,half=g.Length*.5f,y=g.Ground+.02f,w=g.RoadWidth;
            var lines=new List<float>();for(int i=-g.Half;i<=g.Half;i++)lines.Add(i*g.Spacing);
            foreach(float p in lines)WorldBuilder.Box(name,g.Center+new Vector3(p,y,0),new Vector3(w,.1f,g.Length),g.Asphalt,root);
            foreach(float p in lines)
            {
                var cuts=new List<float>{-half};foreach(float q in lines){cuts.Add(q-w*.5f);cuts.Add(q+w*.5f);}cuts.Add(half);
                for(int k=0;k+1<cuts.Count;k+=2){float a=cuts[k],b=cuts[k+1];if(b-a<1)continue;WorldBuilder.Box(name,g.Center+new Vector3((a+b)*.5f,y,p),new Vector3(b-a,.1f,w),g.Asphalt,root);}
            }
            if(g.Walk>0)foreach(float p in lines)for(int side=-1;side<=1;side+=2)for(int j=-g.Half;j<g.Half;j++)
            {
                float a=j*g.Spacing+w*.5f,b=(j+1)*g.Spacing-w*.5f,off=p+side*g.Curb;
                WorldBuilder.Box("Sidewalk",g.Center+new Vector3(off,g.Ground+.15f,(a+b)*.5f),new Vector3(g.Walk,.3f,b-a),g.Pavement,root);
                float c=a+g.Walk,d=b-g.Walk;WorldBuilder.Box("Sidewalk",g.Center+new Vector3((c+d)*.5f,g.Ground+.15f,off),new Vector3(d-c,.3f,g.Walk),g.Pavement,root);
            }
            if(!g.Markings)return;var paint=new Color(.94f,.79f,.34f);
            foreach(float p in lines)for(float d=-half+8;d<=half-8;d+=16)
            {
                if(Mathf.Abs(d-Mathf.Round(d/g.Spacing)*g.Spacing)<w*.5f+8||Mathf.Abs(d)>span+w)continue;
                Prop(WorldBuilder.Box("Lane marking",g.Center+new Vector3(p,y+.06f,d),new Vector3(.23f,.02f,6),paint,root,false));
                Prop(WorldBuilder.Box("Lane marking",g.Center+new Vector3(d,y+.06f,p),new Vector3(6,.02f,.23f),paint,root,false));
            }
        }

        // ---------- placement checks ----------
        static bool Free(Vector3 foot,Vector3 size,float ground,float margin=1)
        {
            Vector3 extents=new Vector3(size.x*.5f+margin,4.5f,size.z*.5f+margin);
            if(Physics.CheckBox(new Vector3(foot.x,ground+.42f+extents.y,foot.z),extents,Quaternion.identity,Solid,QueryTriggerInteraction.Ignore))return false;
            Rect r=new Rect(foot.x-size.x*.5f-2,foot.z-size.z*.5f-2,size.x+4,size.z+4);
            foreach(var f in FactionDistricts.Features)if(r.Overlaps(new Rect(f.Position.x-f.Size.x*.5f,f.Position.z-f.Size.y*.5f,f.Size.x,f.Size.y)))return false;
            foreach(var rect in reserved)if(r.Overlaps(rect))return false;
            Rect wide=new Rect(r.x-4,r.y-4,r.width+8,r.height+8);
            foreach(var e in InteriorSystem.Entrances){if(wide.Contains(new Vector2(e.Door.x,e.Door.z)))return false;if(e.StreetMarker.HasValue&&wide.Contains(new Vector2(e.StreetMarker.Value.x,e.StreetMarker.Value.z)))return false;}
            Rect place=new Rect(r.x-12,r.y-12,r.width+24,r.height+24);
            foreach(var p in WorldBuilder.Places)if(place.Contains(new Vector2(p.Position.x,p.Position.z)))return false;
            foreach(var p in avoid)if(place.Contains(new Vector2(p.x,p.z)))return false;
            if(StateBuilder.NearHighway(new Vector2(foot.x,foot.z),Mathf.Max(size.x,size.z)*.5f+18))return false;
            return true;
        }

        // ---------- buildings ----------
        public static void Blocks(Transform root,StreetGrid g,System.Func<Vector3,Zone?> zoneAt,string entrance)
        {
            Physics.SyncTransforms();
            for(int bx=-g.Half;bx<g.Half;bx++)for(int bz=-g.Half;bz<g.Half;bz++)
            {
                float x0=g.Center.x+bx*g.Spacing+g.Setback,x1=g.Center.x+(bx+1)*g.Spacing-g.Setback,z0=g.Center.z+bz*g.Spacing+g.Setback,z1=g.Center.z+(bz+1)*g.Spacing-g.Setback;
                var found=zoneAt(new Vector3((x0+x1)*.5f,g.Ground,(z0+z1)*.5f));if(!found.HasValue)continue;var z=found.Value;
                for(int side=0;side<4;side++)
                {
                    bool row=side<2;float start=row?x0:z0+z.MaxDepth+3,end=row?x1:z1-z.MaxDepth-3,cursor=start;
                    while(end-cursor>z.MinWidth*.7f)
                    {
                        float w=Mathf.Min(Random.Range(z.MinWidth,z.MaxWidth),end-cursor);if(end-cursor-w<z.MinWidth*.7f)w=end-cursor;
                        float d=Random.Range(z.MinDepth,z.MaxDepth),h=Random.Range(z.MinHeight,z.MaxHeight);if(Random.value<z.TowerChance)h*=1.7f;
                        bool corner=row&&(cursor==start||cursor+w>=end-.01f);if(corner)h*=1.15f;
                        Vector3 foot,size;
                        if(side==0){foot=new Vector3(cursor+w*.5f,g.Ground,z0+d*.5f);size=new Vector3(w,h,d);}
                        else if(side==1){foot=new Vector3(cursor+w*.5f,g.Ground,z1-d*.5f);size=new Vector3(w,h,d);}
                        else if(side==2){foot=new Vector3(x0+d*.5f,g.Ground,cursor+w*.5f);size=new Vector3(d,h,w);}
                        else{foot=new Vector3(x1-d*.5f,g.Ground,cursor+w*.5f);size=new Vector3(d,h,w);}
                        if(w>6&&Free(foot,size,g.Ground))Place(root,foot,size,z,side==0?entrance:"City block");
                        cursor+=w+Random.Range(0,z.Gap)+(Random.value<.18f?9:0);
                    }
                }
                if(z.Trees)for(int t=0;t<4;t++){Vector3 p=new Vector3(Random.Range(x0+38,x1-38),g.Ground,Random.Range(z0+38,z1-38));if(x1-x0>80&&Free(p,new Vector3(5,6,5),g.Ground,.5f))Tree(root,p);}
            }
        }
        static int signs;
        static void Place(Transform root,Vector3 foot,Vector3 size,Zone z,string name)
        {
            Color wall=z.Walls[Random.Range(0,z.Walls.Length)];
            var body=Building(name,foot,size,wall,z.Glass,root,z.Floor,z.Bay,z.Fill);
            var roof=new Color(wall.r*.45f,wall.g*.47f,wall.b*.48f);
            var cap=WorldBuilder.Box("Flat roof",foot+Vector3.up*(size.y+.3f),new Vector3(size.x+.5f,.6f,size.z+.5f),roof,root);
            if(size.y<22){body.layer=LowRiseLayer;cap.layer=LowRiseLayer;}
            if(size.y>18)for(int i=0;i<1+Random.Range(0,3);i++)Prop(WorldBuilder.Box("Roof unit",foot+new Vector3(Random.Range(-size.x*.3f,size.x*.3f),size.y+1.3f,Random.Range(-size.z*.3f,size.z*.3f)),new Vector3(Random.Range(2.5f,6),Random.Range(1.4f,3.2f),Random.Range(2.5f,6)),new Color(.55f,.57f,.56f),root,false));
            if(z.Neon&&Random.value<.45f)
            {
                WorldBuilder.Box("Casino neon",foot+Vector3.up*(size.y+1.2f),new Vector3(size.x+.8f,.9f,size.z+.8f),NeonColors[Random.Range(0,NeonColors.Length)],root,false);
                if(signs<14&&size.y>20){signs++;StateBuilder.Sign(foot+new Vector3(0,size.y+5,-size.z*.5f),new[]{"OASIS","ROYAL SUN","LUCKY STAR","MIRAGE BAY","GOLDEN DUNE","NEON PALMS","DESERT ROSE"}[Random.Range(0,7)],root);}
            }
        }
        public static void Tree(Transform root,Vector3 p,float scale=1)
        {
            Prop(WorldBuilder.Box("Tree trunk",p+Vector3.up*2*scale,new Vector3(.6f,4*scale,.6f),new Color(.36f,.28f,.18f),root));
            var crown=GameObject.CreatePrimitive(PrimitiveType.Sphere);crown.name="Tree crown";crown.layer=PropLayer;crown.transform.position=p+Vector3.up*5.2f*scale;crown.transform.localScale=new Vector3(4.6f,5.4f,4.6f)*scale;crown.transform.SetParent(root);
            crown.GetComponent<Renderer>().sharedMaterial=WorldBuilder.Mat(Crowns[Random.Range(0,Crowns.Length)]);Object.Destroy(crown.GetComponent<Collider>());crown.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        public static void Palm(Transform root,Vector3 p)
        {
            float h=Random.Range(6,9);Prop(WorldBuilder.Box("Palm trunk",p+Vector3.up*h*.5f,new Vector3(.45f,h,.45f),new Color(.45f,.34f,.2f),root));
            for(int leaf=0;leaf<4;leaf++){var obj=Prop(WorldBuilder.Box("Palm leaves",p+Vector3.up*h,new Vector3(6.5f,.25f,1.2f),new Color(.16f,.44f,.22f),root,false));obj.transform.rotation=Quaternion.Euler(0,leaf*45+Random.Range(0,20),-10);}
        }

        // ---------- street furniture ----------
        public static void Props(Transform root,StreetGrid g,bool trees,bool palms,float stopChance)
        {
            Physics.SyncTransforms();var pole=new Color(.22f,.24f,.25f);var lamp=new Color(1,.9f,.62f);
            for(int i=-g.Half;i<=g.Half;i++)for(int axis=0;axis<2;axis++)for(int side=-1;side<=1;side+=2)for(int j=-g.Half;j<g.Half;j++)
            {
                float a=j*g.Spacing+g.RoadWidth*.5f+g.Walk+3,b=(j+1)*g.Spacing-g.RoadWidth*.5f-g.Walk-3,line=i*g.Spacing;
                Vector3 At(float along,float offset)=>g.Center+(axis==0?new Vector3(line+side*offset,0,along):new Vector3(along,0,line+side*offset))+Vector3.up*g.Ground;
                Vector3 toRoad=(axis==0?Vector3.right:Vector3.forward)*-side;
                for(float s=a;s<b;s+=46)
                {
                    Vector3 p=At(s,g.RoadHalf+.8f);if(!Free(p,new Vector3(.6f,6,.6f),g.Ground,.2f))continue;
                    Prop(WorldBuilder.Box("Street lamp",p+Vector3.up*3.4f,new Vector3(.22f,6.8f,.22f),pole,root));
                    Prop(WorldBuilder.Box("Lamp head",p+Vector3.up*6.8f+toRoad*.8f,axis==0?new Vector3(1.7f,.22f,.5f):new Vector3(.5f,.22f,1.7f),lamp,root,false));Lamps++;
                    if((trees||palms)&&s+23<b){Vector3 t=At(s+23,g.RoadHalf+.9f);if(Free(t,new Vector3(1,5,1),g.Ground,.3f)){if(palms)Palm(root,t);else Tree(root,t,.8f);}}
                }
                if(g.Walk>=5&&Random.value<stopChance)
                {
                    Vector3 p=At(a+14,g.RoadHalf+g.Walk-.9f);
                    if(Free(p,axis==0?new Vector3(1.6f,3,6):new Vector3(6,3,1.6f),g.Ground,.1f))
                    {
                        Vector3 back=-toRoad*.65f;
                        Prop(WorldBuilder.Box("Bus shelter wall",p+back+Vector3.up*1.3f,axis==0?new Vector3(.12f,2.6f,5.5f):new Vector3(5.5f,2.6f,.12f),new Color(.3f,.45f,.5f),root));
                        Prop(WorldBuilder.Box("Bus shelter roof",p+Vector3.up*2.7f,axis==0?new Vector3(1.8f,.12f,6):new Vector3(6,.12f,1.8f),new Color(.2f,.22f,.24f),root,false));
                        Prop(WorldBuilder.Box("Bench",p+back*.4f+Vector3.up*.45f,axis==0?new Vector3(.5f,.12f,3.5f):new Vector3(3.5f,.12f,.5f),new Color(.4f,.3f,.2f),root));
                        Prop(WorldBuilder.Box("Bus stop sign",p+toRoad*.6f+Vector3.up*1.5f+(axis==0?Vector3.forward:Vector3.right)*3.5f,new Vector3(.12f,3,.12f),new Color(.9f,.75f,.2f),root));
                    }
                }
            }
        }

        // ---------- life ----------
        static List<int[]> Edges(Vector3 center,float radius)
        {
            var list=new List<int[]>();for(int a=0;a<RoadNavigation.NodeCount;a++){Vector3 pa=RoadNavigation.NodePosition(a);if(Vector3.Distance(new Vector3(pa.x,0,pa.z),new Vector3(center.x,0,center.z))>radius)continue;foreach(int b in RoadNavigation.Neighbors(a)){Vector3 pb=RoadNavigation.NodePosition(b);if(Vector3.Distance(new Vector3(pb.x,0,pb.z),new Vector3(center.x,0,center.z))<=radius)list.Add(new[]{a,b});}}
            return list;
        }
        public static void Traffic(GameRoot game,Vector3 center,float radius,int count,float ground)
        {
            var edges=Edges(center,radius);if(edges.Count==0)return;
            for(int i=0;i<count;i++)
            {
                var e=edges[Random.Range(0,edges.Count)];if(RoadFollower.Blocked(e[0],e[1])){if(Random.value<.9f)i--;continue;}Vector3 a=RoadNavigation.NodePosition(e[0]),b=RoadNavigation.NodePosition(e[1]),dir=(b-a).normalized;float len=Vector3.Distance(a,b);
                Vector3 p=a+dir*Random.Range(26,len-26)+Vector3.Cross(Vector3.up,dir)*RoadFollower.Lane;p.y=ground+1;
                VehicleKind kind=Random.value<.1f?VehicleKind.Truck:Random.value<.08f?VehicleKind.Bus:Random.value<.18f?VehicleKind.SUV:Random.value<.1f?VehicleKind.Electric:VehicleKind.Sedan;
                var car=WorldBuilder.SpawnCar(game,p,"Городской автомобиль",Color.HSVToRGB(Random.value,Random.Range(.2f,.6f),Random.Range(.45f,.85f)),true,Quaternion.LookRotation(dir).eulerAngles.y,kind);car.AmbientTraffic=true;
            }
        }
        public static void Parked(GameRoot game,StreetGrid g,int count)
        {
            for(int n=0;n<count;n++)
            {
                int i=Random.Range(-g.Half,g.Half+1),j=Random.Range(-g.Half,g.Half),side=Random.value<.5f?-1:1;bool alongZ=Random.value<.5f;
                float along=j*g.Spacing+Random.Range(g.RoadWidth+14,g.Spacing-g.RoadWidth-14),off=i*g.Spacing+side*(g.RoadHalf-2.2f);
                Vector3 p=g.Center+(alongZ?new Vector3(off,0,along):new Vector3(along,0,off))+Vector3.up*(g.Ground+1);
                float yaw=alongZ?(side>0?0:180):(side>0?270:90);
                var kind=Random.value<.2f?VehicleKind.SUV:Random.value<.12f?VehicleKind.Sport:VehicleKind.Sedan;
                WorldBuilder.SpawnCar(game,p,"Припаркованный автомобиль",Color.HSVToRGB(Random.value,Random.Range(.15f,.55f),Random.Range(.35f,.85f)),false,yaw,kind);
            }
        }
        public static void Pedestrians(StreetGrid g,int count)
        {
            for(int n=0;n<count;n++)
            {
                int i=Random.Range(-g.Half,g.Half+1);bool alongZ=Random.value<.5f;float side=Random.value<.5f?-1:1,line=i*g.Spacing+side*g.Curb;
                int j=Random.Range(-g.Half,g.Half);float along=j*g.Spacing+Random.Range(g.RoadWidth,g.Spacing-g.RoadWidth);
                var npc=new GameObject("Горожанин");npc.transform.position=g.Center+(alongZ?new Vector3(line,0,along):new Vector3(along,0,line))+Vector3.up*(g.Ground+.6f);
                var capsule=npc.AddComponent<CapsuleCollider>();capsule.height=1.8f;capsule.radius=.3f;capsule.center=Vector3.up*.9f;
                CharacterModels.Create(npc.transform,n%3==0?10:0,Color.HSVToRGB(Random.value,.4f,.7f),n%2==0,n%3);
                npc.AddComponent<Pedestrian>().UseGrid(g.Center,g.Spacing,g.Half,g.Curb,alongZ,line);npc.AddComponent<AmbientActorBudget>();
            }
        }

        // ---------- merging ----------
        // Static street geometry and city blocks are merged per material and 300 m cell, so the camera
        // culls and draws a few hundred meshes instead of tens of thousands of boxes. Colliders stay on the
        // original objects. A destroyed building leaves its cell, which is rebuilt without it.
        static readonly HashSet<string> Mergeable=new HashSet<string>{"Lane marking","Street lamp","Lamp head","Sidewalk","City street","City avenue","Vice boulevard","District road","Coastal ring road","Palm leaves","Palm trunk","Bus shelter wall","Bus shelter roof","Bench","Bus stop sign","Race start grid","Shoreline","Park path","Beach umbrella","Beach umbrella pole","Tower leg","Lifeguard tower","Ramp support","Ramp stripe","Highway center line",
            "City building","City block","San Fierro townhouse","Casino district building","Flat roof","Roof unit","Casino neon","Вход"};
        sealed class MergeGroup{public readonly List<MeshFilter> Members=new List<MeshFilter>();public MeshFilter Target;}
        static readonly Dictionary<string,MergeGroup> mergeGroups=new Dictionary<string,MergeGroup>();
        static readonly Dictionary<GameObject,MergeGroup> mergedOwner=new Dictionary<GameObject,MergeGroup>();
        public static int Merged;
        public static void MergeStatic(Transform root)
        {
            const float cell=300;mergeGroups.Clear();mergedOwner.Clear();var templates=new Dictionary<string,MeshRenderer>();
            foreach(var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                if(!Mergeable.Contains(filter.name)||!filter.sharedMesh)continue;
                var renderer=filter.GetComponent<MeshRenderer>();if(!renderer||!renderer.enabled||!renderer.sharedMaterial)continue;
                Vector3 p=renderer.bounds.center;string key=renderer.sharedMaterial.GetInstanceID()+"|"+filter.gameObject.layer+"|"+renderer.shadowCastingMode+"|"+Mathf.FloorToInt(p.x/cell)+"|"+Mathf.FloorToInt(p.z/cell);
                if(!mergeGroups.TryGetValue(key,out var group)){mergeGroups[key]=group=new MergeGroup();templates[key]=renderer;}
                group.Members.Add(filter);mergedOwner[filter.gameObject]=group;renderer.enabled=false;Merged++;
            }
            foreach(var pair in mergeGroups)
            {
                var template=templates[pair.Key];var obj=new GameObject("Merged street geometry");obj.layer=template.gameObject.layer;obj.transform.SetParent(root,false);
                pair.Value.Target=obj.AddComponent<MeshFilter>();var renderer=obj.AddComponent<MeshRenderer>();renderer.sharedMaterial=template.sharedMaterial;renderer.shadowCastingMode=template.shadowCastingMode;renderer.receiveShadows=true;
                Rebuild(pair.Value);
            }
            // Entrance captions are only readable up close; draw them with the street props.
            foreach(var text in root.GetComponentsInChildren<TextMesh>())if(text.name=="Readable sign"&&text.text.StartsWith("ВХОД"))text.gameObject.layer=PropLayer;
        }
        static void Rebuild(MergeGroup group)
        {
            var parts=new List<CombineInstance>();foreach(var member in group.Members)if(member)parts.Add(new CombineInstance{mesh=member.sharedMesh,transform=member.transform.localToWorldMatrix});
            var old=group.Target.sharedMesh;var mesh=new Mesh{name="Merged street",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};mesh.CombineMeshes(parts.ToArray(),true,true);mesh.RecalculateBounds();
            group.Target.sharedMesh=mesh;if(old)Object.Destroy(old);
        }
        // Called when a merged object is destroyed: drop it from its cell mesh.
        public static void Unmerge(GameObject obj)
        {
            if(!obj||!mergedOwner.TryGetValue(obj,out var group))return;mergedOwner.Remove(obj);
            group.Members.RemoveAll(m=>!m||m.gameObject==obj);if(group.Target)Rebuild(group);
        }

        // ---------- horizon ----------
        // Open sea all around the county out past the far clip plane, a sandy shoreline at the ground's
        // edge, distant hills in the haze, and a sky whose lower half matches the sea instead of grey void.
        public static void Horizon(Transform root)
        {
            Color deep=new Color(.09f,.33f,.43f),light=new Color(.3f,.58f,.64f),sand=new Color(.8f,.73f,.53f);
            const float x0=-6000,x1=6000,z0=-3250,z1=7750,far=42000,sea=-.35f;
            void Sea(float ax,float bx,float az,float bz){AsWater(WorldBuilder.Box("Open sea",new Vector3((ax+bx)*.5f,sea,(az+bz)*.5f),new Vector3(bx-ax,.2f,bz-az),deep,root,false),deep,light);}
            Sea(-far,x0,-far,far);Sea(x1,far,-far,far);Sea(x0,x1,-far,z0);Sea(x0,x1,z1,far);
            void Shore(Vector3 c,Vector3 s){WorldBuilder.Box("Shoreline",c,s,sand,root,false);}
            Shore(new Vector3(0,.02f,z0+40),new Vector3(x1-x0,.04f,80));Shore(new Vector3(0,.02f,z1-40),new Vector3(x1-x0,.04f,80));
            Shore(new Vector3(x0+40,.02f,(z0+z1)*.5f),new Vector3(80,.04f,z1-z0));Shore(new Vector3(x1-40,.02f,(z0+z1)*.5f),new Vector3(80,.04f,z1-z0));
            // Islands sit 1.5-3 km off the coast, inside the camera range of the outer districts.
            var hills=new[]{new Vector4(-7700,1600,2600,520),new Vector4(-7500,-1900,2000,380),new Vector4(7900,300,3000,610),new Vector4(7700,4300,2400,450),new Vector4(1500,9700,3600,700),new Vector4(-3600,9500,2800,540),new Vector4(3200,-5300,2200,340),new Vector4(-2600,-5600,2600,420)};
            foreach(var h in hills)
            {
                var hill=GameObject.CreatePrimitive(PrimitiveType.Sphere);hill.name="Distant island";Object.Destroy(hill.GetComponent<Collider>());hill.transform.SetParent(root);
                hill.transform.position=new Vector3(h.x,-h.w*.35f,h.y);hill.transform.localScale=new Vector3(h.z,h.w,h.z*.8f);hill.GetComponent<Renderer>().sharedMaterial=WorldBuilder.Mat(new Color(.36f,.44f,.36f));hill.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            var skySource=Resources.Load<Material>("Sky");
            if(skySource){var sky=new Material(skySource);sky.SetColor("_GroundColor",new Color(.42f,.55f,.6f));RenderSettings.skybox=sky;}
        }
    }
}
