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
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=desktop-hdnrq4g\\sqlexpress;Initial " + "Catalog=Grifindo;Integrated Security=True");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
         
        }

        private void btnEXIT_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chbView_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void btnLOGIN_Click(object sender, EventArgs e)
        {
    
            string Username, Password;
            Username = txtUserName.Text;
            Password = txtPassword.Text;

            string querry = "select * from Table_Login where UserName='" + txtUserName.Text + "'AND password='" + txtPassword.Text + "'";
            SqlCommand cmd = new SqlCommand(querry,con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                Username = txtUserName.Text;
                Password = txtPassword.Text;
                MessageBox.Show("Login Successfully", "login", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                Form2 f2 = new Form2();
                f2.ShowDialog();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password", "login");
                con.Close();
            }
        }
    }
}
