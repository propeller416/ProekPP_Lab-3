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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            this.btnCheck.Click += btnCheck_Click;
            this.btnBack.Click += btnBack_Click;
            this.chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            ResetCheckResults();
        }
        private bool CheckPasswordLength(string password)
        {
            return password.Length >= 8;
        }
        private bool CheckPasswordDigits(string password)
        {
            foreach (char c in password)
            {
                if (char.IsDigit(c))
                    return true;
            }
            return false;
        }
        private string ShowPasswordStrength(bool lengthOk, bool digitsOk)
        {
            if (lengthOk && digitsOk)
                return "НАДЁЖНЫЙ";
            else if (lengthOk || digitsOk)
                return "СРЕДНИЙ";
            else
                return "СЛАБЫЙ";
        }
        private void UpdateCheckResults(string password)
        {
            bool lengthOk = CheckPasswordLength(password);
            bool digitsOk = CheckPasswordDigits(password);
            string strength = ShowPasswordStrength(lengthOk, digitsOk);
            if (lengthOk)
            {
                lblLengthStatus.Text = "✓";
                lblLengthStatus.ForeColor = System.Drawing.Color.Green;
                panelLength.BackColor = System.Drawing.Color.LightGreen;
            }
            else
            {
                lblLengthStatus.Text = "❌";
                lblLengthStatus.ForeColor = System.Drawing.Color.Red;
                panelLength.BackColor = System.Drawing.Color.LightGray;
            }
            if (digitsOk)
            {
                lblDigitsStatus.Text = "✓";
                lblDigitsStatus.ForeColor = System.Drawing.Color.Green;
                panelDigits.BackColor = System.Drawing.Color.LightGreen;
            }
            else
            {
                lblDigitsStatus.Text = "❌";
                lblDigitsStatus.ForeColor = System.Drawing.Color.Red;
                panelDigits.BackColor = System.Drawing.Color.LightGray;
            }
            lblStrength.Text = strength;
            if (strength == "НАДЁЖНЫЙ")
            {
                progressStrength.Value = 2;
                panelStrength.BackColor = System.Drawing.Color.LightGreen;
                lblStrength.ForeColor = System.Drawing.Color.Green;
            }
            else if (strength == "СРЕДНИЙ")
            {
                progressStrength.Value = 1;
                panelStrength.BackColor = System.Drawing.Color.LightYellow;
                lblStrength.ForeColor = System.Drawing.Color.Orange;
            }
            else
            {
                progressStrength.Value = 0;
                panelStrength.BackColor = System.Drawing.Color.LightPink;
                lblStrength.ForeColor = System.Drawing.Color.Red;
            }
        }
        private void ResetCheckResults()
        {
            lblLengthStatus.Text = "❌";
            lblLengthStatus.ForeColor = System.Drawing.Color.Red;
            panelLength.BackColor = System.Drawing.Color.LightGray;
            lblDigitsStatus.Text = "❌";
            lblDigitsStatus.ForeColor = System.Drawing.Color.Red;
            panelDigits.BackColor = System.Drawing.Color.LightGray;
            lblStrength.Text = "——";
            progressStrength.Value = 0;
            panelStrength.BackColor = System.Drawing.Color.LightGray;
        }
        private void btnCheck_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text;
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль для проверки!",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            bool lengthOk = CheckPasswordLength(password);
            bool digitsOk = CheckPasswordDigits(password);
            string strength = ShowPasswordStrength(lengthOk, digitsOk);
            UpdateCheckResults(password);
            string message = $"Пароль: {password}\n\n" +
                           $"Длина (мин. 8 символов): {(lengthOk ? "✓ Да" : "❌ Нет")}\n" +
                           $"Наличие цифры: {(digitsOk ? "✓ Да" : "❌ Нет")}\n\n" +
                           $"Оценка: {strength}";
            MessageBox.Show(message, "Результат проверки",
                MessageBoxButtons.OK, GetMessageIcon(strength));
        }
        private MessageBoxIcon GetMessageIcon(string strength)
        {
            switch (strength)
            {
                case "НАДЁЖНЫЙ":
                    return MessageBoxIcon.Information;
                case "СРЕДНИЙ":
                    return MessageBoxIcon.Warning;
                default:
                    return MessageBoxIcon.Error;
            }
        }
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
                txtPassword.PasswordChar = '\0';
            else
                txtPassword.PasswordChar = '*';
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
        }
        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}