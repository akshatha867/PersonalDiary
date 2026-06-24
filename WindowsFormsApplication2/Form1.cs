using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Data.SqlServerCe;

namespace WindowsFormsApplication2
{
    public partial class Form1 : Form
    {
        string connStr = @"Data Source=C:\Users\hp\OneDrive\文档\Visual Studio 2010\Projects\WindowsFormsApplication2\WindowsFormsApplication2\diary.sdf";
        SqlCeConnection conn;
        SqlCeCommand inscmd;
        

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        public static string currentUser;
        private void btnCreate_Click_1(object sender, EventArgs e)
        {
            currentUser = txtUsername.Text;
            if (txtUsername.Text == "" || txtPassword.Text == "" || txtConfirm.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }
            if (txtUsername.Text.Any(char.IsDigit))
            {
                MessageBox.Show("only characters allowed");

                if (txtPassword.Text.Any(char.IsLetter) && txtPassword.Text.Any(char.IsDigit) && txtPassword.Text.Length >= 6)
                {
                    //password is valid 


                    if (txtPassword.Text != txtConfirm.Text)
                    {
                        MessageBox.Show("Passwords do not match");
                        return;
                    }
                    try
                    {
                        conn = new SqlCeConnection(connStr);
                        string insertQry = "INSERT INTO DiaryUsers VALUES('" + txtUsername.Text + "','" + txtPassword.Text + "');";
                        inscmd = new SqlCeCommand(insertQry, conn);
                        conn.Open();
                        inscmd.ExecuteNonQuery();
                        MessageBox.Show("Account created successfully");
                        conn.Close();
                        Homepage hp = new Homepage();
                        hp.Show();
                        this.Hide();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            else
                MessageBox.Show("Password must be at least 6 characters and contain both letters and numbers");
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            currentUser = txtUsernameL.Text;
            if (txtUsernameL.Text=="" || txtPasswordL.Text=="")
            {
                MessageBox.Show("Please enter both username and password");
                return;
            }
            conn = new SqlCeConnection(connStr);
            conn.Open();
            string selectQry = "SELECT *FROM DiaryUsers WHERE Username='" + txtUsernameL.Text + "'and Password='" + txtPasswordL.Text + "'";
            inscmd = new SqlCeCommand(selectQry, conn);
            SqlCeDataReader reader = inscmd.ExecuteReader();
            
            if (reader.Read())
             
            {
                MessageBox.Show("Login successful");
                Homepage hp = new Homepage();
                hp.Show();
                this.Hide();
            }

            else
            MessageBox.Show("Invalid Username or password");
            reader.Close();
            conn.Close();

        }
            
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       
    }
}
