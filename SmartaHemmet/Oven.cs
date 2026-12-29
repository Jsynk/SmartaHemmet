using System;
using System.Collections.Generic;
using System.Text;

namespace SmartaHemmet
{
    public class Oven: Appliance
    {
        public float MaxTemperature { get; set; }

        public Oven(string brand, string room, float maxTemperature) : base(brand, room)
        {
            this.MaxTemperature = maxTemperature;
        }
        public override string GetInfo()
        {
            return $"{base.GetInfo()}, max temperature: {MaxTemperature}°";
        }
        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} oven starts heating.");
        }
        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine($"{Brand} oven stops heating.");
        }
        public override double GetDailyEnergyUsage()
        {
            return 2.5;
        }
        public override void PrintEnergy()
        {
            Console.WriteLine($"{Brand} oven uses {GetDailyEnergyUsage()} kWh per day.");
        }
    }
}
