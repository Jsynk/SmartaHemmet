using System;
using System.Collections.Generic;
using System.Text;

namespace SmartaHemmet
{
    public class RobotVacuum
    {
        public string Brand { get; set; }
        public float BatteryLevel { get; set; }

        public RobotVacuum(string Brand, float BatteryLevel)
        {
            this.Brand = Brand;
            this.BatteryLevel = BatteryLevel;
        }

        public void StartCleaning() {
            Console.WriteLine($"{Brand} robot vacuum starts cleaning.");
        }
        public void StopCleaning() {
            Console.WriteLine($"{Brand} robot vacuum stops cleaning.");
        }
        public void PrintCleaningEnergy() {
            Console.WriteLine($"{Brand} robot vacuum uses 0.4 kWh per day.");
        }
    }
}
