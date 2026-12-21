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
    public partial class Form6 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=desktop-hdnrq4g\\sqlexpress;Initial Catalog=Grifindo;Integrated Security=True");

        public Form6()
        {
            InitializeComponent();
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            fillgrid();
        }

        private void fillgrid()
        {
            string sqlfill;
            sqlfill = "SELECT * FROM Table_Employee";
            SqlDataAdapter da = new SqlDataAdapter(sqlfill, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView.DataSource = dt;
            con.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            fillgrid();
        }
    }
}
    

