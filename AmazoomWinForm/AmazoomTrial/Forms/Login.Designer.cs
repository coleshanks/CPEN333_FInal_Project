
namespace AmazoomTrial
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.Label labelUsername;
            System.Windows.Forms.Label labelPassword;
            System.Windows.Forms.Label labelWelcome;
            System.Windows.Forms.Label label3;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.textBoxUsername = new System.Windows.Forms.TextBox();
            this.textBoxPassword = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.labelInvalid = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.amazoomButton1 = new AmazoomTrial.Components.AmazoomButton();
            this.amazoomPanel1 = new AmazoomTrial.Components.AmazoomPanel();
            this.labelSignUp = new System.Windows.Forms.Label();
            labelUsername = new System.Windows.Forms.Label();
            labelPassword = new System.Windows.Forms.Label();
            labelWelcome = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            this.amazoomPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelUsername
            // 
            labelUsername.AutoSize = true;
            labelUsername.BackColor = System.Drawing.Color.Transparent;
            labelUsername.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            labelUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            labelUsername.Location = new System.Drawing.Point(297, 305);
            labelUsername.Name = "labelUsername";
            labelUsername.Size = new System.Drawing.Size(105, 24);
            labelUsername.TabIndex = 3;
            labelUsername.Text = "Username";
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.BackColor = System.Drawing.Color.Transparent;
            labelPassword.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            labelPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            labelPassword.Location = new System.Drawing.Point(296, 396);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new System.Drawing.Size(103, 24);
            labelPassword.TabIndex = 4;
            labelPassword.Text = "Password";
            // 
            // labelWelcome
            // 
            labelWelcome.AutoSize = true;
            labelWelcome.BackColor = System.Drawing.Color.White;
            labelWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            labelWelcome.Location = new System.Drawing.Point(396, 47);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new System.Drawing.Size(203, 46);
            labelWelcome.TabIndex = 5;
            labelWelcome.Text = "amazoom";
            labelWelcome.Click += new System.EventHandler(this.labelWelcome_Click);
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = System.Drawing.Color.White;
            label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            label3.Location = new System.Drawing.Point(591, 59);
            label3.Margin = new System.Windows.Forms.Padding(0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(50, 30);
            label3.TabIndex = 10;
            label3.Text = ".ca";
            label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // textBoxUsername
            // 
            this.textBoxUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.textBoxUsername.Location = new System.Drawing.Point(300, 329);
            this.textBoxUsername.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxUsername.Name = "textBoxUsername";
            this.textBoxUsername.Size = new System.Drawing.Size(400, 39);
            this.textBoxUsername.TabIndex = 0;
            this.textBoxUsername.TextChanged += new System.EventHandler(this.textBoxUsername_TextChanged);
            this.textBoxUsername.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxUsername_KeyDown);
            // 
            // textBoxPassword
            // 
            this.textBoxPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.textBoxPassword.Location = new System.Drawing.Point(300, 420);
            this.textBoxPassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxPassword.Name = "textBoxPassword";
            this.textBoxPassword.PasswordChar = '*';
            this.textBoxPassword.Size = new System.Drawing.Size(400, 39);
            this.textBoxPassword.TabIndex = 1;
            this.textBoxPassword.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.label1.Location = new System.Drawing.Point(297, 217);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(340, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "User login: username - User, password - 12345";
            // 
            // labelInvalid
            // 
            this.labelInvalid.AutoSize = true;
            this.labelInvalid.ForeColor = System.Drawing.Color.Red;
            this.labelInvalid.Location = new System.Drawing.Point(400, 478);
            this.labelInvalid.Name = "labelInvalid";
            this.labelInvalid.Size = new System.Drawing.Size(219, 20);
            this.labelInvalid.TabIndex = 7;
            this.labelInvalid.Text = "Invalid username or password";
            this.labelInvalid.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.label2.Location = new System.Drawing.Point(297, 244);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(399, 20);
            this.label2.TabIndex = 8;
            this.label2.Text = "Manager login: username - Manager, password - qwerty";
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.textBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            this.textBox1.Location = new System.Drawing.Point(300, 153);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(135, 46);
            this.textBox1.TabIndex = 13;
            this.textBox1.Text = "Sign-In";
            // 
            // amazoomButton1
            // 
            this.amazoomButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(189)))), ((int)(((byte)(105)))));
            this.amazoomButton1.FlatAppearance.BorderSize = 0;
            this.amazoomButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.amazoomButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amazoomButton1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            this.amazoomButton1.Location = new System.Drawing.Point(300, 521);
            this.amazoomButton1.Name = "amazoomButton1";
            this.amazoomButton1.Size = new System.Drawing.Size(400, 51);
            this.amazoomButton1.TabIndex = 12;
            this.amazoomButton1.Text = "Sign In";
            this.amazoomButton1.UseVisualStyleBackColor = false;
            this.amazoomButton1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.AmazoomButton1_MouseClick);
            // 
            // amazoomPanel1
            // 
            this.amazoomPanel1.BackColor = System.Drawing.Color.Transparent;
            this.amazoomPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.amazoomPanel1.CausesValidation = false;
            this.amazoomPanel1.Controls.Add(this.labelSignUp);
            this.amazoomPanel1.ForeColor = System.Drawing.Color.Gainsboro;
            this.amazoomPanel1.Location = new System.Drawing.Point(250, 119);
            this.amazoomPanel1.Name = "amazoomPanel1";
            this.amazoomPanel1.Size = new System.Drawing.Size(500, 550);
            this.amazoomPanel1.TabIndex = 14;
            // 
            // labelSignUp
            // 
            this.labelSignUp.AutoSize = true;
            this.labelSignUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelSignUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSignUp.ForeColor = System.Drawing.Color.DimGray;
            this.labelSignUp.Location = new System.Drawing.Point(140, 491);
            this.labelSignUp.Name = "labelSignUp";
            this.labelSignUp.Size = new System.Drawing.Size(235, 20);
            this.labelSignUp.TabIndex = 9;
            this.labelSignUp.Text = "Don\'t have an account? Sign up";
            this.labelSignUp.Click += new System.EventHandler(this.labelSignUp_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(978, 744);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.amazoomButton1);
            this.Controls.Add(label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labelInvalid);
            this.Controls.Add(this.label1);
            this.Controls.Add(labelWelcome);
            this.Controls.Add(labelPassword);
            this.Controls.Add(labelUsername);
            this.Controls.Add(this.textBoxPassword);
            this.Controls.Add(this.textBoxUsername);
            this.Controls.Add(this.amazoomPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Login";
            this.Text = "Login";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Login_FormClosing);
            this.Load += new System.EventHandler(this.Login_Load);
            this.amazoomPanel1.ResumeLayout(false);
            this.amazoomPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxUsername;
        private System.Windows.Forms.TextBox textBoxPassword;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelInvalid;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelSignUp;
        private Components.AmazoomButton amazoomButton1;
        private System.Windows.Forms.TextBox textBox1;
        private Components.AmazoomPanel amazoomPanel1;
    }
}

