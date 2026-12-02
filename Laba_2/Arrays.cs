using System;
using System.Text;
namespace LR2_4
{
    public class Array1D
    {
        static readonly Random rnd = new Random();
        int[] a;
        public string Name = "A";

        public Array1D() : this(9) { }
        public Array1D(int n, int min = -100, int max = 100)
        {
            if (n < 0) throw new ArgumentException("N має бути >= 0");
            a = new int[n + 1];
            for (int i = 0; i <= n; i++) a[i] = rnd.Next(min, max + 1);
        }
        public int N => a.Length - 1;
        public int this[int i]
        {
            get { Check(i); return a[i]; }
            set { Check(i); a[i] = value; }
        }
        void Check(int i)
        {
            if (i < 0 || i > N)
                throw new IndexOutOfRangeException($"Індекс {i} поза межами [0; {N}]");
        }
        public void Add(int k) { for (int i = 0; i <= N; i++) a[i] += k; }

        public override string ToString() => Name + " = [" + string.Join(", ", a) + "]";
    }
    public class Array2D
    {
        static readonly Random rnd = new Random();
        int[,] a;
        public string Name = "A";

        public Array2D() : this(4, 5) { }
        public Array2D(int n, int m, int min = -10, int max = 10)
        {
            if (n < 0 || m < 0) throw new ArgumentException("N і M мають бути >= 0");
            a = new int[n + 1, m + 1];
            for (int i = 0; i <= n; i++)
                for (int j = 0; j <= m; j++) a[i, j] = rnd.Next(min, max + 1);
        }
        public int Rows => a.GetLength(0);
        public int Cols => a.GetLength(1);

        public int this[int i, int j]
        {
            get { Check(i, j); return a[i, j]; }
            set { Check(i, j); a[i, j] = value; }
        }
        void Check(int i, int j)
        {
            if (i < 0 || i >= Rows || j < 0 || j >= Cols)
                throw new IndexOutOfRangeException($"Індекс [{i}, {j}] поза межами масиву");
        }
        public string Positives()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    if (a[i, j] > 0) sb.Append($"[{i},{j}] ");
            return sb.ToString();
        }
    }
}
