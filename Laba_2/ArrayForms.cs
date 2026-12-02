using System;
using System.Drawing;
using System.Windows.Forms;
namespace LR2_4
{
    public class Form2 : Form
    {
        Array1D arr;
        TextBox n, idx, output;
        public Form2()
        {
            Text = "Одновимірний масив";
            ClientSize = new Size(520, 280);
            n = UI.Field(this, "N =", "9", 10, 12);
            UI.Btn(this, "Створити", 130, 10, (s, e) =>
                { arr = new Array1D(UI.Int(n)); Print("Масив:"); });
            UI.Btn(this, "Збільшити на 2", 290, 10, (s, e) =>
                { Get().Add(2); Print("Після збільшення на 2:"); });
            idx = UI.Field(this, "i =", "0", 10, 47);
            UI.Btn(this, "Показати A[i]", 130, 45, (s, e) =>
                output.AppendText($"A[{idx.Text}] = {Get()[UI.Int(idx)]}\r\n"));
            output = UI.Output(this, 10, 85, 500, 185);
        }
        Array1D Get() => arr ?? throw new InvalidOperationException("Спочатку створіть масив");
        void Print(string title) => output.AppendText(title + "\r\n" + arr + "\r\n");
    }
    public class Form3 : Form
    {
        Array2D arr;
        TextBox n, m, i, j, output;
        DataGridView dg = new DataGridView
        {
            Left = 10, Top = 85, Width = 500, Height = 185,
            AllowUserToAddRows = false, ReadOnly = true, RowHeadersWidth = 50
        };
        public Form3()
        {
            Text = "Двовимірний масив";
            ClientSize = new Size(520, 350);
            n = UI.Field(this, "N =", "4", 10, 12);
            m = UI.Field(this, "M =", "5", 130, 12);
            UI.Btn(this, "Створити", 260, 10, Create);
            i = UI.Field(this, "i =", "0", 10, 47);
            j = UI.Field(this, "j =", "0", 130, 47);
            UI.Btn(this, "Показати A[i, j]", 260, 45, (s, e) =>
                output.AppendText($"\r\nA[{i.Text}, {j.Text}] = {Get()[UI.Int(i), UI.Int(j)]}"));
            Controls.Add(dg);
            output = UI.Output(this, 10, 280, 500, 60);
        }
        Array2D Get() => arr ?? throw new InvalidOperationException("Спочатку створіть масив");
        void Create(object s, EventArgs e)
        {
            arr = new Array2D(UI.Int(n), UI.Int(m));
            dg.ColumnCount = arr.Cols;
            dg.RowCount = arr.Rows;
            for (int c = 0; c < arr.Cols; c++)
            {
                dg.Columns[c].HeaderText = c.ToString();
                dg.Columns[c].Width = 45;
            }
            for (int r = 0; r < arr.Rows; r++)
            {
                dg.Rows[r].HeaderCell.Value = r.ToString();
                for (int c = 0; c < arr.Cols; c++)
                {
                    dg[c, r].Value = arr[r, c];
                    dg[c, r].Style.BackColor = arr[r, c] > 0 ? Color.LightGreen : Color.White;
                }
            }
            output.Text = "Індекси додатних елементів: " + arr.Positives();
        }
    }
}
