using System;
using System.Collections.Generic;
using System.Text;

namespace SmartaHemmet
{
    public class CoffeeMachine: Appliance
    {
        public float CupsPerBrew { get; set; }
        public CoffeeMachine(string brand, string room, float cupsPerBrew) : base(brand, room)
        {
            this.CupsPerBrew = cupsPerBrew;
        }
        public override string GetInfo()
        {
            return $"{base.GetInfo()}, cups per brew: {CupsPerBrew}";
        }
        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} coffeemachine started.");
        }
        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine($"{Brand} coffeemachine stopped.");
        }
        public override double GetDailyEnergyUsage()
        {
            return 0.3;
        }
        public override void PrintEnergy()
        {
            Console.WriteLine($"{Brand} coffeemachine uses {GetDailyEnergyUsage()} kWh per day.");
        }
    }
}
