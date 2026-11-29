using System.Collections.Generic;
using UnityEngine;
namespace SunsetState
{
    public sealed class WorldDestructible:MonoBehaviour
    {
        public float Health;public bool Destroyed {get;private set;}public BoxCollider Shape {get;private set;}
        readonly List<GameObject> facade=new List<GameObject>();
        public void Initialize(float health){Health=health;Shape=GetComponent<BoxCollider>();}
        public static void Configure(GameObject obj,string name,Vector3 size)
        {
            bool building=name=="City building"||name=="City block"||name=="Casino district building"||name=="San Fierro townhouse"||name=="Research lab"||name=="Field hospital"||WorldBuilder.Places.Exists(p=>p.Name==name);
            bool prop=name=="Supply crate"||name=="Fuel barrel"||name=="Outpost cover"||name=="Tree trunk";
            if(building||prop)obj.AddComponent<WorldDestructible>().Initialize(building?600:90);
        }
        // Links roofs, window strips and crowns to the building under them so they vanish together.
        // Surfaces are bucketed on a 64 m grid; each building only scans the cells it covers.
        public static void BindWorld(Transform world)
        {
            const float cell=64;var buckets=new Dictionary<long,List<KeyValuePair<Vector3,GameObject>>>();
            long Key(int x,int z)=>((long)x<<32)^(uint)z;
            foreach(var renderer in world.GetComponentsInChildren<MeshRenderer>())
            {
                string label=renderer.name.ToLowerInvariant();if(!(label.Contains("roof")||label.Contains("windows")||label.Contains("crown")||label.Contains("окно фасада")))continue;
                Vector3 p=renderer.bounds.center;long key=Key(Mathf.FloorToInt(p.x/cell),Mathf.FloorToInt(p.z/cell));
                if(!buckets.TryGetValue(key,out var list))buckets[key]=list=new List<KeyValuePair<Vector3,GameObject>>();list.Add(new KeyValuePair<Vector3,GameObject>(p,renderer.gameObject));
            }
            foreach(var item in world.GetComponentsInChildren<WorldDestructible>())
            {
                Bounds bounds=item.Shape.bounds;
                int x0=Mathf.FloorToInt((bounds.min.x-1.5f)/cell),x1=Mathf.FloorToInt((bounds.max.x+1.5f)/cell),z0=Mathf.FloorToInt((bounds.min.z-1.5f)/cell),z1=Mathf.FloorToInt((bounds.max.z+1.5f)/cell);
                for(int x=x0;x<=x1;x++)for(int z=z0;z<=z1;z++)
                {
                    if(!buckets.TryGetValue(Key(x,z),out var list))continue;
                    foreach(var entry in list){Vector3 p=entry.Key;if(Mathf.Abs(p.x-bounds.center.x)<bounds.extents.x+1.5f && Mathf.Abs(p.z-bounds.center.z)<bounds.extents.z+1.5f && p.y>=bounds.min.y && p.y<=bounds.max.y+4)item.facade.Add(entry.Value);}
                }
            }
        }
        public void Damage(float amount)
        {
            if(Destroyed)return;Health=Mathf.Max(0,Health-amount);if(Health>0)return;Destroyed=true;var bounds=Shape.bounds;Shape.enabled=false;
            foreach(var renderer in GetComponents<Renderer>())renderer.enabled=false;
            foreach(var part in facade)if(part){foreach(var collider in part.GetComponents<Collider>())collider.enabled=false;foreach(var renderer in part.GetComponents<Renderer>())renderer.enabled=false;CityFill.Unmerge(part);}
            CityFill.Unmerge(gameObject);
            InteriorSystem.Entrances.RemoveAll(e=>e.Shell==gameObject);
            var rubble=WorldBuilder.Box("Rubble",new Vector3(transform.position.x,bounds.min.y+.12f,transform.position.z),new Vector3(Mathf.Min(12,transform.localScale.x),.24f,Mathf.Min(10,transform.localScale.z)),new Color(.25f,.23f,.2f),null,false);
            VehicleDestruction.ExplosionEffect(transform.position,false);
        }
    }
}
