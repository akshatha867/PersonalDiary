using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlServerCe;

namespace WindowsFormsApplication2
{
    public partial class Homepage : Form
    {
        string connStr = @"Data Source=C:\Users\hp\OneDrive\文档\Visual Studio 2010\Projects\WindowsFormsApplication2\WindowsFormsApplication2\diary.sdf";
        SqlCeConnection conn;
        SqlCeCommand cmd;
        
        public Homepage()
        {
            InitializeComponent();
        }

        private void Homepage_Load(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 fm1 = new Form1();
            fm1.Show();
            this.Hide();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddEntry add = new AddEntry();
            add.Show();
            this.Hide();
            
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            conn = new SqlCeConnection(connStr);
            string qry = "SELECT COUNT(*) FROM Entries WHERE Username='" + Form1.currentUser + "'";
            cmd = new SqlCeCommand(qry, conn);
            conn.Open();
            int recordCount = (int)cmd.ExecuteScalar();
            conn.Close();
            if (recordCount > 0)
            {
                ViewEntry view = new ViewEntry();
                view.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("No records found");
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            conn = new SqlCeConnection(connStr);
            string qry = "SELECT COUNT(*) FROM Entries WHERE Username='" + Form1.currentUser + "'";
            cmd = new SqlCeCommand(qry, conn);
            conn.Open();
            int recordCount = (int)cmd.ExecuteScalar();
            conn.Close();
            if (recordCount > 0)
            {
                EditEntry edit = new EditEntry();
                edit.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("No records found");
            }
        }

       
        
    }
}
