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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.btnTask1.Click += btnTask1_Click;
            this.btnTask2.Click += btnTask2_Click;
            this.btnTask3.Click += btnTask3_Click;
        }
        private void btnTask1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }
        private void btnTask2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.ShowDialog();
        }
        private void btnTask3_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.ShowDialog();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}