using System;
using System.Windows.Forms;

namespace Calculator_1
{
    public partial class Form1 : Form
    {
        public string D;
        public string N1;
        public bool N2;
        public string operation;
        public Form1()
        {
            N2 = false;
            InitializeComponent();
        }

        private void Zero_Click(object sender, EventArgs e)
        {
            if (N2)
            {
                N2 = false;
                Input.Text = "0";
            }
            Button B = (Button)sender;
            if (Input.Text == "0")
                Input.Text = B.Text;
            else
                Input.Text = Input.Text + B.Text;
        }

        private void Plus_Click(object sender, EventArgs e)
        {
            Button B = (Button)sender;
            D = B.Text;
            N1 = Input.Text;
            N2 = true;
        }

        private void Equally_Click(object sender, EventArgs e)
        {
            try
            {
                double a, b, result = 0;
                Double.TryParse(N1, out a);
                Double.TryParse(Input.Text, out b);
                switch (D)
                {
                    case "%":
                        result = a * b / 100;
                        break;
                    case "+":
                        result = a + b;
                        break;
                    case "-":
                        result = a - b;
                        break;
                    case "×":
                        result = a * b;
                        break;
                    case "÷":
                        if (b == 0)
                        {
                            Input.Text = "Ошибка";
                            return;
                        }
                        result = a / b;
                        break;
                    case " ⁿ√x":
                        result = Math.Pow(a, 1 / b);
                        break;
                    case "xⁿ":
                        result = Math.Pow(a, b);
                        break;

                    default:
                        Input.Text = "Ошибка";
                        return;

                }
                Input.Text = result.ToString("G15");
                D = "=";
                N2 = true;
            }
            catch (Exception ex)
            {
                Input.Text = $"Ошибка:{ex.Message}";
            }

        }

        private void Clean_Click(object sender, EventArgs e)
        {
            Input.Text = "";
        }

        private void Root_Click(object sender, EventArgs e)
        {
            double c, result = 0;
            try
            {
                if (string.IsNullOrWhiteSpace(Input.Text))
                {
                    Input.Text = "Введите число";
                    return;
                }
                c = double.Parse(Input.Text);
                if (c < 0)
                {
                    Input.Text = "Не действительное число";
                    return;
                }
                if (double.IsInfinity(c))
                {
                    Input.Text = "Бесконечность";
                    return;
                }
                if (double.IsNaN(result))
                {
                    Input.Text = "Ошибка";
                    return;
                }
                result = Math.Sqrt(c);
                Input.Text = result.ToString();
            }
            catch (FormatException)
            {
                Input.Text = "Ошибка";
            }
        }

        private void Square_Click(object sender, EventArgs e)
        {
            double c, result = 0;
            c = double.Parse(Input.Text);
            result = Math.Pow(c, 2);
            Input.Text = result.ToString();
        }

        private void Plusmin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Input.Text))
            {
                Input.Text = "0";
                return;
            }
            if (double.TryParse(Input.Text, out double c))
            {
                double result = -c;
                Input.Text = result.ToString();
            }
            else
            {
                Input.Text = "Ошибка";
            }
        }

        private void Comma_Click(object sender, EventArgs e)
        {
            if (!Input.Text.Contains(","))
                Input.Text = Input.Text + ",";
        }

        private void Remove_Click(object sender, EventArgs e)
        {
            Input.Text = Input.Text.Substring(0, Input.Text.Length - 1);
            if (Input.Text == "")
                Input.Text = "0";
        }

        private void Tg_Click(object sender, EventArgs e)
        {
            double c, result = 0;
            c = double.Parse(Input.Text);
            if (c < 0)
            {
                Input.Text = "Ошибка";
                return;
            }
            result = Math.Tan(c);
            Input.Text = result.ToString();
        }

        private void Cos_Click(object sender, EventArgs e)
        {
            double c, result = 0;
            c = double.Parse(Input.Text);
            if (c < 0)
            {
                Input.Text = "Ошибка";
                return;
            }
            result = Math.Cos(c);
            Input.Text = result.ToString();
        }

        private void Sin_Click(object sender, EventArgs e)
        {
            double c, result = 0;
            c = double.Parse(Input.Text);
            if (c < 0)
            {
                Input.Text = "Ошибка";
                return;
            }
            result = Math.Sin(c);
            Input.Text = result.ToString();
        }

        private void Ctg_Click(object sender, EventArgs e)
        {
            double c, result = 0;
            c = double.Parse(Input.Text);
            if (c < 0)
            {
                Input.Text = "Ошибка";
                return;
            }
            result = 1 / Math.Tan(c);
            Input.Text = result.ToString();
        }

        private void Xn_Click(object sender, EventArgs e)
        {
            N1 = Input.Text;
            D = " ⁿ√x";
            Input.Clear();
        }

        private void Xinn_Click(object sender, EventArgs e)
        {
            N1 = Input.Text;
            D = "xⁿ";
            Input.Clear();
        }

        private void Input_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
