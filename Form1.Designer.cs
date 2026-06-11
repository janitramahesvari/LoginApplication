namespace LoginApplication
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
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
            lblnama = new Label();
            lblpw = new Label();
            txtnama = new TextBox();
            txtpw = new TextBox();
            btnlogin = new Button();
            btncancel = new Button();
            cbpw = new CheckBox();
            pictureBox1 = new PictureBox();
            linkLabel1 = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblnama
            // 
            lblnama.AutoSize = true;
            lblnama.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblnama.ForeColor = Color.Purple;
            lblnama.Location = new Point(336, 62);
            lblnama.Name = "lblnama";
            lblnama.Size = new Size(97, 25);
            lblnama.TabIndex = 0;
            lblnama.Text = "Username";
            // 
            // lblpw
            // 
            lblpw.AutoSize = true;
            lblpw.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblpw.ForeColor = Color.Purple;
            lblpw.Location = new Point(336, 133);
            lblpw.Name = "lblpw";
            lblpw.Size = new Size(92, 25);
            lblpw.TabIndex = 1;
            lblpw.Text = "Password";
            // 
            // txtnama
            // 
            txtnama.Location = new Point(491, 62);
            txtnama.Name = "txtnama";
            txtnama.Size = new Size(125, 27);
            txtnama.TabIndex = 2;
            // 
            // txtpw
            // 
            txtpw.Location = new Point(491, 130);
            txtpw.Name = "txtpw";
            txtpw.PasswordChar = '*';
            txtpw.Size = new Size(125, 27);
            txtpw.TabIndex = 3;
            // 
            // btnlogin
            // 
            btnlogin.BackColor = Color.HotPink;
            btnlogin.ForeColor = SystemColors.ButtonHighlight;
            btnlogin.Location = new Point(474, 253);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(98, 42);
            btnlogin.TabIndex = 4;
            btnlogin.Text = "Login";
            btnlogin.UseVisualStyleBackColor = false;
            btnlogin.Click += btnlogin_Click;
            // 
            // btncancel
            // 
            btncancel.BackColor = Color.MediumPurple;
            btncancel.ForeColor = SystemColors.ButtonHighlight;
            btncancel.Location = new Point(587, 253);
            btncancel.Name = "btncancel";
            btncancel.Size = new Size(105, 42);
            btncancel.TabIndex = 5;
            btncancel.Text = "Cancel";
            btncancel.UseVisualStyleBackColor = false;
            btncancel.Click += btncancel_Click;
            // 
            // cbpw
            // 
            cbpw.AutoSize = true;
            cbpw.Location = new Point(522, 186);
            cbpw.Name = "cbpw";
            cbpw.Size = new Size(132, 24);
            cbpw.TabIndex = 6;
            cbpw.Text = "Show Password";
            cbpw.UseVisualStyleBackColor = true;
            cbpw.CheckedChanged += cbpw_CheckedChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._lock;
            pictureBox1.Location = new Point(133, 62);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(130, 127);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.LinkColor = Color.Purple;
            linkLabel1.Location = new Point(522, 312);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(125, 20);
            linkLabel1.TabIndex = 8;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Forgot Password?";
            linkLabel1.VisitedLinkColor = Color.Black;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(800, 450);
            Controls.Add(linkLabel1);
            Controls.Add(pictureBox1);
            Controls.Add(cbpw);
            Controls.Add(btncancel);
            Controls.Add(btnlogin);
            Controls.Add(txtpw);
            Controls.Add(txtnama);
            Controls.Add(lblpw);
            Controls.Add(lblnama);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblnama;
        private Label lblpw;
        private TextBox txtnama;
        private TextBox txtpw;
        private Button btnlogin;
        private Button btncancel;
        private CheckBox cbpw;
        private PictureBox pictureBox1;
        private LinkLabel linkLabel1;
    }
}
