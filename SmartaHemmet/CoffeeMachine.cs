using System;
using System.Collections.Generic;
using System.Text;

namespace SmartaHemmet
{
    public class CoffeeMachine
    {
        public string Brand { get; set; }
        public float CupsPerBrew { get; set; }
        public CoffeeMachine(string Brand, float MaxTemperature)
        {
            this.Brand = Brand;
            this.CupsPerBrew = MaxTemperature;
        }
        public void TurnOn()
        {
            Console.WriteLine($"{Brand} coffeemachine started.");
        }
        public void TurnOff()
        {
            Console.WriteLine($"{Brand} coffeemachine stopped.");
        }
        public void PrintEnergy()
        {
            Console.WriteLine($"{Brand} coffeemachine uses 0.3 kWh per day.");
        }
    }
}
