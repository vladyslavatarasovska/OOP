using System;
namespace LR5_2
{
    abstract class Settlement
    {
        protected string name;
        protected Settlement(string name) { this.name = name; }
        public abstract double Density();
        public abstract void Print();
    }
    class Village : Settlement
    {
        int houses; double perHouse, area;
        public Village(string name, int houses, double perHouse, double area) : base(name)
        { this.houses = houses; this.perHouse = perHouse; this.area = area; }

        public override double Density() => houses * perHouse / area;
        public override void Print() =>
            Console.WriteLine($"Село «{name}»: домів = {houses}, жителів у домі = {perHouse}, " +
                              $"площа = {area} км², щільність = {Density():F2}");
    }
    class City : Settlement
    {
        int people; double area;
        public City(string name, int people, double area) : base(name)
        { this.people = people; this.area = area; }
        public override double Density() => people / area;
        public override void Print() =>
            Console.WriteLine($"Місто «{name}»: жителів = {people}, площа = {area} км², " +
                              $"щільність = {Density():F2}");
    }
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Кількість об'єктів: ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n < 1)
                Console.Write("Введіть ціле число > 0: ");
            var rnd = new Random();
            var list = new Settlement[n];
            for (int i = 0; i < n; i++)
                list[i] = i % 2 == 0
                    ? new Village($"Село-{i + 1}", rnd.Next(50, 500), rnd.Next(2, 6), rnd.Next(2, 20))
                    : (Settlement)new City($"Місто-{i + 1}", rnd.Next(10000, 1000000), rnd.Next(20, 500));
            Console.WriteLine("\nПротокол (щільність, осіб/км²):");
            Settlement min = list[0];
            foreach (var s in list)
            {
                s.Print();
                if (s.Density() < min.Density()) min = s;
            }
            Console.Write("\nНайменша щільність населення: ");
            min.Print();
        }
    }
}
