using System;
namespace LR2_4
{
    public class Progression
    {
        static readonly Random rnd = new Random();
        double a1, d;
        public string Source;
        public Progression(double a1, double d)
        {
            this.a1 = a1; this.d = d; Source = "Клавіатура";
        }
        public Progression(int a, int b)
        {
            if (a > b) throw new ArgumentException("Має бути a <= b");
            a1 = rnd.Next(a, b + 1); d = rnd.Next(a, b + 1);
            Source = $"Інтервал [{a}; {b}]";
        }
        public Progression() : this(0, 100) { Source = "Від 0 до 100"; }
        public double A1 { get => a1; set => a1 = value; }
        public double D { get => d; set => d = value; }
        public string Kind => d > 0 ? "зростаюча" : d < 0 ? "спадна" : "стала";
        public double Term(int n) => a1 + (Check(n) - 1) * d;
        public double Sum(int n) => (2 * a1 + (Check(n) - 1) * d) * n / 2;
        static int Check(int n) =>
            n >= 1 ? n : throw new ArgumentException("n має бути >= 1");
    }
}
