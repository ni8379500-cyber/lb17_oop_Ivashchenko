using System;
using System.Windows.Forms;

namespace lb17_oop_Ivashchenko
{
    public partial class Form1 : Form
    {
        public Form1 ()
        {
            InitializeComponent();

            radioLinear.Checked = true;
            textBoxC.Enabled = false;
        }

        abstract class Root
        {
            public abstract string Solve();
        }

        class Linear : Root
        {
            double a, b;

            public Linear(double a, double b)
            {
                this.a = a;
                this.b = b;
            }

            public override string Solve()
            {
                if (a == 0)
                {
                    if (b == 0)
                        return "Безліч розв’язків";
                    else
                        return "Немає розв’язків";
                }

                return $"x = {-b / a}";
            }
        }

        class Square : Root
        {
            double a, b, c;

            public Square(double a, double b, double c)
            {
                this.a = a;
                this.b = b;
                this.c = c;
            }

            public override string Solve()
            {
                double D = b * b - 4 * a * c;

                if (D > 0)
                {
                    double x1 = (-b + Math.Sqrt(D)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(D)) / (2 * a);
                    return $"x1 = {x1}, x2 = {x2}";
                }
                else if (D == 0)
                {
                    return $"x = {-b / (2 * a)}";
                }
                else
                {
                    return "Дійсних коренів немає";
                }
            }
        }

        private void radioLinear_CheckedChanged(object sender, EventArgs e)
        {
            textBoxC.Enabled = false;
        }

        private void radioSquare_CheckedChanged(object sender, EventArgs e)
        {
            textBoxC.Enabled = true;
        }

        private void buttonSolve_Click(object sender, EventArgs e)
        {
            try
            {
                double a = double.Parse(textBoxA.Text);
                double b = double.Parse(textBoxB.Text);

                Root eq;

                if (radioLinear.Checked)
                {
                    eq = new Linear(a, b);
                }
                else
                {
                    double c = double.Parse(textBoxC.Text);
                    eq = new Square(a, b, c);
                }

                textBoxResult.Text = eq.Solve();
            }
            catch
            {
                MessageBox.Show("Введіть числа!");
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxA.Clear();
            textBoxB.Clear();
            textBoxC.Clear();
            textBoxResult.Clear();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBoxA_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBoxB_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBoxC_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelResult_Click(object sender, EventArgs e)
        {

        }

        private void textBoxResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}