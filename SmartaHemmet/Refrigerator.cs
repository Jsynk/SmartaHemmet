using System;
using System.Collections.Generic;
using System.Text;

namespace SmartaHemmet
{
    public class Refrigerator : Appliance
    {
        public float Temperature { get; set; }

        public Refrigerator(string brand, string room, float temperature) : base(brand, room)
        {
            this.Temperature = temperature;
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}, temperature: {Temperature}°";
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} refrigerator starts cooling.");
        }
        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine($"{Brand} refrigerator stops cooling.");
        }
        public override double GetDailyEnergyUsage()
        {
            return 3.6;
        }
        public override void PrintEnergy() {
            Console.WriteLine($"{Brand} refrigerator uses {GetDailyEnergyUsage()} kWh per day.");
        }
    }
}
