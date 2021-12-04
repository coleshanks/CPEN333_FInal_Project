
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label labelUsername;
            System.Windows.Forms.Label labelPassword;
            System.Windows.Forms.Label labelWelcome;
            System.Windows.Forms.Label labeldotca;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.textBoxUsername = new System.Windows.Forms.TextBox();
            this.textBoxPassword = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.labelInvalid = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxSignIn = new System.Windows.Forms.TextBox();
            this.amazoomButtonSignIn = new AmazoomTrial.Components.AmazoomButton();
            this.amazoomPanelSignIn = new AmazoomTrial.Components.AmazoomPanel();
            this.labelSignUp = new System.Windows.Forms.Label();
            this.msmMain = new MetroFramework.Components.MetroStyleManager(this.components);
            labelUsername = new System.Windows.Forms.Label();
            labelPassword = new System.Windows.Forms.Label();
            labelWelcome = new System.Windows.Forms.Label();
            labeldotca = new System.Windows.Forms.Label();
            this.amazoomPanelSignIn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.msmMain)).BeginInit();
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
            labelWelcome.Location = new System.Drawing.Point(381, 51);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new System.Drawing.Size(203, 46);
            labelWelcome.TabIndex = 5;
            labelWelcome.Text = "amazoom";
            // 
            // labeldotca
            // 
            labeldotca.AutoSize = true;
            labeldotca.BackColor = System.Drawing.Color.White;
            labeldotca.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            labeldotca.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labeldotca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            labeldotca.Location = new System.Drawing.Point(576, 62);
            labeldotca.Margin = new System.Windows.Forms.Padding(0);
            labeldotca.Name = "labeldotca";
            labeldotca.Size = new System.Drawing.Size(50, 30);
            labeldotca.TabIndex = 10;
            labeldotca.Text = ".ca";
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
            this.label1.Location = new System.Drawing.Point(297, 218);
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
            // textBoxSignIn
            // 
            this.textBoxSignIn.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxSignIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.textBoxSignIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            this.textBoxSignIn.Location = new System.Drawing.Point(300, 152);
            this.textBoxSignIn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxSignIn.Name = "textBoxSignIn";
            this.textBoxSignIn.Size = new System.Drawing.Size(135, 46);
            this.textBoxSignIn.TabIndex = 13;
            this.textBoxSignIn.TabStop = false;
            this.textBoxSignIn.Text = "Sign-In";
            // 
            // amazoomButtonSignIn
            // 
            this.amazoomButtonSignIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(189)))), ((int)(((byte)(105)))));
            this.amazoomButtonSignIn.FlatAppearance.BorderSize = 0;
            this.amazoomButtonSignIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.amazoomButtonSignIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amazoomButtonSignIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            this.amazoomButtonSignIn.Location = new System.Drawing.Point(300, 521);
            this.amazoomButtonSignIn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.amazoomButtonSignIn.Name = "amazoomButtonSignIn";
            this.amazoomButtonSignIn.Size = new System.Drawing.Size(400, 51);
            this.amazoomButtonSignIn.TabIndex = 12;
            this.amazoomButtonSignIn.Text = "Sign In";
            this.amazoomButtonSignIn.UseVisualStyleBackColor = false;
            this.amazoomButtonSignIn.Click += new System.EventHandler(this.amazoomButtonSignIn_Click);
            // 
            // amazoomPanelSignIn
            // 
            this.amazoomPanelSignIn.BackColor = System.Drawing.Color.Transparent;
            this.amazoomPanelSignIn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.amazoomPanelSignIn.CausesValidation = false;
            this.amazoomPanelSignIn.Controls.Add(this.labelSignUp);
            this.amazoomPanelSignIn.ForeColor = System.Drawing.Color.Gainsboro;
            this.amazoomPanelSignIn.Location = new System.Drawing.Point(250, 119);
            this.amazoomPanelSignIn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.amazoomPanelSignIn.Name = "amazoomPanelSignIn";
            this.amazoomPanelSignIn.Size = new System.Drawing.Size(500, 550);
            this.amazoomPanelSignIn.TabIndex = 14;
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
            // msmMain
            // 
            this.msmMain.Owner = null;
            this.msmMain.Theme = MetroFramework.MetroThemeStyle.Dark;
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(978, 744);
            this.Controls.Add(this.textBoxSignIn);
            this.Controls.Add(this.amazoomButtonSignIn);
            this.Controls.Add(labeldotca);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labelInvalid);
            this.Controls.Add(this.label1);
            this.Controls.Add(labelWelcome);
            this.Controls.Add(labelPassword);
            this.Controls.Add(labelUsername);
            this.Controls.Add(this.textBoxPassword);
            this.Controls.Add(this.textBoxUsername);
            this.Controls.Add(this.amazoomPanelSignIn);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Login";
            this.Padding = new System.Windows.Forms.Padding(22, 75, 22, 25);
            this.Text = "Login";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Login_FormClosing);
            this.Load += new System.EventHandler(this.Login_Load);
            this.amazoomPanelSignIn.ResumeLayout(false);
            this.amazoomPanelSignIn.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.msmMain)).EndInit();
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
        private Components.AmazoomButton amazoomButtonSignIn;
        private System.Windows.Forms.TextBox textBoxSignIn;
        private Components.AmazoomPanel amazoomPanelSignIn;
        private MetroFramework.Components.MetroStyleManager msmMain;
    }
}

