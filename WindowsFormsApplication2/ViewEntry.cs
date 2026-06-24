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
    public partial class ViewEntry : Form
    {
        string connStr = @"Data Source=C:\Users\hp\OneDrive\文档\Visual Studio 2010\Projects\WindowsFormsApplication2\WindowsFormsApplication2\diary.sdf";
        SqlCeDataAdapter ada;
        SqlCeConnection conn;
        DataTable dt;

        public ViewEntry()
        {
            InitializeComponent();
        }

        
        private void btnBack_Click(object sender, EventArgs e)
        {
            Homepage hp = new Homepage();
            hp.Show();
            this.Hide();
        }

        private void ViewEntry_Load(object sender, EventArgs e)
        {
            conn = new SqlCeConnection(connStr);
            string qry = "SELECT Date,Title,Content FROM Entries WHERE Username='" + Form1.currentUser + "'";
            ada = new SqlCeDataAdapter(qry, conn);
            dt = new DataTable();
            ada.Fill(dt);
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.DataSource = dt;
         }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtContent.Text = row.Cells["Content"].Value.ToString();
            }
        }
        }
    }


        
            
    

