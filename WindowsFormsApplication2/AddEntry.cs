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
    public partial class AddEntry : Form
    {
        string connStr = @"Data Source=C:\Users\hp\OneDrive\文档\Visual Studio 2010\Projects\WindowsFormsApplication2\WindowsFormsApplication2\diary.sdf";
       SqlCeConnection conn;
        SqlCeCommand inscmd;
        
        public AddEntry()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string content = txtContent.Text.Replace("'", "''");
                conn = new SqlCeConnection(connStr);
                string qry = "INSERT INTO Entries(Username,Content,Date,Title) VALUES(@Username, @Content, @Date, @Title)";
                inscmd = new SqlCeCommand(qry, conn);
                inscmd.Parameters.AddWithValue("@Username",Form1.currentUser);
                inscmd.Parameters.AddWithValue("@Content",content);
                inscmd.Parameters.AddWithValue("@Date", DateTime.Now);
                inscmd.Parameters.AddWithValue("@Title", txtTitle.Text);
                conn.Open();
                inscmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Entry saved successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Homepage hp = new Homepage();
            hp.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Homepage hp = new Homepage();
            hp.Show();
            this.Hide();
        } 
    }
}
