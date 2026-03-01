using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationApplication
{
    public partial class frmStudentRegistration : Form
    {
        public frmStudentRegistration()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void frmStudentRegistration_Load(object sender, EventArgs e)
        {
            for (int day = 1; day <= 31; day++)
            {
                cbDay.Items.Add(day);
            }
            cbDay.Text = "-Day-";

            for (int Month = 1; Month <= 12; Month++)
            {
                switch (Month)
                {
                    case 1:
                        cbMon.Items.Add("1");
                        break;
                    case 2:
                        cbMon.Items.Add("2");
                        break;
                    case 3:
                        cbMon.Items.Add("3");
                        break;
                    case 4:
                        cbMon.Items.Add("4");
                        break;
                    case 5:
                        cbMon.Items.Add("5");
                        break;
                    case 6:
                        cbMon.Items.Add("6");
                        break;
                    case 7:
                        cbMon.Items.Add("7");
                        break;
                    case 8:
                        cbMon.Items.Add("8");
                        break;
                    case 9:
                        cbMon.Items.Add("9");
                        break;
                    case 10:
                        cbMon.Items.Add("10");
                        break;
                    case 11:
                        cbMon.Items.Add("11");
                        break;
                    case 12:
                        cbMon.Items.Add("12");
                        break;
                }
            }
            cbMon.Text = "-Month-";

            for (int year = 1900; year <= DateTime.Now.Year; year++)
            {
                cbYr.Items.Add(year);
            }
            cbYr.Text = "-Year-";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Ln = tbLastName.Text;
            string Fn = tbFirstName.Text;
            string Md = tbMiddleName.Text;

            if (string.IsNullOrEmpty(Ln))
            {
                MessageBox.Show("Please enter your Last Name.");
                tbLastName.Focus();
                return;
            }

            for (int first = 0; first < Ln.Length; first++)
            {
                if (!char.IsLetter(Ln[first]))
                {
                    MessageBox.Show("Last Name should contain letters only.","Invalid Input",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    tbLastName.Focus();
                    return;
                }
            }

            if (string.IsNullOrEmpty(Fn))
            {
                MessageBox.Show("Please enter your Last Name.");
                tbFirstName.Focus();
                return;
            }

            for (int last = 0; last < Fn.Length; last++)
            {
                if (!char.IsLetter(Fn[last]))
                {
                    MessageBox.Show("First Name should contain letters only.","Invalid Input",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    tbFirstName.Focus();
                    return;
                }
            }

            if (string.IsNullOrEmpty(Md))
            {
                MessageBox.Show("Please enter your Last Name.");
                tbMiddleName.Focus();
                return;
            }
            for (int middle = 0; middle < Md.Length; middle++)
            {
                if (!char.IsLetter(Md[middle]))
                {
                    MessageBox.Show("Middle Name should contain letters only.","Invalid Input",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    tbMiddleName.Focus();
                    return;
                }
            }

            if (cbDay.SelectedItem == null)
            {
                MessageBox.Show("Please select a Day.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbMon.SelectedItem == null)
            {
                MessageBox.Show("Please select a Month.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbYr.SelectedItem == null)
            {
                MessageBox.Show("Please select a Year.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

                if (!rBMale.Checked && !rBFemale.Checked)
            {
                MessageBox.Show("Please select your Gender.", "Missing Information",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            string gD = rBMale.Checked ? "Male" : "Female";

            string Day = cbDay.SelectedItem.ToString();
            string Month = cbMon.SelectedItem.ToString();
            string Year = cbYr.SelectedItem.ToString();
            string BD = Day + "/" + Month + "/" + Year;

            string m = "Student name: " + Fn + " " + Md + " " + Ln + "\n" +"Gender: " + gD + "\n" +"Date of birth: " + BD + "\n";

            MessageBox.Show(m, "Student Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void rBFemale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbYr_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
