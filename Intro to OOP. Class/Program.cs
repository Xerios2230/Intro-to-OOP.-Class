namespace Intro_to_OOP._Class
{
    // Завдання 1
    internal class Freezer
    {
        private string brand;
        private int capacityLiters;
        private double temperatureCelsius;
        private bool hasNoFrost;
        private char energyClass;

        // Завдання 4
        public Freezer()
            : this("Indesit", 180, -18.0, true, 'A')
        {
        }

        public Freezer(string brand, int capacityLiters)
            : this(brand, capacityLiters, -18.0, false, 'B')
        {
        }

        public Freezer(string brand, int capacityLiters, double temperatureCelsius, bool hasNoFrost, char energyClass)
        {
            this.brand = brand;
            this.capacityLiters = capacityLiters;
            this.temperatureCelsius = temperatureCelsius;
            this.hasNoFrost = hasNoFrost;
            this.energyClass = energyClass;
        }

        // Завдання 5
        public override string ToString()
        {
            return $"Brand: {brand}, Capacity: {capacityLiters} l, Temperature: {temperatureCelsius} C, No Frost: {hasNoFrost}, Energy class: {energyClass}";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Завдання 7
            Freezer[] freezers =
            {
                new Freezer(),
                new Freezer("Samsung", 220),
                new Freezer("Bosch", 260, -20.0, true, 'A'),
                new Freezer("LG", 200, -18.5, true, 'B'),
                new Freezer("Whirlpool", 240, -19.0, false, 'C')
            };

            foreach (Freezer freezer in freezers)
            {
                Console.WriteLine(freezer);
            }
        }
    }
}
