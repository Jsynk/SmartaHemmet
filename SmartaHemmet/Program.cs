namespace SmartaHemmet
{
    internal class Program
    {
        static void Main()
        {
            List<Appliance> devices = new List<Appliance>();
            devices.Add(new CoffeeMachine("Moccamaster", "kitchen",6));
            devices.Add(new Washer("LG", "laundry room", 8));
            devices.Add(new Refrigerator("Samsung", "kitchen", 4));
            devices.Add(new Oven("Electrolux", "hallway", 250));
            devices.Add(new RobotVacuum("Xiaomi", "living room", 80));

            RunMorningRoutine(devices);
            Console.WriteLine();
            ReportAllEnergy(devices);
        }
        static void RunMorningRoutine(List<Appliance> devices)
        {
            foreach (Appliance device in devices)
            {
                device.TurnOn();
                device.TurnOff();
            }
        }
        static void ReportAllEnergy(List<Appliance> devices)
        {
            foreach (Appliance device in devices)
            {
                Console.WriteLine(device.GetInfo());
                device.PrintEnergy();
            }
        }

    }
}
