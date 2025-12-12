using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp3_lec_14_part_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double totalprice = 0, tea = 0, juice = 0, icecream = 0, rice = 0;
            if (checkBox1.Checked)
                tea = 20;
            if (checkBox2.Checked)
                juice = 50;
            if (checkBox3.Checked)
                icecream = 30;
            if (checkBox4.Checked)
                rice = 100;
            totalprice = tea + juice + icecream + rice;
            double discount = 20.0, rate = 0;

            if (totalprice == 100)
                rate = totalprice * (discount / 100);

            totalprice = totalprice - rate;
            label2.Text = "Total Price = Rs " + totalprice;

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 200;
            progressBar1.Value = Convert.ToInt16(totalprice);


            //if u want the checkbox to become unchecked automatically after clicking on buy.
            checkBox1.Checked = false;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        int k = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            k++;
            if (k == 8)
            {
                button2.Enabled = false;
                timer1.Enabled = false;
            }
            progressBar2.Value = k;
            label3.Text = "Time Elapsed 8 \' (" + k + ")";
            progressBar2.Maximum = 8;
            progressBar2.Minimum = 0;
            //progressBar2 ka maximum and minimum hum alag se form ka method bana k 
            //osme dalengy otherwise har tick k sth
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
       

        }

        private void button3_Click(object sender, EventArgs e)
        {
            DateTime iDate;
            iDate = dateTimePicker1.Value;
            MessageBox.Show("Selected date is " + iDate);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            System.DateTime firstDate = new System.DateTime(2000, 01, 01);
            System.DateTime secondDate = new System.DateTime(2000, 05, 31);

            System.TimeSpan diff1 = secondDate - firstDate;

            MessageBox.Show(diff1.ToString());

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            DateTime firstDate = dateTimePicker2.Value;
            DateTime secondDate = dateTimePicker3.Value;
            TimeSpan diff1 = secondDate - firstDate;

            MessageBox.Show(diff1.ToString());


        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
