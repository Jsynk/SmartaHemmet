using System;
using System.Collections.Generic;
using System.Text;

namespace SmartaHemmet
{
    public class Refrigerator
    {
        public string Brand { get; set; }
        public float Temperature { get; set; }

        public Refrigerator(string Brand, float Temperature)
        {
            this.Brand = Brand;
            this.Temperature = Temperature;
        }

        public void StartCooling() {
            Console.WriteLine($"{Brand} refrigerator starts cooling.");
        }
        public void StopCooling() {
            Console.WriteLine($"{Brand} refrigerator stops cooling.");
        }
        public void PrintCoolingEnergy() {
            Console.WriteLine($"{Brand} refrigerator uses 3.6 kWh per day.");
        }
    }
}
