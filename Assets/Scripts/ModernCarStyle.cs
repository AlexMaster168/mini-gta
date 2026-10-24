using System.Collections.Generic;
using UnityEngine;
namespace SunsetState
{
    // Original variations of the locally licensed sedan/SUV; these are not manufacturer CAD models.
    public sealed class ModernCarStyle:MonoBehaviour
    {
        readonly List<Mesh> owned=new List<Mesh>();readonly List<Material> materials=new List<Material>();public int DeformedMeshes=>owned.Count;
        public static void Apply(GameObject visual,VehicleKind kind,string title,Color paint)
        {
            bool super=kind==VehicleKind.Supercar,electric=kind==VehicleKind.Electric;
            if(!super&&!electric&&!title.Contains("стилизация"))return;
            var variant=CarVariants.Find(title);
            var style=visual.AddComponent<ModernCarStyle>();float compression=variant!=null?variant.Roof:super?.55f:electric?.85f:1;
            Vector3 scale=variant!=null?variant.Scale:Vector3.one;
            var data=visual.GetComponent<VehicleModelData>();
            foreach(var filter in visual.GetComponentsInChildren<MeshFilter>())
            {
                bool body=filter.transform.parent&&filter.transform.parent.name=="Body";
                if(!body&&variant==null)continue;
                var mesh=Instantiate(filter.sharedMesh);var vertices=mesh.vertices;
                for(int i=0;i<vertices.Length;i++)
                {if(body&&vertices[i].y>.5f)vertices[i].y=.5f+(vertices[i].y-.5f)*compression;vertices[i]=Vector3.Scale(vertices[i],scale);}
                mesh.vertices=vertices;mesh.RecalculateBounds();mesh.RecalculateNormals();filter.sharedMesh=mesh;style.owned.Add(mesh);
            }
            foreach(var renderer in visual.GetComponentsInChildren<MeshRenderer>())if(renderer.name.ToLowerInvariant().Contains("paint"))
            {
                var material=new Material(renderer.sharedMaterial);
                foreach(string property in new[]{"_BaseColor","_Color","baseColorFactor"})if(material.HasProperty(property))material.SetColor(property,paint);
                renderer.sharedMaterial=material;style.materials.Add(material);
            }
            data.Dimensions=Vector3.Scale(new Vector3(data.Dimensions.x,.5f+(data.Dimensions.y-.5f)*compression,data.Dimensions.z),scale);
            if(variant!=null)
            {
                data.WheelCenters=(Vector3[])data.WheelCenters.Clone();data.WheelRadii=(float[])data.WheelRadii.Clone();
                for(int i=0;i<data.WheelCenters.Length;i++)
                {data.WheelCenters[i]=Vector3.Scale(data.WheelCenters[i],scale);data.WheelRadii[i]*=scale.y;visual.transform.Find("Wheel"+i).localPosition=data.WheelCenters[i];}
            }
            float front=data.Dimensions.z*.48f;
            Add(visual.transform,"LED running lights L",new Vector3(-.66f,.78f,front),new Vector3(.51f,.035f,.035f),new Color(.72f,.9f,1));
            Add(visual.transform,"LED running lights R",new Vector3(.66f,.78f,front),new Vector3(.51f,.035f,.035f),new Color(.72f,.9f,1));
            if(super){Add(visual.transform,"Rear wing",new Vector3(0,1.04f,-front*.8f),new Vector3(1.85f,.08f,.42f),Color.black);foreach(int side in new[]{-1,1})Add(visual.transform,"Wing support",new Vector3(side*.55f,.89f,-front*.8f),new Vector3(.07f,.3f,.13f),Color.black);}
            if(electric)Add(visual.transform,"Electric smooth front",new Vector3(0,.64f,front),new Vector3(1.1f,.23f,.035f),new Color(.17f,.2f,.23f));
            else if(title.Contains("BMW"))foreach(int side in new[]{-1,1})Add(visual.transform,"Twin grille",new Vector3(side*.16f,.67f,front),new Vector3(.25f,.22f,.04f),Color.black);
            else Add(visual.transform,"Sport grille",new Vector3(0,.63f,front),new Vector3(.83f,.22f,.04f),Color.black);
            if(variant!=null)
            {
                float width=data.Dimensions.x,roof=data.Dimensions.y;
                Add(visual.transform,"Rear LED strip",new Vector3(0,.73f,-front),new Vector3(width*.72f,.045f,.045f),new Color(.8f,.03f,.025f));
                if(kind==VehicleKind.SUV)
                {
                    foreach(int side in new[]{-1,1})
                    {
                        Add(visual.transform,"Roof rail",new Vector3(side*width*.34f,roof+.02f,-.15f),new Vector3(.045f,.055f,data.Dimensions.z*.46f),Color.black);
                        foreach(int end in new[]{-1,1})Add(visual.transform,"Roof rail foot",new Vector3(side*width*.34f,roof-.04f,-.15f+end*data.Dimensions.z*.18f),new Vector3(.06f,.14f,.1f),Color.black);
                        Add(visual.transform,"Side step",new Vector3(side*width*.48f,.3f,0),new Vector3(.13f,.08f,data.Dimensions.z*.48f),new Color(.15f,.17f,.19f));
                    }
                }
                if(title.Contains("Cayenne")||title.Contains("Panamera"))Add(visual.transform,"Wide lower intake",new Vector3(0,.43f,front),new Vector3(width*.78f,.13f,.05f),Color.black);
                if(title.Contains("LX 600")||title.Contains("Land Cruiser"))
                    for(int bar=0;bar<5;bar++)Add(visual.transform,"SUV grille bar",new Vector3(0,.47f+bar*.09f,front+.03f),new Vector3(width*.53f,.025f,.05f),new Color(.6f,.64f,.68f));
                if(title.Contains("Rolls-Royce")||title.Contains("Bentley"))
                    for(int bar=-4;bar<=4;bar++)Add(visual.transform,"Luxury grille slat",new Vector3(bar*.075f,.69f,front+.05f),new Vector3(.025f,.35f,.045f),new Color(.7f,.73f,.76f));
                if(title.Contains("G63"))
                {
                    Add(visual.transform,"Rear spare cover",new Vector3(0,.95f,-front-.12f),new Vector3(.78f,.78f,.22f),paint);
                    Add(visual.transform,"Heavy front bumper",new Vector3(0,.36f,front+.06f),new Vector3(width*.9f,.18f,.16f),new Color(.16f,.18f,.2f));
                }
                if(!super&&(title.Contains("Supra")||title.Contains("GT-R")||title.Contains("Mustang")||title.Contains("Type R")))
                    Add(visual.transform,"Sport rear spoiler",new Vector3(0,.5f+(.95f*compression),-front*.82f),new Vector3(width*.85f,.065f,.24f),Color.black);
            }
        }
        static void Add(Transform parent,string name,Vector3 position,Vector3 size,Color color){var obj=WorldBuilder.Box(name,Vector3.zero,size,color,null,false);obj.transform.SetParent(parent,false);obj.transform.localPosition=position;}
        void OnDestroy(){foreach(var mesh in owned)if(mesh)Destroy(mesh);foreach(var material in materials)if(material)Destroy(material);}
    }
}
