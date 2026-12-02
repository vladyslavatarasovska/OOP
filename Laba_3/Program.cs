using System;
namespace LR3
{
    class House
    {
        protected string address;
        protected double area, price;   // площа, м²; вартість 1 м², грн
        public House(string address, double area, double price)
        {
            Address = address; Area = area; Price = price;
        }
        public House(double area, double price) : this("не вказано", area, price) { }
        public string Address { get => address; set => address = value; }
        public double Area { get => area; set => area = Positive(value); }
        public double Price { get => price; set => price = Positive(value); }
        protected static double Positive(double v) =>
            v > 0 ? v : throw new ArgumentException("значення має бути > 0");

        public double Cost() => area * price;   // початкова вартість будинку

        public void Show() =>
            Console.WriteLine($"Адреса: {address}\nПлоща: {area} м², ціна 1 м²: {price} грн\n" +
                              $"Початкова вартість: {Cost()} грн");
    }
    class EliteHouse : House
    {
        double yard;      // площа прибудинкової території, м²
        double service;   // вартість обслуговування 1 м² ділянки, грн
        public EliteHouse(string address, double area, double price, double yard, double service)
            : base(address, area, price) { Yard = yard; Service = service; }
        public double Yard { get => yard; set => yard = Positive(value); }
        public double Service { get => service; set => service = Positive(value); }
        public new double Cost() => base.Cost() + yard * service;
        public new void Show()
        {
            base.Show();
            Console.WriteLine($"Прибудинкова територія: {yard} м², обслуговування 1 м²: {service} грн\n" +
                              $"Загальна вартість: {Cost()} грн");
        }
    }
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var h1 = new House("вул. Садова, 5", 120, 25000);
            var h2 = new House(80, 20000);
            var e = new EliteHouse("вул. Паркова, 12", 250, 40000, 600, 150);
            Console.WriteLine("--- Будинок 1 ---"); h1.Show();
            Console.WriteLine("\n--- Будинок 2 (адресу задано властивістю) ---");
            h2.Address = "вул. Лісова, 3"; h2.Show();
            Console.WriteLine("\n--- Елітний будинок ---"); e.Show();
            Console.WriteLine($"\nМетод предка для елітного будинку: {((House)e).Cost()} грн");
            e.Service = 200;
            Console.WriteLine($"Обслуговування 1 м² = {e.Service} грн -> " +
                              $"загальна вартість {e.Cost()} грн");
            try { h1.Area = -5; }
            catch (ArgumentException ex) { Console.WriteLine($"\nh1.Area = -5: помилка, {ex.Message}"); }
        }
    }
}
