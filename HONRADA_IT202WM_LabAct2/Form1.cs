using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HONRADA_IT202WM_LabAct2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Focus();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5;
            double.TryParse(textBox1.Text, out num1);
            double.TryParse(textBox2.Text, out num2);
            double.TryParse(textBox3.Text, out num3);
            double.TryParse(textBox4.Text, out num4);
            double.TryParse(textBox5.Text, out num5);
            double ab1 = Math.Abs(num1);
            double ab2 = Math.Abs(num2);
            double ab3 = Math.Abs(num3);
            double ab4 = Math.Abs(num4);
            double ab5 = Math.Abs(num5);
            double sq1 = Math.Sqrt(num1);
            double sq2 = Math.Sqrt(num2);
            double sq3 = Math.Sqrt(num3);
            double sq4 = Math.Sqrt(num4);
            double sq5 = Math.Sqrt(num5);
            double fv1 = Math.Floor(num1);
            double fv2 = Math.Floor(num2);
            double fv3 = Math.Floor(num3);
            double fv4 = Math.Floor(num4);
            double fv5 = Math.Floor(num5);
            double max =Math.Max(Math.Max(Math.Max(Math.Max(num1,num2), num3), num4), num5);
            double min = Math.Min(Math.Min(Math.Min(Math.Min(num1,num2), num3), num4), num5);


            MessageBox.Show($"Absolute Value: {ab1}, {ab2}, {ab3}, {ab4}, {ab5}" +
                $"\nSquare Roots: : {sq1:F2}, {sq2:F2}, {sq3:F2}, {sq4:F2}, {sq5:F2}" +
                $"\nFloor Values: : {fv1}, {fv2}, {fv3}, {fv4}, {fv5}" +
                $"\nMaximum Value: {max}" +
                $"\nMinimum Value: {min}").ToString();
        }
    }
}
