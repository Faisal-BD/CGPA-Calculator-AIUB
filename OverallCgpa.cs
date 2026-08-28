using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CGPA_Calculator
{

    public partial class OverallCgpa : Form
    {   
        public float tg1=0, tg2=0, tg3=0, tg4=0, tg5=0, tg6=0, tg7=0, tg8=0, tg9=0, tg10=0, tg11=0, tg12=0;
        public float totalcredit = 0;

        public OverallCgpa()
        {
            InitializeComponent();
        }

        private void SmstrBox_TextChanged(object sender, EventArgs e)
        {
            givetext.Visible = true;

            if (SmstrBox.Text == "1")
            {
                s1.Visible = true;
                smbox1.Visible = true;
            }
            else if(SmstrBox.Text == "2")
            {
                s1.Visible = true;
                smbox1.Visible = true;
                s2.Visible = true;
                smbox2.Visible = true;
            }
            else if(SmstrBox.Text == "3")
            {
                s1.Visible = true;
                smbox1.Visible = true;
                s2.Visible = true;
                smbox2.Visible = true;
                s3.Visible = true;
                smbox3.Visible = true;
            }
            else if(SmstrBox.Text == "4")
            {
                s1.Visible = true;
                smbox1.Visible = true;
                s2.Visible = true;
                smbox2.Visible = true;
                s3.Visible = true;
                smbox3.Visible = true;
                s4.Visible = true;
                smbox4.Visible = true;
            }
            else if(SmstrBox.Text == "5")
            {
                s1.Visible = true;
                smbox1.Visible = true;
                s2.Visible = true;
                smbox2.Visible = true;
                s3.Visible = true;
                smbox3.Visible = true;
                s4.Visible = true;
                smbox4.Visible = true;
                s5.Visible = true;
                smbox5.Visible = true;
            }
            else if(SmstrBox.Text == "6")
            {
                s1.Visible = true;
                smbox1.Visible = true;
                s2.Visible = true;
                smbox2.Visible = true;
                s3.Visible = true;
                smbox3.Visible = true;
                s4.Visible = true;
                smbox4.Visible = true;
                s5.Visible = true;
                smbox5.Visible = true;
                s6.Visible = true;
                smbox6.Visible = true;
            }
            else if(SmstrBox.Text == "7")
            {
                s1.Visible = true;
                smbox1.Visible = true;
                s2.Visible = true;
                smbox2.Visible = true;
                s3.Visible = true;
                smbox3.Visible = true;
                s4.Visible = true;
                smbox4.Visible = true;
                s5.Visible = true;
                smbox5.Visible = true;
                s6.Visible = true;
                smbox6.Visible = true;
                s7.Visible = true;
                smbox7.Visible = true;
            }
            else if(SmstrBox.Text == "8")
            {
                s1.Visible = true;
                smbox1.Visible = true;
                s2.Visible = true;
                smbox2.Visible = true;
                s3.Visible = true;
                smbox3.Visible = true;
                s4.Visible = true;
                smbox4.Visible = true;
                s5.Visible = true;
                smbox5.Visible = true;
                s6.Visible = true;
                smbox6.Visible = true;
                s7.Visible = true;
                smbox7.Visible = true;
                s8.Visible = true;
                smbox8.Visible = true;
            }
            else if(SmstrBox.Text == "9")
            {
                s1.Visible = true;
                smbox1.Visible = true;
                s2.Visible = true;
                smbox2.Visible = true;
                s3.Visible = true;
                smbox3.Visible = true;
                s4.Visible = true;
                smbox4.Visible = true;
                s5.Visible = true;
                smbox5.Visible = true;
                s6.Visible = true;
                smbox6.Visible = true;
                s7.Visible = true;
                smbox7.Visible = true;
                s8.Visible = true;
                smbox8.Visible = true;
                s9.Visible = true;
                smbox9.Visible = true;
            }
            else if(SmstrBox.Text == "10")
            {
                s1.Visible = true;
                smbox1.Visible = true;
                s2.Visible = true;
                smbox2.Visible = true;
                s3.Visible = true;
                smbox3.Visible = true;
                s4.Visible = true;
                smbox4.Visible = true;
                s5.Visible = true;
                smbox5.Visible = true;
                s6.Visible = true;
                smbox6.Visible = true;
                s7.Visible = true;
                smbox7.Visible = true;
                s8.Visible = true;
                smbox8.Visible = true;
                s9.Visible = true;
                smbox9.Visible = true;
                s10.Visible = true;
                smbox10.Visible = true;
            }
            else if(SmstrBox.Text == "11")
            {
                s1.Visible = true;
                smbox1.Visible = true;
                s2.Visible = true;
                smbox2.Visible = true;
                s3.Visible = true;
                smbox3.Visible = true;
                s4.Visible = true;
                smbox4.Visible = true;
                s5.Visible = true;
                smbox5.Visible = true;
                s6.Visible = true;
                smbox6.Visible = true;
                s7.Visible = true;
                smbox7.Visible = true;
                s8.Visible = true;
                smbox8.Visible = true;
                s9.Visible = true;
                smbox9.Visible = true;
                s10.Visible = true;
                smbox10.Visible = true;
                s11.Visible = true;
                smbox11.Visible = true;
            }
            else if(SmstrBox.Text == "12")
            {
                s1.Visible = true;
                smbox1.Visible = true;
                s2.Visible = true;
                smbox2.Visible = true;
                s3.Visible = true;
                smbox3.Visible = true;
                s4.Visible = true;
                smbox4.Visible = true;
                s5.Visible = true;
                smbox5.Visible = true;
                s6.Visible = true;
                smbox6.Visible = true;
                s7.Visible = true;
                smbox7.Visible = true;
                s8.Visible = true;
                smbox8.Visible = true;
                s9.Visible = true;
                smbox9.Visible = true;
                s10.Visible = true;
                smbox10.Visible = true;
                s11.Visible = true;
                smbox11.Visible = true;
                s12.Visible = true;
                smbox12.Visible = true;
            }

            else if(SmstrBox.Text == "")
            {
                s1.Visible = false;
                smbox1.Visible = false;
                s2.Visible = false;
                smbox2.Visible = false;
                s3.Visible = false;
                smbox3.Visible = false;
                s4.Visible = false;
                smbox4.Visible = false;
                s5.Visible = false;
                smbox5.Visible = false;
                s6.Visible = false;
                smbox6.Visible = false;
                s7.Visible = false;
                smbox7.Visible = false;
                s8.Visible = false;
                smbox8.Visible = false;
                s9.Visible = false;
                smbox9.Visible = false;
                s10.Visible = false;
                smbox10.Visible = false;
                s11.Visible = false;
                smbox11.Visible = false;
                s12.Visible = false;
                smbox12.Visible = false;
            }
            else
            {
                MessageBox.Show("Minimum Number of Semester : 1 \nMaximum Number of Semesters : 12", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SmstrBox.Clear();
                givetext.Visible = false;
            }

        }
        private void smbox1_TextChanged(object sender, EventArgs e)
        {
            tg1 = float.Parse(smbox1.Text);
        }
        private void smbox2_TextChanged(object sender, EventArgs e)
        {
            tg2 = float.Parse(smbox2.Text);
        }
        private void smbox3_TextChanged(object sender, EventArgs e)
        {
            tg3 = float.Parse(smbox3.Text);
        }

        private void CreditBox_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void smbox4_TextChanged(object sender, EventArgs e)
        {
            tg4 = float.Parse(smbox4.Text);
        }
        private void smbox5_TextChanged(object sender, EventArgs e)
        {
            tg5 = float.Parse(smbox5.Text);
        }
        private void smbox6_TextChanged(object sender, EventArgs e)
        {
            tg6 = float.Parse(smbox6.Text);
        }
        private void smbox7_TextChanged(object sender, EventArgs e)
        {
            tg7 = float.Parse(smbox7.Text);
        }

        private void smbox8_TextChanged(object sender, EventArgs e)
        {
            tg8 = float.Parse(smbox8.Text);
        }

        private void smbox9_TextChanged(object sender, EventArgs e)
        {
            tg9 = float.Parse(smbox9.Text);
        }

        private void smbox10_TextChanged(object sender, EventArgs e)
        {
            tg10 = float.Parse(smbox10.Text);
        }
        private void smbox11_TextChanged(object sender, EventArgs e)
        {
            tg11 = float.Parse(smbox11.Text);
        }

        private void smbox12_TextChanged(object sender, EventArgs e)
        {
            tg12 = float.Parse(smbox12.Text);
        }

        private void Calculate_Click(object sender, EventArgs e)
        {
            totalcredit = float.Parse(CreditBox.Text);
          
            float result = (tg1 + tg2 + tg3 + tg4 + tg5 + tg6 + tg7 + tg8 + tg9 + tg10 + tg11 + tg12) / totalcredit;

            MessageBox.Show("Your CGPA: " + result.ToString("0.00"), "Overall CGPA", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Hide();
            new OverallCgpa().Show();
        }
        private void Back_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Home().Show();
        }
    }
}
