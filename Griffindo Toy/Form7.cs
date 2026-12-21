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
    public partial class Form7 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=desktop-hdnrq4g\\sqlexpress;Initial Catalog=Grifindo;Integrated Security=True");

        public Form7()
        {
            InitializeComponent();
        }

        private void fillgrid()
        {
            string sqlViewAll = "SELECT * FROM Table_Salary";
            SqlDataAdapter da = new SqlDataAdapter(sqlViewAll, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Open();
            dataGridView1.DataSource = dt;
            con.Close();
        }
            private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
            {
             
            }

        private void Form7_Load(object sender, EventArgs e)
        {
                fillgrid();
        }

        private void btnEXIT_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
