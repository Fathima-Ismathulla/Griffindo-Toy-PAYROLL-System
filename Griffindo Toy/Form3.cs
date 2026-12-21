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
    public partial class Form3 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=desktop-hdnrq4g\\sqlexpress;Initial Catalog=Grifindo;Integrated Security=True");

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void btnSEARCH_Click(object sender, EventArgs e)
        {
            try
            {
                string sqlSearch;
                sqlSearch = "SELECT * FROM Table_Employee WHERE mplyID='" + cmbmplyID.Text + "'";
                SqlCommand cmd = new SqlCommand(sqlSearch, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtName.Text = dr["Name"].ToString();
                    txtAddress.Text = dr["Address"].ToString();
                    txtTelNo.Text = dr["TelNo"].ToString();
                    txtSalary.Text = dr["Salary"].ToString();
                    txtAllowance.Text = dr["Allowance"].ToString();
                    txtOThourlyrate.Text = dr["OThourlyrate"].ToString();
                    txtEmail.Text = dr["Email"].ToString();
                    dtDOB.Text = dr["DOB"].ToString();
                    txtNIC.Text = dr["NIC"].ToString();
                    if (dr["Gender"].Equals("M"))
                        rdbMale.Checked = true;
                    else
                        rdbFemale.Checked = true;
                }
                else
                {
                    MessageBox.Show("Employee not available");
                    clear();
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

        private void btnCLEAR_Click(object sender, EventArgs e)
        {
            clear();
        }
        private void clear()
        {
            cmbmplyID.Text = "";
            txtName.Clear();
            txtAddress.Clear();
            txtTelNo.Clear();
            txtSalary.Clear();
            txtAllowance.Clear();
            txtOThourlyrate.Clear();
            txtEmail.Clear();
            txtNIC.Clear();
            dtDOB.Text = "";
            rdbMale.Checked = false;
            rdbFemale.Checked = false;
            cmbmplyID.Focus();
        }

        private void btnINSERT_Click(object sender, EventArgs e)
        {
            try
            {
                string gen;
                if (rdbMale.Checked == true)
                    gen = "M";
                else
                    gen = "F";
                string sqlInsert;
                sqlInsert = "INSERT INTO Table_Employee (mplyID, Name, Gender, DOB, Address, TelNo, Salary, Allowance, OThourlyrate, Email, NIC)" +
                    "VALUES ('" + cmbmplyID.Text + "', '" + txtName.Text + "', '" + gen + "', '" + dtDOB.Value + "', '" + txtAddress.Text + "', '" + txtTelNo.Text + "', '" + txtSalary.Text + "', '" + txtAllowance.Text + "', '" + txtOThourlyrate.Text + "', '" + txtEmail.Text + "', '" + txtNIC.Text + "' )";
                SqlCommand cmd = new SqlCommand(sqlInsert, con);
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Inserted");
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

        private void btnUPDATE_Click(object sender, EventArgs e)
        {
            try
            {
                string gen;
                if (rdbMale.Checked == true)
                    gen = "M";
                else
                    gen = "F";
                string SqlUpdate;
                SqlUpdate = "UPDATE Table_Employee SET Gender='" + gen + "', DOB='" + dtDOB.Value + "', Name='" + txtName.Text + "' , Address='" + txtAddress.Text + "' , TelNo='" + txtTelNo.Text + "' , Salary='" + txtSalary.Text + "' , Allowance='" + txtAllowance.Text + "' , OThourlyrate='" + txtOThourlyrate.Text + "' , Email='" + txtEmail.Text + "' , NIC='" + txtNIC.Text + "'WHERE mplyID='" + cmbmplyID.Text + "'";
                SqlCommand cmd = new SqlCommand(SqlUpdate, con);
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Updated Successfully");
                clear();
                con.Close();
            }
            catch (Exception er)
            {
                MessageBox.Show(er.Message);
                Focus();
            }
        }

        private void btnDELETE_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult res;
                res = MessageBox.Show("Are you sure to delete this record(YES/no)?", "Confirmation", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res == DialogResult.Yes)
                {
                    string SqlDelete;
                    SqlDelete = "DELETE FROM Table_Employee WHERE mplyID='" + cmbmplyID.Text + "'";
                    SqlCommand cmd = new SqlCommand(SqlDelete, con);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Deleted successfully");
                }
                clear();
                con.Close();
            }
            catch (Exception er)
            {
                MessageBox.Show(er.Message);
            }
        }

        private void btnVIEWALL_Click(object sender, EventArgs e)
        {
             Form6 f6 = new Form6();
             f6.ShowDialog();
        }

        private void cmbmplyID_SelectedIndexChanged(object sender, EventArgs e)
        {
            fillcombo();
        }
        private void fillcombo()
        {
            string sqlselect;
            sqlselect = "SELECT mlpyID FROM Employee";
            SqlDataAdapter da = new SqlDataAdapter(sqlselect, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbmplyID.DataSource = dt;
            cmbmplyID.DisplayMember = "mplyID";
            cmbmplyID.ValueMember = "mplyID";
        }

        private void btnBACK_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 f2 = new Form2();
            f2.ShowDialog();
        }
    }
}
    