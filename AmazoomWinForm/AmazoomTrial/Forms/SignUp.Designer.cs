
namespace AmazoomTrial
{
    partial class SignUp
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
            System.Windows.Forms.Label label3;
            System.Windows.Forms.Label labelWelcome;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label label4;
            System.Windows.Forms.Label label5;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SignUp));
            this.textBoxPassword = new System.Windows.Forms.TextBox();
            this.textBoxUsername = new System.Windows.Forms.TextBox();
            this.textBoxRePassword = new System.Windows.Forms.TextBox();
            this.labelInvalid = new System.Windows.Forms.Label();
            this.labelNoMatch = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.amazoomPanel1 = new AmazoomTrial.Components.AmazoomPanel();
            this.amazoomButtonCancel = new AmazoomTrial.Components.AmazoomButton();
            this.amazoomButtonCreate = new AmazoomTrial.Components.AmazoomButton();
            label3 = new System.Windows.Forms.Label();
            labelWelcome = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            this.amazoomPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = System.Drawing.Color.White;
            label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            label3.Location = new System.Drawing.Point(580, 73);
            label3.Margin = new System.Windows.Forms.Padding(0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(50, 30);
            label3.TabIndex = 16;
            label3.Text = ".ca";
            // 
            // labelWelcome
            // 
            labelWelcome.AutoSize = true;
            labelWelcome.BackColor = System.Drawing.Color.White;
            labelWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            labelWelcome.Location = new System.Drawing.Point(385, 61);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new System.Drawing.Size(203, 46);
            labelWelcome.TabIndex = 15;
            labelWelcome.Text = "amazoom";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = System.Drawing.Color.Transparent;
            label2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            label2.Location = new System.Drawing.Point(45, 106);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(162, 24);
            label2.TabIndex = 19;
            label2.Text = "Enter Username";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = System.Drawing.Color.Transparent;
            label4.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            label4.Location = new System.Drawing.Point(45, 183);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(160, 24);
            label4.TabIndex = 20;
            label4.Text = "Enter Password";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = System.Drawing.Color.Transparent;
            label5.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            label5.Location = new System.Drawing.Point(45, 262);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(190, 24);
            label5.TabIndex = 21;
            label5.Text = "Re-enter Password";
            // 
            // textBoxPassword
            // 
            this.textBoxPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxPassword.Location = new System.Drawing.Point(49, 209);
            this.textBoxPassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxPassword.Name = "textBoxPassword";
            this.textBoxPassword.PasswordChar = '*';
            this.textBoxPassword.Size = new System.Drawing.Size(396, 35);
            this.textBoxPassword.TabIndex = 6;
            this.textBoxPassword.UseSystemPasswordChar = true;
            this.textBoxPassword.TextChanged += new System.EventHandler(this.textbox_TextChanged);
            this.textBoxPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textbox_KeyDown);
            // 
            // textBoxUsername
            // 
            this.textBoxUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxUsername.Location = new System.Drawing.Point(289, 266);
            this.textBoxUsername.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxUsername.Name = "textBoxUsername";
            this.textBoxUsername.Size = new System.Drawing.Size(396, 35);
            this.textBoxUsername.TabIndex = 5;
            this.textBoxUsername.TextChanged += new System.EventHandler(this.textbox_TextChanged);
            this.textBoxUsername.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textbox_KeyDown);
            // 
            // textBoxRePassword
            // 
            this.textBoxRePassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxRePassword.Location = new System.Drawing.Point(49, 288);
            this.textBoxRePassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxRePassword.Name = "textBoxRePassword";
            this.textBoxRePassword.PasswordChar = '*';
            this.textBoxRePassword.Size = new System.Drawing.Size(396, 35);
            this.textBoxRePassword.TabIndex = 10;
            this.textBoxRePassword.UseSystemPasswordChar = true;
            this.textBoxRePassword.TextChanged += new System.EventHandler(this.textbox_TextChanged);
            this.textBoxRePassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textbox_KeyDown);
            // 
            // labelInvalid
            // 
            this.labelInvalid.AutoSize = true;
            this.labelInvalid.ForeColor = System.Drawing.Color.Red;
            this.labelInvalid.Location = new System.Drawing.Point(263, 109);
            this.labelInvalid.Name = "labelInvalid";
            this.labelInvalid.Size = new System.Drawing.Size(182, 20);
            this.labelInvalid.TabIndex = 13;
            this.labelInvalid.Text = "Username already exists";
            this.labelInvalid.Visible = false;
            // 
            // labelNoMatch
            // 
            this.labelNoMatch.AutoSize = true;
            this.labelNoMatch.ForeColor = System.Drawing.Color.Red;
            this.labelNoMatch.Location = new System.Drawing.Point(272, 266);
            this.labelNoMatch.Name = "labelNoMatch";
            this.labelNoMatch.Size = new System.Drawing.Size(173, 20);
            this.labelNoMatch.TabIndex = 14;
            this.labelNoMatch.Text = "Passwords don\'t match";
            this.labelNoMatch.Visible = false;
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.textBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            this.textBox1.Location = new System.Drawing.Point(289, 167);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(287, 46);
            this.textBox1.TabIndex = 17;
            this.textBox1.Text = "Create Account";
            // 
            // amazoomPanel1
            // 
            this.amazoomPanel1.BackColor = System.Drawing.Color.Transparent;
            this.amazoomPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.amazoomPanel1.CausesValidation = false;
            this.amazoomPanel1.Controls.Add(this.amazoomButtonCancel);
            this.amazoomPanel1.Controls.Add(this.amazoomButtonCreate);
            this.amazoomPanel1.Controls.Add(label5);
            this.amazoomPanel1.Controls.Add(label4);
            this.amazoomPanel1.Controls.Add(this.labelNoMatch);
            this.amazoomPanel1.Controls.Add(this.textBoxRePassword);
            this.amazoomPanel1.Controls.Add(this.labelInvalid);
            this.amazoomPanel1.Controls.Add(label2);
            this.amazoomPanel1.Controls.Add(this.textBoxPassword);
            this.amazoomPanel1.ForeColor = System.Drawing.Color.Gainsboro;
            this.amazoomPanel1.Location = new System.Drawing.Point(239, 133);
            this.amazoomPanel1.Name = "amazoomPanel1";
            this.amazoomPanel1.Size = new System.Drawing.Size(500, 550);
            this.amazoomPanel1.TabIndex = 18;
            // 
            // amazoomButtonCancel
            // 
            this.amazoomButtonCancel.BackColor = System.Drawing.Color.LightGray;
            this.amazoomButtonCancel.FlatAppearance.BorderSize = 0;
            this.amazoomButtonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.amazoomButtonCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amazoomButtonCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.amazoomButtonCancel.Location = new System.Drawing.Point(49, 439);
            this.amazoomButtonCancel.Name = "amazoomButtonCancel";
            this.amazoomButtonCancel.Size = new System.Drawing.Size(396, 51);
            this.amazoomButtonCancel.TabIndex = 22;
            this.amazoomButtonCancel.Text = "Cancel";
            this.amazoomButtonCancel.UseVisualStyleBackColor = false;
            this.amazoomButtonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // amazoomButtonCreate
            // 
            this.amazoomButtonCreate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(189)))), ((int)(((byte)(105)))));
            this.amazoomButtonCreate.FlatAppearance.BorderSize = 0;
            this.amazoomButtonCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.amazoomButtonCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amazoomButtonCreate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.amazoomButtonCreate.Location = new System.Drawing.Point(49, 363);
            this.amazoomButtonCreate.Name = "amazoomButtonCreate";
            this.amazoomButtonCreate.Size = new System.Drawing.Size(396, 51);
            this.amazoomButtonCreate.TabIndex = 19;
            this.amazoomButtonCreate.Text = "Create Account";
            this.amazoomButtonCreate.UseVisualStyleBackColor = false;
            this.amazoomButtonCreate.Click += new System.EventHandler(this.buttonCreate_Click);
            // 
            // SignUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(978, 744);
            this.Controls.Add(this.textBoxUsername);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(label3);
            this.Controls.Add(labelWelcome);
            this.Controls.Add(this.amazoomPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "SignUp";
            this.Text = "Amazoom";
            this.amazoomPanel1.ResumeLayout(false);
            this.amazoomPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxPassword;
        private System.Windows.Forms.TextBox textBoxUsername;
        private System.Windows.Forms.TextBox textBoxRePassword;
        private System.Windows.Forms.Label labelInvalid;
        private System.Windows.Forms.Label labelNoMatch;
        private System.Windows.Forms.TextBox textBox1;
        private Components.AmazoomPanel amazoomPanel1;
        private Components.AmazoomButton amazoomButtonCreate;
        private Components.AmazoomButton amazoomButtonCancel;
    }
}