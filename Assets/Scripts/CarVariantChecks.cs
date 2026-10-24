using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SunsetState
{
    public sealed partial class GameRoot
    {
        IEnumerator CheckCarVariants(Action<bool> result)
        {
            var names=new HashSet<string>();
            Require(CarVariants.All.Length==27&&FleetCatalog.Personal.Length==45,"27 additional personal cars including 12 luxury variants");
            foreach(var variant in CarVariants.All)
            {
                VehicleMotor car=null;
                try
                {
                    Require(names.Add(variant.Name),"Unique new car name");
                    Require(Array.Exists(FleetCatalog.Personal,e=>e.Name==variant.Title),"Personal garage entry: "+variant.Name);
                    for(int role=0;role<Roles.Length;role++)
                    {
                        var fleet=FleetCatalog.ForRole(role);
                        if(fleet.Length>0)Require(Array.Exists(fleet,e=>e.Name==variant.Title),"Service garage entry: "+role+" / "+variant.Name);
                    }
                    car=WorldBuilder.SpawnCar(this,new Vector3(3400,2,-2100),variant.Title,variant.Paint,false,0,variant.Kind);
                    car.TestControls=Vector2.zero;
                    Require(car.GetComponentInChildren<ModernCarStyle>()!=null,"Detailed styled body: "+variant.Name);
                    CheckCarPaint(car,variant.Paint);
                    Require(car.Wheels.Length==4&&car.Body.mass==variant.Mass,"Four wheels and tuned mass");
                    Require(car.TorqueMultiplier==variant.Torque&&car.SpeedMultiplier==variant.Speed,"Model-specific drivetrain");
                    var data=car.GetComponentInChildren<VehicleModelData>();
                    Require(Vector3.Distance(data.Dimensions,car.Dimensions)<.001f,"Collider and visual dimensions agree");
                    for(int i=0;i<4;i++)
                    {
                        Require(Vector3.Distance(car.Wheels[i].transform.localPosition,data.WheelCenters[i]+Vector3.up*.12f)<.001f,"Wheel colliders match transformed mesh centers");
                        Require(Mathf.Abs(car.Wheels[i].radius-Mathf.Clamp(data.WheelRadii[i],.2f,.7f))<.001f,"Wheel radius matches visual");
                    }
                    int faction=new[]{1,2,4,5,6}[names.Count%5];car.Faction=faction;WorldBuilder.AddServiceDetails(car,faction);
                    Require(car.transform.Find("Service identification"),"Service identification present");
                    if(faction!=6)Require(car.GetComponent<EmergencyLights>(),"Emergency lights present");
                }
                catch(Exception e){Debug.LogError("SUNSET_SMOKE_FAILED "+e);result(false);}
                if(car)
                {
                    yield return new WaitForSeconds(1.4f);
                    car.TestControls=new Vector2(.25f,1);
                    yield return new WaitForSeconds(1.1f);
                    try
                    {
                        Require(car.Speed>4&&car.transform.up.y>.8f,"New car accelerates upright: "+variant.Name+" / "+car.Speed);
                        Require(car.GetComponent<BoxCollider>().bounds.size.x>1,"Physical body collider present");
                        car.Durability=car.MaxDurability*.3f;var damage=car.GetComponent<VehicleBodyDamage>();damage.Refresh();
                        Require(damage.WindowsBroken&&damage.MissingDoors==2,"Variant supports glass and door damage");
                        car.Durability=car.MaxDurability;damage.Refresh();Require(!damage.WindowsBroken&&damage.MissingDoors==0,"Variant can be repaired");
                    }
                    catch(Exception e){Debug.LogError("SUNSET_SMOKE_FAILED "+e);result(false);}
                    Cars.Remove(car);car.gameObject.SetActive(false);Destroy(car.gameObject);
                }
                yield return null;
            }
            Debug.Log("SUNSET_27_NEW_CARS_PERSONAL_SERVICE_WHEELS_TUNING_DRIVING_DAMAGE_REPAIR_OK");
        }
        static void CheckCarPaint(VehicleMotor car,Color expected)
        {
            // Null graphics strips shader properties. Validate these in the real-renderer preview run.
            if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
            bool painted=false;
            foreach(var renderer in car.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="paint")
                foreach(string property in new[]{"_BaseColor","_Color","baseColorFactor"})if(renderer.sharedMaterial.HasProperty(property))
                {Require(Vector4.Distance(renderer.sharedMaterial.GetColor(property),expected)<.001f,"Actual body paint material color");painted=true;}
            Require(painted,"Vehicle body must have a supported paint shader");
        }
    }
}
