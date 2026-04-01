using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LR_3_PR
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            this.btnToFahrenheit.Click += btnToFahrenheit_Click;
            this.btnToCelsius.Click += btnToCelsius_Click;
            this.btnClear.Click += btnClear_Click;
            this.btnBack.Click += btnBack_Click;
        }
        private void Form4_Load(object sender, EventArgs e)
        {

        }
        private double CelsiusToFahrenheit(double celsius)
        {
            return celsius * 9 / 5 + 32;
        }
        private double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }
        private void btnToFahrenheit_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtCelsius.Text, out double celsius))
            {
                double fahrenheit = CelsiusToFahrenheit(celsius);
                lblFahrenheitResult.Text = fahrenheit.ToString("F2") + " °F";
            }
            else
            {
                MessageBox.Show("Пожалуйста, введите корректное число!",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCelsius.Clear();
                txtCelsius.Focus();
            }
        }
        private void btnToCelsius_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtFahrenheit.Text, out double fahrenheit))
            {
                double celsius = FahrenheitToCelsius(fahrenheit);
                lblCelsiusResult.Text = celsius.ToString("F2") + " °C";
            }
            else
            {
                MessageBox.Show("Пожалуйста, введите корректное число!",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFahrenheit.Clear();
                txtFahrenheit.Focus();
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCelsius.Clear();
            txtFahrenheit.Clear();
            lblFahrenheitResult.Text = "0.00 °F";
            lblCelsiusResult.Text = "0.00 °C";
            txtCelsius.Focus();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}