using UnityEngine;

namespace SunsetState
{
    // Original variants of the licensed base meshes, not manufacturer models.
    public sealed class CarVariant
    {
        public readonly string Name, Description;
        public readonly VehicleKind Kind;
        public readonly Vector3 Scale;
        public readonly float Roof, Torque, Speed, Mass;
        public readonly Color Paint;
        public CarVariant(string name, VehicleKind kind, string description, Vector3 scale,
            float roof, float torque, float speed, float mass, Color paint)
        { Name=name; Kind=kind; Description=description; Scale=scale; Roof=roof;
          Torque=torque; Speed=speed; Mass=mass; Paint=paint; }
        public string Title=>Name+" · стилизация";
        public VehicleEntry Entry=>new VehicleEntry(Title,Kind,Description);
    }

    public static class CarVariants
    {
        public static readonly CarVariant[] All={
            new CarVariant("Toyota Camry",VehicleKind.Sedan,"Комфортный седан · плавный разгон",new Vector3(1.02f,1,1.08f),.96f,1.08f,1.04f,1530,new Color(.78f,.8f,.83f)),
            new CarVariant("Toyota Land Cruiser 300",VehicleKind.SUV,"Большой внедорожник · тяжёлый и тяговитый",new Vector3(1.1f,1.1f,1.12f),1.04f,1.3f,1.03f,2490,new Color(.86f,.85f,.79f)),
            new CarVariant("Toyota Supra RZ",VehicleKind.Sport,"Низкое купе · быстрый задний привод",new Vector3(1.01f,.93f,.93f),.66f,1.22f,1.08f,1520,new Color(.83f,.13f,.12f)),
            new CarVariant("Toyota RAV4",VehicleKind.SUV,"Компактный кроссовер · городской полный привод",new Vector3(.96f,.96f,.96f),.95f,1.07f,1,1680,new Color(.2f,.42f,.48f)),
            new CarVariant("Porsche Cayenne",VehicleKind.SUV,"Спортивный SUV · мощный разгон",new Vector3(1.05f,1.01f,1.08f),.88f,1.48f,1.29f,2170,new Color(.24f,.28f,.33f)),
            new CarVariant("Porsche Panamera",VehicleKind.Sport,"Низкий представительский фастбэк",new Vector3(1.07f,.98f,1.14f),.78f,1.3f,1.08f,1950,new Color(.49f,.54f,.59f)),
            new CarVariant("Nissan GT-R",VehicleKind.Sport,"Широкое спортивное купе · резкий старт",new Vector3(1.06f,.96f,1.01f),.72f,1.34f,1.1f,1750,new Color(.56f,.59f,.65f)),
            new CarVariant("Lexus LX 600",VehicleKind.SUV,"Тяжёлый премиальный внедорожник",new Vector3(1.12f,1.12f,1.15f),1.02f,1.38f,1.08f,2580,new Color(.12f,.15f,.19f)),
            new CarVariant("Range Rover Sport",VehicleKind.SUV,"Дорожный SUV · устойчивый полный привод",new Vector3(1.07f,1.04f,1.07f),.94f,1.35f,1.17f,2310,new Color(.19f,.31f,.24f)),
            new CarVariant("Ford Mustang GT",VehicleKind.Sport,"Маслкар · длинное купе с антикрылом",new Vector3(1.09f,.96f,1.08f),.71f,1.28f,1.05f,1740,new Color(.83f,.5f,.08f)),
            new CarVariant("Chevrolet Camaro SS",VehicleKind.Sport,"Широкое купе · мощная тяга",new Vector3(1.12f,.93f,1.06f),.65f,1.32f,1.06f,1710,new Color(.9f,.68f,.08f)),
            new CarVariant("Dodge Charger",VehicleKind.Sport,"Большой спортивный седан",new Vector3(1.1f,1.02f,1.18f),.87f,1.4f,1.04f,2010,new Color(.38f,.17f,.5f)),
            new CarVariant("Honda Civic Type R",VehicleKind.Sport,"Лёгкий городской спорт · большое антикрыло",new Vector3(.96f,1.02f,.98f),.9f,1.08f,.93f,1420,new Color(.88f,.89f,.88f)),
            new CarVariant("Volkswagen Golf GTI",VehicleKind.Sedan,"Компактный городской автомобиль",new Vector3(.96f,1.03f,.86f),1,1.15f,1.02f,1380,new Color(.7f,.09f,.13f)),
            new CarVariant("Mercedes AMG GT",VehicleKind.Supercar,"Широкое низкое купе · высокая скорость",new Vector3(1.1f,.94f,1.04f),.6f,1.12f,1.03f,1670,new Color(.16f,.52f,.35f)),
            new CarVariant("Mercedes AMG G63",VehicleKind.SUV,"Гелик · высокий тяжёлый внедорожник",new Vector3(1.08f,1.18f,1.04f),1.08f,1.5f,1.16f,2560,new Color(.12f,.13f,.15f)),
            new CarVariant("BMW M8 Competition",VehicleKind.Supercar,"Широкое спортивное купе",new Vector3(1.09f,.96f,1.12f),.69f,1.17f,1.02f,1885,new Color(.18f,.26f,.53f)),
            new CarVariant("BMW X6 M",VehicleKind.SUV,"Спортивный SUV с низкой крышей",new Vector3(1.12f,1.06f,1.12f),.83f,1.55f,1.27f,2295,new Color(.46f,.14f,.11f)),
            new CarVariant("BMW i7",VehicleKind.Electric,"Большой тихий электроседан",new Vector3(1.07f,1.06f,1.23f),.95f,1.18f,1.04f,2640,new Color(.24f,.29f,.34f)),
            new CarVariant("Lamborghini Aventador",VehicleKind.Supercar,"Низкий широкий суперкар",new Vector3(1.14f,.9f,1.04f),.52f,1.22f,1.08f,1575,new Color(.92f,.39f,.055f)),
            new CarVariant("Lamborghini Urus",VehicleKind.SUV,"Быстрый люксовый кроссовер",new Vector3(1.13f,1.04f,1.15f),.8f,1.65f,1.35f,2200,new Color(.85f,.69f,.055f)),
            new CarVariant("Rolls-Royce Phantom",VehicleKind.Sedan,"Длинный представительский седан",new Vector3(1.13f,1.12f,1.28f),1.03f,1.55f,1.13f,2610,new Color(.25f,.17f,.24f)),
            new CarVariant("Rolls-Royce Cullinan",VehicleKind.SUV,"Тяжёлый высокий люксовый SUV",new Vector3(1.15f,1.16f,1.2f),1.04f,1.48f,1.17f,2660,new Color(.75f,.73f,.67f)),
            new CarVariant("Bentley Continental GT",VehicleKind.Sport,"Большое комфортное купе",new Vector3(1.12f,1.02f,1.12f),.77f,1.4f,1.1f,2240,new Color(.11f,.29f,.25f)),
            new CarVariant("Bentley Bentayga",VehicleKind.SUV,"Комфортный премиальный внедорожник",new Vector3(1.12f,1.08f,1.17f),.97f,1.46f,1.22f,2440,new Color(.53f,.56f,.62f)),
            new CarVariant("Bugatti Chiron",VehicleKind.Supercar,"Тяжёлый гиперкар · самый быстрый вариант",new Vector3(1.17f,.92f,1.03f),.56f,1.45f,1.15f,1995,new Color(.09f,.32f,.65f)),
            new CarVariant("Aston Martin DBX",VehicleKind.SUV,"Спортивный дорожный SUV",new Vector3(1.09f,1.04f,1.12f),.86f,1.5f,1.26f,2245,new Color(.31f,.43f,.29f))
        };
        public static CarVariant Find(string title)
        {
            foreach(var variant in All)if(title==variant.Title)return variant;
            return null;
        }
        public static void Tune(VehicleMotor car,CarVariant variant)
        {
            if(variant==null)return;
            car.TorqueMultiplier=variant.Torque;car.SpeedMultiplier=variant.Speed;
            car.Body.mass=variant.Mass;
            // Keep suspension sag and damping proportional to the actual vehicle mass.
            float ratio=variant.Mass/(variant.Kind==VehicleKind.SUV?1850:1400);
            foreach(var wheel in car.Wheels)
            {var spring=wheel.suspensionSpring;spring.spring*=ratio;spring.damper*=Mathf.Sqrt(ratio);wheel.suspensionSpring=spring;}
        }
    }
}
