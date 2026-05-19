using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab10
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();

        int buttonCount = 0;
        int textBoxCount = 0;
        int labelCount = 0;

        List<string> positions = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int type = rnd.Next(3);

            Control obj;

            if (type == 0)
            {
                Button b = new Button();
                buttonCount++;
                b.Text = "Btn " + buttonCount;
                obj = b;
            }
            else if (type == 1)
            {
                TextBox t = new TextBox();
                textBoxCount++;
                t.Text = "TB " + textBoxCount;
                obj = t;
            }
            else
            {
                Label l = new Label();
                labelCount++;
                l.Text = "Label " + labelCount;
                l.AutoSize = true;
                obj = l;
            }

            bool addToPanel = rnd.Next(2) == 0;

            int x;
            int y;

            if (addToPanel)
            {
                obj.Parent = panel1;
                x = rnd.Next(
                    Math.Max(1, panel1.Width - 100));

                y = rnd.Next(
                    Math.Max(1, panel1.Height - 40));

                obj.Location = new Point(x, y);

                positions.Add(
                    obj.GetType().Name +
                    " -> Panel (" +
                    x + "," + y + ")");
            }
            else
            {
                obj.Parent = this;
                
                x = rnd.Next(
                    Math.Max(1, Width - 120));

                y = rnd.Next(
                    Math.Max(1, Height - 120));

                obj.Location = new Point(x, y);

                positions.Add(
                    obj.GetType().Name +
                    " -> Form (" +
                    x + "," + y + ")");
            }
        }

        private void btnInfo_Click(object sender, EventArgs e)
        {
            string info =
                "Кнопок: " + buttonCount +
                "\nПолів введення: " + textBoxCount +
                "\nМіток: " + labelCount +
                "\n\nРозташування:\n";

            foreach (string s in positions)
            {
                info += s + "\n";
            }

            MessageBox.Show(info);
        }
    }
}
