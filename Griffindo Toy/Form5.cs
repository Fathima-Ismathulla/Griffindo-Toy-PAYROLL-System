using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GRIFINDOtoy
{
    public partial class Form5 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=desktop-hdnrq4g\\sqlexpress;Initial Catalog=Grifindo;Integrated Security=True");

        public float monthlysalary { get; private set; }

        public Form5()
        {
            InitializeComponent();
        }
        private void clear()
        {
            dtBeginDate.Text = "";
            dtEndDate.Text = "";
            txtDateRange.Clear();
            txtNoLeaves.Clear();
            cmbEmpoyeeID.Text = "";
            txtName.Clear();
            txtMonthlySalary.Clear();
            txtOThourlyrate.Clear();
            txtGovTax.Clear();
            txtDayAbsents.Clear();
            txtNoHoliday.Clear();
            txtNoLeaves.Clear();
            txtOThour.Clear();
            txtNoPay.Clear();
            txtBasePay.Clear();
            txtGrossPay.Clear();
            txtOThourlyrate.Clear();
            txtAllowance.Clear();
            txtOverallAttandance.Clear();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
           
        }

        private void btnVALIDATE_Click(object sender, EventArgs e)
        {
            try
            {
                string sqlsearch;
                sqlsearch = "SELECT * FROM Table_Settings WHERE BeginDate='" + dtBeginDate.Value + "' AND EndDate='" + dtEndDate.Value + "'";
                SqlCommand cmd = new SqlCommand(sqlsearch, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    dtBeginDate.Text = dr["BeginDate"].ToString();
                    dtEndDate.Text = dr["EndDate"].ToString();
                    txtNoLeaves.Text = dr["NoLeave"].ToString();
                    txtDateRange.Text = dr["DateRange"].ToString();
                }
                else
                {
                    MessageBox.Show("BeginDate and EndDate are not Valid");
                }
            }
            catch (Exception er)
            {
                MessageBox.Show(er.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 f2 = new Form2();
            f2.ShowDialog();
        }

        private void btnSEARCH_Click(object sender, EventArgs e)
        {
            try
            {
                string sqlsearch;
                sqlsearch = "SELECT * FROM Table_Employee WHERE mplyID='" + cmbEmpoyeeID.Text + "'";
                SqlCommand cmd = new SqlCommand(sqlsearch, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtName.Text = dr["Name"].ToString();
                    txtMonthlySalary.Text = dr["Salary"].ToString();
                    txtOThourlyrate.Text = dr["OThourlyrate"].ToString();
                    txtAllowance.Text = dr["Allowance"].ToString();
                    txtEmail.Text = dr["Email"].ToString();
                }
                else
                {
                    MessageBox.Show("");
                }
            }
            catch (Exception er)
            {
                MessageBox.Show(er.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnAddToSalary_Click(object sender, EventArgs e)
        {
            DateTime date = dtBeginDate.Value;
            int month = date.Month;
            try
            {
                string sqlInsert;
                sqlInsert = "INSERT INTO Table_Salary (EmployeeID, Name, No_Pay, Base_Pay, Gross_Pay,Gov_Tax) " +
                    "VALUES ('" + cmbEmpoyeeID.Text + "', '" + txtName.Text + "', '" + txtNoPay.Text + "', '" + txtBasePay.Text + "', '" + txtGrossPay.Text + "', '" + txtGovTax.Text + "')";
                SqlCommand cmd = new SqlCommand(sqlInsert, con);
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Salary details inserted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                clear();
            }
            catch (Exception er)
            {
                MessageBox.Show(er.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnCULCULATE_Click(object sender, EventArgs e)
        {
            float DateRange, NoLeaves, DayAbsents, NoHoliday, OTHours, OverallAttandance, MonthlySalary, 
                Allowance, OThourlyrate, GovTax, NoPay, BasePay, GrossPay, OThour, TaxRate;

            DateRange =int.Parse(txtDateRange.Text);
            NoLeaves = float.Parse(txtNoLeaves.Text);
            DayAbsents = float.Parse(txtDayAbsents.Text);
            NoHoliday = float.Parse(txtNoHoliday.Text);

            OverallAttandance = DateRange - (NoLeaves + DayAbsents + NoHoliday);
            txtOverallAttandance.Text = OverallAttandance.ToString();

            /// No_pay CULCUTALTION
            MonthlySalary = float.Parse(txtMonthlySalary.Text);
            if (OverallAttandance < DateRange)
            {
                NoPay = (MonthlySalary / DateRange) * DayAbsents;
                txtNoPay.Text = NoPay.ToString();
            }

            /// Base_pay CULCULATION
            Allowance = float.Parse(txtAllowance.Text);
            OThourlyrate = float.Parse(txtOThourlyrate.Text);
            OTHours = float.Parse(txtOThour.Text);
            OThour = OTHours * OThourlyrate;
            BasePay = MonthlySalary + Allowance + OThour;
            txtBasePay.Text = BasePay.ToString();
            txtOThour.Text = OThour.ToString();

            /// Gross_pay CULCULATION
            TaxRate = float.Parse(txtGovTax.Text);
            NoPay = float.Parse(txtNoPay.Text);
            GovTax = BasePay * TaxRate / 100;
            GrossPay = BasePay - (NoPay + GovTax);
            txtGrossPay.Text = GrossPay.ToString();

        }

        private void txtDateRange_TextChanged(object sender, EventArgs e)
        {
            DateTime BeginDate, EndDate;
            TimeSpan gap;
            double NoDay;
            BeginDate = dtBeginDate.Value;
            EndDate = dtEndDate.Value;
            gap = EndDate - BeginDate;
            NoDay = gap.TotalDays;
            txtDateRange.Text = NoDay.ToString();
        }

        private void fillcombo()
        {
                string sqlselect;
                sqlselect = "SELECT mplyID FROM Employee_Table";
                SqlDataAdapter da = new SqlDataAdapter(sqlselect, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbEmpoyeeID.DataSource = dt;
                cmbEmpoyeeID.DisplayMember = "mplyID";
                cmbEmpoyeeID.ValueMember = "mplyID";
        }

        private void cmbmplyID_SelectedIndexChanged(object sender, EventArgs e)
        {
            fillcombo();
        }

        private void btnGENERATEREPORT_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form8 f8 = new Form8();
            f8.ShowDialog();
        }
    }
}
    

