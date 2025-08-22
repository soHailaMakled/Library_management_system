namespace Library_Management_System_in_C_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }



        private void button1_Click(object sender, EventArgs e)
        {

            if (textBox_username.Text == "" && textBox_pass.Text == "")
            {
                MessageBox.Show("Empty text box not allowed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);



            }
            else
            {
                MessageBox.Show("Login Successful.", "success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox_username.Clear();
                textBox_pass.Clear();

                Form2 form = new Form2();
                form.Show();
            }



        }

        /* private void button2_Click(object sender, EventArgs e)
         {
             AddStudent asd = new AddStudent();
             asd.Show();
         }*/

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }










        private void textBox_pass_MouseClick(object sender, MouseEventArgs e)
        {
            if (textBox_pass.Text == "Password")
            {
                textBox_pass.Clear();
                textBox_pass.PasswordChar = '*';
            }
        }

        private void textBox_username_MouseClick(object sender, MouseEventArgs e)
        {
            if (textBox_username.Text == "Username")
            {
                textBox_username.Clear();
            }
        }

        private void button1_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void textBox_username_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}