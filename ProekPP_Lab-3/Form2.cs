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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.btnCalculate.Click += btnCalculate_Click;
            this.btnBack.Click += btnBack_Click;
        }
        private void Form2_Load(object sender, EventArgs e)
        {

        }
        private double CalculateDiscount(double amount)
        {
            if (amount < 1000)
                return 0;
            else if (amount >= 1000 && amount <= 5000)
                return 5;
            else
                return 10;
        }
        private double CalculateFinalAmount(double amount, double discountPercent)
        {
            double discountAmount = amount * discountPercent / 100;
            return amount - discountAmount;
        }
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtAmount.Text, out double amount))
            {
                MessageBox.Show("Пожалуйста, введите корректную сумму!",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Clear();
                txtAmount.Focus();
                return;
            }
            if (amount < 0)
            {
                MessageBox.Show("Сумма не может быть отрицательной!",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Clear();
                txtAmount.Focus();
                return;
            }
            double discountPercent = CalculateDiscount(amount);
            double finalAmount = CalculateFinalAmount(amount, discountPercent);
            double discountAmount = amount - finalAmount;
            lblOriginalAmount.Text = $"Сумма: {amount:F2} ₽";
            lblDiscount.Text = $"Скидка: {discountPercent}% ({discountAmount:F2} ₽)";
            lblFinalAmount.Text = $"ИТОГО: {finalAmount:F2} ₽";
            string message = $"Сумма покупки: {amount:F2} ₽\n" +
                           $"Скидка: {discountPercent}% ({discountAmount:F2} ₽)\n" +
                           $"Итоговая сумма: {finalAmount:F2} ₽";
            MessageBox.Show(message, "Результат расчета",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void lstRules_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}