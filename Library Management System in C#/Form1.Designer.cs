namespace Library_Management_System_in_C_
{
    partial class Form1
    {

        private System.ComponentModel.IContainer components = null;


        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            textBox_pass = new TextBox();
            textBox_username = new TextBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            panel2 = new Panel();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // textBox_pass
            // 
            textBox_pass.BackColor = Color.Thistle;
            textBox_pass.Font = new Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            textBox_pass.Location = new Point(80, 338);
            textBox_pass.Name = "textBox_pass";
            textBox_pass.Size = new Size(239, 39);
            textBox_pass.TabIndex = 1;
            textBox_pass.Text = "Password";
            textBox_pass.MouseClick += textBox_pass_MouseClick;
            // 
            // textBox_username
            // 
            textBox_username.BackColor = Color.Thistle;
            textBox_username.Font = new Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            textBox_username.Location = new Point(80, 251);
            textBox_username.Name = "textBox_username";
            textBox_username.Size = new Size(239, 39);
            textBox_username.TabIndex = 2;
            textBox_username.Text = "Username";
            textBox_username.MouseClick += textBox_username_MouseClick;
            textBox_username.TextChanged += textBox_username_TextChanged;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Bisque;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(27, 249);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(39, 41);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Bisque;
            pictureBox3.ErrorImage = null;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(27, 336);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(39, 44);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ButtonHighlight;
            panel2.Location = new Point(80, 377);
            panel2.Name = "panel2";
            panel2.Size = new Size(235, 5);
            panel2.TabIndex = 6;
            // 
            // button1
            // 
            button1.AllowDrop = true;
            button1.BackColor = Color.Thistle;
            button1.BackgroundImageLayout = ImageLayout.Center;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            button1.Location = new Point(80, 424);
            button1.Name = "button1";
            button1.Size = new Size(228, 91);
            button1.TabIndex = 7;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            button1.MouseClick += button1_MouseClick;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 58);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(338, 163);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonHighlight;
            panel1.Location = new Point(80, 288);
            panel1.Name = "panel1";
            panel1.Size = new Size(241, 5);
            panel1.TabIndex = 10;
            // 
            // button3
            // 
            button3.BackColor = Color.Thistle;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            button3.ForeColor = Color.Brown;
            button3.Location = new Point(308, 12);
            button3.Name = "button3";
            button3.Size = new Size(42, 30);
            button3.TabIndex = 11;
            button3.Text = "X";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(362, 527);
            Controls.Add(button3);
            Controls.Add(panel1);
            Controls.Add(textBox_username);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(panel2);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(textBox_pass);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            ForeColor = SystemColors.ActiveCaptionText;
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBox_pass;
        private TextBox textBox_username;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;

        private Panel panel2;
        private Button button1;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Button button3;
    }
}