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
    public partial class EditEntry : Form
    {
        string connStr = @"Data Source=C:\Users\hp\OneDrive\文档\Visual Studio 2010\Projects\WindowsFormsApplication2\WindowsFormsApplication2\diary.sdf";
        SqlCeConnection conn;
        SqlCeCommand cmd;
        SqlCeDataAdapter ada;
        DataTable dt;

        public EditEntry()
        {
            InitializeComponent();

        }

        private void EditEntry_Load(object sender, EventArgs e)
        {
            conn = new SqlCeConnection(connStr);
            string qry = "SELECT EntryId,Title,[Date],Content From Entries WHERE Username=@user";
            cmd = new SqlCeCommand(qry, conn);
            cmd.Parameters.AddWithValue("@user", Form1.currentUser);
            ada = new SqlCeDataAdapter(cmd);
            dt = new DataTable();
            ada.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.Columns["EntryId"].Visible = false;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtContent.Text = row.Cells["Content"].Value.ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (dataGridView1.CurrentRow != null)
            {
                int EntryId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["EntryId"].Value);
                conn = new SqlCeConnection(connStr);
                {
                    conn.Open();
                    string qry = "UPDATE Entries SET Content=@content WHERE EntryId=@EntryId";
                    cmd = new SqlCeCommand(qry, conn);
                    cmd.Parameters.AddWithValue("@content", txtContent.Text);
                    cmd.Parameters.AddWithValue("@EntryId", EntryId);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                MessageBox.Show("Entry updated!");
                EditEntry_Load(null, null);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int EntryId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["EntryId"].Value);
                conn = new SqlCeConnection(connStr);
                {
                    conn.Open();
                    string query = "DELETE FROM Entries WHERE EntryId=@EntryId";
                    cmd = new SqlCeCommand(query, conn);
                    cmd.Parameters.AddWithValue("@EntryId", EntryId);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                MessageBox.Show("Entry deleted!");
                EditEntry_Load(null, null);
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


    

           
