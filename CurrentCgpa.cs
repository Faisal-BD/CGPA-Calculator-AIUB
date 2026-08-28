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
    public partial class CurrentCgpa : Form
    {
        public float tl1 = 0, tl2 = 0, tl3 = 0, tl4 = 0, tl5 = 0, tl6 = 0, tl7 = 0, tl8 = 0, tl9 = 0, tl10 = 0, total = 0;
        public float totalCredit = 0;
        
        public CurrentCgpa()
        {
            InitializeComponent();
        }    
        private void CourseBox_TextChanged(object sender, EventArgs e)
        {
            givetext.Visible = true;

            if (CourseBox.Text == "1")
            {
                c1.Visible = true;
                Cbox1.Visible = true;
                t1.Visible = true;
                l1.Visible = true;
            }
            else if (CourseBox.Text == "2")
            {
                c1.Visible = true;
                Cbox1.Visible = true;
                c2.Visible = true;
                Cbox2.Visible = true;
                t1.Visible = true;
                l1.Visible = true;
                t2.Visible = true;
                l2.Visible = true;
            }
            else if (CourseBox.Text == "3")
            {
                c1.Visible = true;
                Cbox1.Visible = true;
                c2.Visible = true;
                Cbox2.Visible = true;
                c3.Visible = true;
                Cbox3.Visible = true;
                t1.Visible = true;
                t2.Visible = true;
                t3.Visible = true;
                l1.Visible = true;
                l2.Visible = true;
                l3.Visible = true;
            }
            else if (CourseBox.Text == "4")
            {
                c1.Visible = true;
                Cbox1.Visible = true;
                c2.Visible = true;
                Cbox2.Visible = true;
                c3.Visible = true;
                Cbox3.Visible = true;
                c4.Visible = true;
                Cbox4.Visible = true;
                t1.Visible = true;
                t2.Visible = true;
                t3.Visible = true;
                t4.Visible = true;
                l1.Visible = true;
                l2.Visible = true;
                l3.Visible = true;
                l4.Visible = true;
            }
            else if (CourseBox.Text == "5")
            {
                c1.Visible = true;
                Cbox1.Visible = true;
                c2.Visible = true;
                Cbox2.Visible = true;
                c3.Visible = true;
                Cbox3.Visible = true;
                c4.Visible = true;
                Cbox4.Visible = true;
                c5.Visible = true;
                Cbox5.Visible = true;
                t1.Visible = true;
                t2.Visible = true;
                t3.Visible = true;
                t4.Visible = true;
                tx5.Visible = true;
                l1.Visible = true;
                l2.Visible = true;
                l3.Visible = true;
                l4.Visible = true;
                l5.Visible = true;
            }
            else if (CourseBox.Text == "6")
            {
                c1.Visible = true;
                Cbox1.Visible = true;
                c2.Visible = true;
                Cbox2.Visible = true;
                c3.Visible = true;
                Cbox3.Visible = true;
                c4.Visible = true;
                Cbox4.Visible = true;
                c5.Visible = true;
                Cbox5.Visible = true;
                c6.Visible = true;
                Cbox6.Visible = true;
                t1.Visible = true;
                t2.Visible = true;
                t3.Visible = true;
                t4.Visible = true;
                tx5.Visible = true;
                t6.Visible = true;
                l1.Visible = true;
                l2.Visible = true;
                l3.Visible = true;
                l4.Visible = true;
                l5.Visible = true;
                l6.Visible = true;
            }
            else if (CourseBox.Text == "7")
            {
                c1.Visible = true;
                Cbox1.Visible = true;
                c2.Visible = true;
                Cbox2.Visible = true;
                c3.Visible = true;
                Cbox3.Visible = true;
                c4.Visible = true;
                Cbox4.Visible = true;
                c5.Visible = true;
                Cbox5.Visible = true;
                c6.Visible = true;
                Cbox6.Visible = true;
                c7.Visible = true;
                Cbox7.Visible = true;
                t1.Visible = true;
                t2.Visible = true;
                t3.Visible = true;
                t4.Visible = true;
                tx5.Visible = true;
                t6.Visible = true;
                t7.Visible = true;
                l1.Visible = true;
                l2.Visible = true;
                l3.Visible = true;
                l4.Visible = true;
                l5.Visible = true;
                l6.Visible = true;
                l7.Visible = true;
            }
            else if (CourseBox.Text == "8")
            {
                c1.Visible = true;
                Cbox1.Visible = true;
                c2.Visible = true;
                Cbox2.Visible = true;
                c3.Visible = true;
                Cbox3.Visible = true;
                c4.Visible = true;
                Cbox4.Visible = true;
                c5.Visible = true;
                Cbox5.Visible = true;
                c6.Visible = true;
                Cbox6.Visible = true;
                c7.Visible = true;
                Cbox7.Visible = true;
                c8.Visible = true;
                Cbox8.Visible = true;
                t1.Visible = true;
                t2.Visible = true;
                t3.Visible = true;
                t4.Visible = true;
                tx5.Visible = true;
                t6.Visible = true;
                t7.Visible = true;
                t8.Visible = true;
                l1.Visible = true;
                l2.Visible = true;
                l3.Visible = true;
                l4.Visible = true;
                l5.Visible = true;
                l6.Visible = true;
                l7.Visible = true;
                l8.Visible = true;
            }
            else if (CourseBox.Text == "9")
            {
                c1.Visible = true;
                Cbox1.Visible = true;
                c2.Visible = true;
                Cbox2.Visible = true;
                c3.Visible = true;
                Cbox3.Visible = true;
                c4.Visible = true;
                Cbox4.Visible = true;
                c5.Visible = true;
                Cbox5.Visible = true;
                c6.Visible = true;
                Cbox6.Visible = true;
                c7.Visible = true;
                Cbox7.Visible = true;
                c8.Visible = true;
                Cbox8.Visible = true;
                c9.Visible = true;
                Cbox9.Visible = true;
                t1.Visible = true;
                t2.Visible = true;
                t3.Visible = true;
                t4.Visible = true;
                tx5.Visible = true;
                t6.Visible = true;
                t7.Visible = true;
                t8.Visible = true;
                t9.Visible = true;
                l1.Visible = true;
                l2.Visible = true;
                l3.Visible = true;
                l4.Visible = true;
                l5.Visible = true;
                l6.Visible = true;
                l7.Visible = true;
                l8.Visible = true;
                l9.Visible = true;
            }
            else if (CourseBox.Text == "10")
            {
                c1.Visible = true;
                Cbox1.Visible = true;
                c2.Visible = true;
                Cbox2.Visible = true;
                c3.Visible = true;
                Cbox3.Visible = true;
                c4.Visible = true;
                Cbox4.Visible = true;
                c5.Visible = true;
                Cbox5.Visible = true;
                c6.Visible = true;
                Cbox6.Visible = true;
                c7.Visible = true;
                Cbox7.Visible = true;
                c8.Visible = true;
                Cbox8.Visible = true;
                c9.Visible = true;
                Cbox9.Visible = true;
                c10.Visible = true;
                Cbox10.Visible = true;
                t1.Visible = true;
                t2.Visible = true;
                t3.Visible = true;
                t4.Visible = true;
                tx5.Visible = true;
                t6.Visible = true;
                t7.Visible = true;
                t7.Visible = true;
                t9.Visible = true;
                t10.Visible = true;
                l1.Visible = true;
                l2.Visible = true;
                l3.Visible = true;
                l4.Visible = true;
                l5.Visible = true;
                l6.Visible = true;
                l7.Visible = true;
                l8.Visible = true;
                l9.Visible = true;
                l10.Visible = true;

            }
            else if (CourseBox.Text == "")
            {
                c1.Visible = false;
                Cbox1.Visible = false;
                c2.Visible = false;
                Cbox2.Visible = false;
                c3.Visible = false;
                Cbox3.Visible = false;
                c4.Visible = false;
                Cbox4.Visible = false;
                c5.Visible = false;
                Cbox5.Visible = false;
                c6.Visible = false;
                Cbox6.Visible = false;
                c7.Visible = false;
                Cbox7.Visible = false;
                c8.Visible = false;
                Cbox8.Visible = false;
                c9.Visible = false;
                Cbox9.Visible = false;
                c10.Visible = false;
                Cbox10.Visible = false;
                t1.Visible = false;
                t2.Visible = false;
                t3.Visible = false;
                t4.Visible = false;
                tx5.Visible = false;
                t6.Visible = false;
                t7.Visible = false;
                t8.Visible = false;
                t9.Visible = false;
                t10.Visible = false;
                l1.Visible = false;
                l2.Visible = false;
                l3.Visible = false;
                l4.Visible = false;
                l5.Visible = false;
                l6.Visible = false;
                l7.Visible = false;
                l8.Visible = false;
                l9.Visible = false;
                l10.Visible = false;
            }

            else
            {
                MessageBox.Show("Minimum Number of Course : 1 \nMaximum Number of Courses : 10", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CourseBox.Clear();
                givetext.Visible = false;
            }
        }
        private void label6_Click(object sender, EventArgs e)
        {

        }
        private void Back_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Home().Show();
        }
        private void Calculate_Click(object sender, EventArgs e)
        {
            if (t1.Checked)
            {
                tl1 = 3 * float.Parse(Cbox1.Text);
                totalCredit = totalCredit + 3;
            }
            if (l1.Checked)
            {
                tl1 = 1 * float.Parse(Cbox1.Text);
                totalCredit = totalCredit + 1;
            }

            if (t2.Checked)
            {
                tl2 = 3 * float.Parse(Cbox2.Text);
                totalCredit = totalCredit + 3;
            }
            if (l2.Checked)
            {
                tl2 = 1 * float.Parse(Cbox2.Text);
                totalCredit = totalCredit + 1;
            }

            if (t3.Checked)
            {
                tl3 = 3 * float.Parse(Cbox3.Text);
                totalCredit = totalCredit + 3;
            }
            if (l3.Checked)
            {
                tl3 = 1 * float.Parse(Cbox3.Text);
                totalCredit = totalCredit + 1;
            }

            if (t4.Checked)
            {
                tl4 = 3 * float.Parse(Cbox4.Text);
                totalCredit = totalCredit + 3;
            }
            if (l4.Checked)
            {
                tl4 = 1 * float.Parse(Cbox4.Text);
                totalCredit = totalCredit + 1;
            }

            if (tx5.Checked)
            {
                tl5 = 3 * float.Parse(Cbox5.Text);
                totalCredit = totalCredit + 3;
            }
            if (l5.Checked)
            {
                tl5 = 1 * float.Parse(Cbox5.Text);
                totalCredit = totalCredit + 1;
            }

            if (t6.Checked)
            {
                tl6 = 3 * float.Parse(Cbox6.Text);
                totalCredit = totalCredit + 3;
            }
            if (l6.Checked)
            {
                tl6 = 1 * float.Parse(Cbox6.Text);
                totalCredit = totalCredit + 1;
            }

            if (t7.Checked)
            {
                tl7 = 3 * float.Parse(Cbox7.Text);
                totalCredit = totalCredit + 3;
            }
            if (l7.Checked)
            {
                tl7 = 1 * float.Parse(Cbox7.Text);
                totalCredit = totalCredit + 1;
            }

            if (t8.Checked)
            {
                tl8 = 2 * float.Parse(Cbox8.Text);
                totalCredit = totalCredit + 2;
            }
            if (l8.Checked)
            {
                tl8 = 1 * float.Parse(Cbox8.Text);
                totalCredit = totalCredit + 1;
            }

            if (t9.Checked)
            {
                tl9 = 3 * float.Parse(Cbox9.Text);
                totalCredit = totalCredit + 3;
            }
            if (l9.Checked)
            {
                tl9 = 1 * float.Parse(Cbox9.Text);
                totalCredit = totalCredit + 1;
            }

            if (t10.Checked)
            {
                tl10 = 3 * float.Parse(Cbox10.Text);
                totalCredit = totalCredit + 3;
            }
            if (l10.Checked)
            {
                tl10 = 1 * float.Parse(Cbox10.Text);
                totalCredit = totalCredit + 1;
            }

            total = tl1 + tl2 + tl3 + tl4 + tl5 + tl6 + tl7 + tl8 + tl9 + tl10;

            float result = total / totalCredit;

            MessageBox.Show("Your CGPA: " + result.ToString("0.00"), "Current Semester's CGPA", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Hide();
            new CurrentCgpa().Show();
        }
    }
}
