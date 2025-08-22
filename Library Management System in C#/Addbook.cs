using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Management_System_in_C_
{
    public partial class Addbook : Form
    {
        public Addbook()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           // string bname = textBox1.Text;
           // string bauthor = textBox2.Text;
           // string bdate = dateTimePicker1.Text;
           //Int64  price=Int64.Parse(textBox3.Text);
           // Int64 quans = Int64.Parse(textBox4.Text);

           // SqlConnection con = new SqlConnection();
           // con.ConnectionString = "data = DESKTOP-1B4GN3R";

            //if (textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "")
            //{


            //    MessageBox.Show("Data saved .", "success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    textBox1.Clear();
            //    textBox2.Clear();
            //    textBox2.Clear();
            //    textBox3.Clear();
            //    textBox4.Clear();
            //}
            //else
            //{
            //    MessageBox.Show("Empty text box not allowed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}


        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure ?\n This will delete your Data", "Are you sure?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            { this.Close(); }



        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
