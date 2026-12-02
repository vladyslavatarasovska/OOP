using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
namespace LR2_4
{
    static class UI
    {
        public static TextBox Field(Control p, string label, string text, int x, int y)
        {
            p.Controls.Add(new Label { Text = label, Left = x, Top = y + 3, AutoSize = true });
            var t = new TextBox { Text = text, Left = x + 45, Top = y, Width = 60 };
            p.Controls.Add(t);
            return t;
        }
        public static void Btn(Control p, string text, int x, int y, EventHandler h)
        {
            var b = new Button { Text = text, Left = x, Top = y, Width = 150, Height = 27 };
            b.Click += (s, e) =>
            {
                try { h(s, e); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Помилка"); }
            };
            p.Controls.Add(b);
        }
        public static TextBox Output(Control p, int x, int y, int w, int h)
        {
            var t = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
                                  Left = x, Top = y, Width = w, Height = h };
            p.Controls.Add(t);
            return t;
        }
        public static double Num(TextBox t) =>
            double.Parse(t.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
        public static int Int(TextBox t) => int.Parse(t.Text);
    }
    public class Form1 : Form
    {
        TextBox a1, d, a, b, n, output;
        public Form1()
        {
            Text = "ЛР2, ЛР4. Варіант 4";
            ClientSize = new Size(560, 400);
            var menu = new MenuStrip();
            var arrays = new ToolStripMenuItem("Масиви");
            arrays.DropDownItems.Add("Одномірні масиви", null, (s, e) => new Form2().Show());
            arrays.DropDownItems.Add("Двовимірні масиви", null, (s, e) => new Form3().Show());
            menu.Items.Add(arrays);
            MainMenuStrip = menu;
            Controls.Add(menu);
            var g1 = Group("Об'єкт 1: клавіатура", 10);
            a1 = UI.Field(g1, "a1 =", "2", 10, 25);
            d = UI.Field(g1, "d =", "3", 10, 55);
            var g2 = Group("Об'єкт 2: інтервал [a, b]", 195);
            a = UI.Field(g2, "a =", "-10", 10, 25);
            b = UI.Field(g2, "b =", "10", 10, 55);
            var g3 = Group("Об'єкт 3: від 0 до 100", 380);
            g3.Controls.Add(new Label { Text = "Генерується\nавтоматично", Left = 10, Top = 28,
                                        AutoSize = true });
            n = UI.Field(this, "n =", "10", 10, 137);
            UI.Btn(this, "Розрахувати", 130, 134, Calc);
            output = UI.Output(this, 10, 172, 540, 218);
        }
        GroupBox Group(string text, int x)
        {
            var g = new GroupBox { Text = text, Left = x, Top = 30, Width = 170, Height = 95 };
            Controls.Add(g);
            return g;
        }
        void Calc(object s, EventArgs e)
        {
            int k = UI.Int(n);
            var objs = new[]
            {
                new Progression(UI.Num(a1), UI.Num(d)),   // конструктор 1
                new Progression(UI.Int(a), UI.Int(b)),    // конструктор 2
                new Progression()                         // конструктор 3
            };
            output.Clear();
            foreach (var p in objs)
                output.AppendText($"{p.Source}: a1 = {p.A1}, d = {p.D} ({p.Kind})\r\n" +
                                  $"    a{k} = {p.Term(k)},   S{k} = {p.Sum(k)}\r\n\r\n");
        }
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new Form1());
        }
    }
}
