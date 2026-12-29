namespace SmartaHemmet
{
    internal class Program
    {
        static void Main()
        {
            List<Object> devices = new List<Object>();
            devices.Add(new CoffeeMachine("Moccamaster", 6));
            devices.Add(new Washer("LG", 8));
            devices.Add(new Refrigerator("Samsung", 4));
            devices.Add(new Oven("Electrolux", 250));
            devices.Add(new RobotVacuum("Xiaomi", 80));

            // TODO: Skapa en av varje apparat och lägg dem i devices.
            RunMorningRoutine(devices);
            Console.WriteLine();
            ReportAllEnergy(devices);
        }
        static void RunMorningRoutine(List<Object> devices)
        {
            foreach (CoffeeMachine device in devices)
            {
                device.TurnOn();
                device.TurnOff();
            }
        }
        static void ReportAllEnergy(List<Object> devices)
        {
            foreach (CoffeeMachine device in devices)
            {
                device.PrintEnergy();
            }
        }

    }
}
