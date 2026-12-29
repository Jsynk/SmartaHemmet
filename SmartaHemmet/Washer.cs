using System;
using System.Collections.Generic;
using System.Text;

namespace SmartaHemmet
{
    public class Washer : Appliance
    {
        public float CapacityKg { get; set; }

        public Washer(string brand, string room, float capacityKg): base(brand, room)
        {
            this.CapacityKg = capacityKg;
        }
        public override string GetInfo()
        {
            return $"{base.GetInfo()}, capacity: {CapacityKg}kg";
        }
        public override void TurnOn() {
            base.TurnOn();
            Console.WriteLine($"{Brand} washer starts washing.");
        }
        public override void TurnOff() {
            base.TurnOff();
            Console.WriteLine($"{Brand} washer stops washing.");
        }
        public override double GetDailyEnergyUsage()
        {
            return 1.2;
        }
        public override void PrintEnergy() {
            Console.WriteLine($"{Brand} washer uses {GetDailyEnergyUsage()} kWh per day.");
        }
    }
}
