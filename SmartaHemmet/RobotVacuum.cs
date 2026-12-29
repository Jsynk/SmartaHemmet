using System;
using System.Collections.Generic;
using System.Text;

namespace SmartaHemmet
{
    public class RobotVacuum: Appliance
    {
        public float BatteryLevel { get; set; }

        public RobotVacuum(string brand, string room, float batteryLevel) : base(brand, room)
        {
            this.BatteryLevel = batteryLevel;
        }
        public override string GetInfo()
        {
            return $"{base.GetInfo()}, battery level: {BatteryLevel}%";
        }
        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} robot vacuum starts cleaning.");
        }
        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine($"{Brand} robot vacuum stops cleaning.");
        }
        public override double GetDailyEnergyUsage()
        {
            return 0.4;
        }
        public override void PrintEnergy() {
            Console.WriteLine($"{Brand} robot vacuum uses {GetDailyEnergyUsage()} kWh per day.");
        }
    }
}
