using GRIFINDOtoy.GrifindoDataSetTableAdapters;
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
using Microsoft.Reporting.WinForms;

namespace GRIFINDOtoy
{
    public partial class Form8 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=desktop-hdnrq4g\\sqlexpress;Initial Catalog=Grifindo;Integrated Security=True");

        public Form8()
        {
            InitializeComponent();
        }

        private void Form8_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM Table_Salary", con);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);

            reportViewer1.LocalReport.DataSources.Clear();
            ReportDataSource source = new ReportDataSource("Grifindo", dataTable);
            reportViewer1.LocalReport.DataSources.Add(source);
            reportViewer1.LocalReport.ReportPath = @"C:\Users\asus\source\repos\Griffindo Toy\Griffindo Toy\Report1.rdlc";
            reportViewer1.RefreshReport();

        }

        private void btnREPORT_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form7 f7 = new Form7();
            f7.ShowDialog();
        }
    }
}
