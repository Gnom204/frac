using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frac
{
    public partial class Form1 : Form
    {
        MyFloat float1, float2,res;
        int num1, dnum1;
        int num2, dnum2;
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {


                num1 = int.Parse(textBox1.Text);

                if (textBox1.Text.Length > 0 && textBox2.Text.Length > 0)
                {
                    if (float1 != null)
                    {
                        float1.setNumerator(num1);
                    }
                    else
                    {
                        float1 = new MyFloat(num1, dnum1);
                    }
                    label3.Text = float1.toTen();
                }
            } catch { }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (float1 != null && float2 != null)
            {
                res = float1 - float2;
                textBox5.Text = res.getNumerator() + "";
                textBox6.Text = res.getDenumerator() + "";
                label6.Text = res.toTen();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (float1 != null && float2 != null)
            {
                res = float1 / float2;
                textBox5.Text = res.getNumerator() + "";
                textBox6.Text = res.getDenumerator() + "";
                label6.Text = res.toTen();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (float1 != null && float2 != null)
            {
                res = float1 * float2;
                textBox5.Text = res.getNumerator() + "";
                textBox6.Text = res.getDenumerator() + "";
                label6.Text = res.toTen();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
    
            float1 = null;

            label3.Text = "";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox3.Clear();
            textBox4.Clear();
            
            float2 = null;

            label4.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (float1 != null && float2 != null)
            {
                res = float1 + float2;
                textBox5.Text = res.getNumerator() + "";
                textBox6.Text = res.getDenumerator() + "";
                label6.Text = res.toTen();
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dnum1 = int.Parse(textBox2.Text);

                if (textBox1.Text.Length > 0 && textBox2.Text.Length > 0)
                {
                    if (float1 != null)
                    {
                        float1.setDenumerator(dnum1);
                    }
                    else
                    {
                        float1 = new MyFloat(num1, dnum1);
                    }
                    label3.Text = float1.toTen();
                }
            } catch { }
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            try
            {
                num2 = int.Parse(textBox3.Text);

                if (textBox3.Text.Length > 0 && textBox4.Text.Length > 0)
                {
                    if (float2 != null)
                    {
                        float2.setNumerator(num2);
                    }
                    else
                    {
                        float2 = new MyFloat(num2, dnum2);
                    }
                    label4.Text = float2.toTen();
                }
            }
            catch { }
        }
        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dnum2 = int.Parse(textBox4.Text);

                if (textBox3.Text.Length > 0 && textBox4.Text.Length > 0)
                {
                    if (float2 != null)
                    {
                        float2.setDenumerator(dnum2);
                    }
                    else
                    {
                        float2 = new MyFloat(num2, dnum2);
                    }
                    label4.Text = float2.toTen();
                }
            }
            catch { }
        }


    }
}
