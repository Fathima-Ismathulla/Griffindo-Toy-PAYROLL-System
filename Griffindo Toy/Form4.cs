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
    public partial class Form4 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=desktop-hdnrq4g\\sqlexpress;Initial Catalog=Grifindo;Integrated Security=True");

        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            try
            {
                string sqlSearch;
                sqlSearch = "SELECT * FROM Table_Settings";
                SqlCommand cmd = new SqlCommand(sqlSearch, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read()) 
                {
                    dtBeginDate.Text = dr["BeginDate"].ToString();
                    dtEndDate.Text = dr["EndDate"].ToString();
                    txtDateRange.Text = dr["DateRange"].ToString();
                    txtNoLeaves.Text = dr["NoLeave"].ToString();
                }
                else
                {
                    MessageBox.Show("UPDATEsuccessfully");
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

        private void btnsaveUPDATE_Click(object sender, EventArgs e)
        {
            try
            {
                string SqlUpdate;
                SqlUpdate = "UPDATE Table_Settings SET BeginDate='" + dtBeginDate.Value + "', EndDate='" + dtEndDate.Value + "', DateRange='" + txtDateRange.Text + "', NoLeave='" + txtNoLeaves.Text + "'";
                SqlCommand cmd = new SqlCommand(SqlUpdate, con);
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("SAVEupdated Successfully");
                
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

        private void txtDateRange_TextChanged(object sender, EventArgs e)
        {
            DateTime BeginDate, EndDate;
            TimeSpan gap;
            double nodays;

            BeginDate = dtBeginDate.Value;
            EndDate = dtEndDate.Value;
            gap = EndDate - BeginDate;
            nodays = gap.TotalDays;
            txtDateRange.Text = nodays.ToString();
        }

        private void btnBACK_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 f2 = new Form2();
            f2.ShowDialog();
        }
    }
}


