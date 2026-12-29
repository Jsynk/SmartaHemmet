using System;
using System.Collections.Generic;
using System.Text;

namespace SmartaHemmet
{
    public class Oven
    {
        public string Brand { get; set; }
        public float MaxTemperature { get; set; }

        public Oven(string Brand, float MaxTemperature)
        {
            this.Brand = Brand;
            this.MaxTemperature = MaxTemperature;
        }

        public void TurnOn() {
            Console.WriteLine($"{Brand} oven starts heating.");
        }
        public void TurnOff() {
            Console.WriteLine($"{Brand} oven stops heating.");
        }
        public void PrintEnergy() {
            Console.WriteLine($"{Brand} oven uses 2.5 kWh per day.");
        }
    }
}
