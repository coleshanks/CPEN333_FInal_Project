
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
            System.Windows.Forms.Label labeldotca;
            System.Windows.Forms.Label labelWelcome;
            System.Windows.Forms.Label labelEnterUsername;
            System.Windows.Forms.Label labelEnterPassword;
            System.Windows.Forms.Label labelReEnterPassword;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SignUp));
            this.textBoxPassword = new System.Windows.Forms.TextBox();
            this.textBoxUsername = new System.Windows.Forms.TextBox();
            this.textBoxRePassword = new System.Windows.Forms.TextBox();
            this.labelInvalid = new System.Windows.Forms.Label();
            this.labelNoMatch = new System.Windows.Forms.Label();
            this.textBoxCreateAccount = new System.Windows.Forms.TextBox();
            this.amazoomPanelCreateAccount = new AmazoomTrial.Components.AmazoomPanel();
            this.amazoomButtonCancel = new AmazoomTrial.Components.AmazoomButton();
            this.amazoomButtonCreate = new AmazoomTrial.Components.AmazoomButton();
            labeldotca = new System.Windows.Forms.Label();
            labelWelcome = new System.Windows.Forms.Label();
            labelEnterUsername = new System.Windows.Forms.Label();
            labelEnterPassword = new System.Windows.Forms.Label();
            labelReEnterPassword = new System.Windows.Forms.Label();
            this.amazoomPanelCreateAccount.SuspendLayout();
            this.SuspendLayout();
            // 
            // labeldotca
            // 
            labeldotca.AutoSize = true;
            labeldotca.BackColor = System.Drawing.Color.White;
            labeldotca.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            labeldotca.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labeldotca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            labeldotca.Location = new System.Drawing.Point(516, 58);
            labeldotca.Margin = new System.Windows.Forms.Padding(0);
            labeldotca.Name = "labeldotca";
            labeldotca.Size = new System.Drawing.Size(44, 26);
            labeldotca.TabIndex = 16;
            labeldotca.Text = ".ca";
            // 
            // labelWelcome
            // 
            labelWelcome.AutoSize = true;
            labelWelcome.BackColor = System.Drawing.Color.White;
            labelWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            labelWelcome.Location = new System.Drawing.Point(342, 49);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new System.Drawing.Size(173, 39);
            labelWelcome.TabIndex = 15;
            labelWelcome.Text = "amazoom";
            // 
            // labelEnterUsername
            // 
            labelEnterUsername.AutoSize = true;
            labelEnterUsername.BackColor = System.Drawing.Color.Transparent;
            labelEnterUsername.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            labelEnterUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            labelEnterUsername.Location = new System.Drawing.Point(40, 85);
            labelEnterUsername.Name = "labelEnterUsername";
            labelEnterUsername.Size = new System.Drawing.Size(136, 19);
            labelEnterUsername.TabIndex = 19;
            labelEnterUsername.Text = "Enter Username";
            // 
            // labelEnterPassword
            // 
            labelEnterPassword.AutoSize = true;
            labelEnterPassword.BackColor = System.Drawing.Color.Transparent;
            labelEnterPassword.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            labelEnterPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            labelEnterPassword.Location = new System.Drawing.Point(40, 146);
            labelEnterPassword.Name = "labelEnterPassword";
            labelEnterPassword.Size = new System.Drawing.Size(135, 19);
            labelEnterPassword.TabIndex = 20;
            labelEnterPassword.Text = "Enter Password";
            // 
            // labelReEnterPassword
            // 
            labelReEnterPassword.AutoSize = true;
            labelReEnterPassword.BackColor = System.Drawing.Color.Transparent;
            labelReEnterPassword.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            labelReEnterPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            labelReEnterPassword.Location = new System.Drawing.Point(40, 210);
            labelReEnterPassword.Name = "labelReEnterPassword";
            labelReEnterPassword.Size = new System.Drawing.Size(160, 19);
            labelReEnterPassword.TabIndex = 21;
            labelReEnterPassword.Text = "Re-enter Password";
            // 
            // textBoxPassword
            // 
            this.textBoxPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxPassword.Location = new System.Drawing.Point(44, 167);
            this.textBoxPassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxPassword.Name = "textBoxPassword";
            this.textBoxPassword.PasswordChar = '*';
            this.textBoxPassword.Size = new System.Drawing.Size(352, 30);
            this.textBoxPassword.TabIndex = 6;
            this.textBoxPassword.UseSystemPasswordChar = true;
            this.textBoxPassword.TextChanged += new System.EventHandler(this.textbox_TextChanged);
            this.textBoxPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textbox_KeyDown);
            // 
            // textBoxUsername
            // 
            this.textBoxUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxUsername.Location = new System.Drawing.Point(257, 213);
            this.textBoxUsername.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxUsername.Name = "textBoxUsername";
            this.textBoxUsername.Size = new System.Drawing.Size(352, 30);
            this.textBoxUsername.TabIndex = 5;
            this.textBoxUsername.TextChanged += new System.EventHandler(this.textbox_TextChanged);
            this.textBoxUsername.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textbox_KeyDown);
            // 
            // textBoxRePassword
            // 
            this.textBoxRePassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxRePassword.Location = new System.Drawing.Point(44, 230);
            this.textBoxRePassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxRePassword.Name = "textBoxRePassword";
            this.textBoxRePassword.PasswordChar = '*';
            this.textBoxRePassword.Size = new System.Drawing.Size(352, 30);
            this.textBoxRePassword.TabIndex = 10;
            this.textBoxRePassword.UseSystemPasswordChar = true;
            this.textBoxRePassword.TextChanged += new System.EventHandler(this.textbox_TextChanged);
            this.textBoxRePassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textbox_KeyDown);
            // 
            // labelInvalid
            // 
            this.labelInvalid.AutoSize = true;
            this.labelInvalid.ForeColor = System.Drawing.Color.Red;
            this.labelInvalid.Location = new System.Drawing.Point(234, 87);
            this.labelInvalid.Name = "labelInvalid";
            this.labelInvalid.Size = new System.Drawing.Size(163, 17);
            this.labelInvalid.TabIndex = 13;
            this.labelInvalid.Text = "Username already exists";
            this.labelInvalid.Visible = false;
            // 
            // labelNoMatch
            // 
            this.labelNoMatch.AutoSize = true;
            this.labelNoMatch.ForeColor = System.Drawing.Color.Red;
            this.labelNoMatch.Location = new System.Drawing.Point(242, 213);
            this.labelNoMatch.Name = "labelNoMatch";
            this.labelNoMatch.Size = new System.Drawing.Size(153, 17);
            this.labelNoMatch.TabIndex = 14;
            this.labelNoMatch.Text = "Passwords don\'t match";
            this.labelNoMatch.Visible = false;
            // 
            // textBoxCreateAccount
            // 
            this.textBoxCreateAccount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxCreateAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.textBoxCreateAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            this.textBoxCreateAccount.Location = new System.Drawing.Point(257, 134);
            this.textBoxCreateAccount.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxCreateAccount.Name = "textBoxCreateAccount";
            this.textBoxCreateAccount.Size = new System.Drawing.Size(255, 38);
            this.textBoxCreateAccount.TabIndex = 17;
            this.textBoxCreateAccount.TabStop = false;
            this.textBoxCreateAccount.Text = "Create Account";
            // 
            // amazoomPanelCreateAccount
            // 
            this.amazoomPanelCreateAccount.BackColor = System.Drawing.Color.Transparent;
            this.amazoomPanelCreateAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.amazoomPanelCreateAccount.CausesValidation = false;
            this.amazoomPanelCreateAccount.Controls.Add(this.amazoomButtonCancel);
            this.amazoomPanelCreateAccount.Controls.Add(this.amazoomButtonCreate);
            this.amazoomPanelCreateAccount.Controls.Add(labelReEnterPassword);
            this.amazoomPanelCreateAccount.Controls.Add(labelEnterPassword);
            this.amazoomPanelCreateAccount.Controls.Add(this.labelNoMatch);
            this.amazoomPanelCreateAccount.Controls.Add(this.textBoxRePassword);
            this.amazoomPanelCreateAccount.Controls.Add(this.labelInvalid);
            this.amazoomPanelCreateAccount.Controls.Add(labelEnterUsername);
            this.amazoomPanelCreateAccount.Controls.Add(this.textBoxPassword);
            this.amazoomPanelCreateAccount.ForeColor = System.Drawing.Color.Gainsboro;
            this.amazoomPanelCreateAccount.Location = new System.Drawing.Point(212, 106);
            this.amazoomPanelCreateAccount.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.amazoomPanelCreateAccount.Name = "amazoomPanelCreateAccount";
            this.amazoomPanelCreateAccount.Size = new System.Drawing.Size(445, 440);
            this.amazoomPanelCreateAccount.TabIndex = 18;
            // 
            // amazoomButtonCancel
            // 
            this.amazoomButtonCancel.BackColor = System.Drawing.Color.LightGray;
            this.amazoomButtonCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.amazoomButtonCancel.FlatAppearance.BorderSize = 0;
            this.amazoomButtonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.amazoomButtonCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amazoomButtonCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.amazoomButtonCancel.Location = new System.Drawing.Point(44, 351);
            this.amazoomButtonCancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.amazoomButtonCancel.Name = "amazoomButtonCancel";
            this.amazoomButtonCancel.Size = new System.Drawing.Size(352, 41);
            this.amazoomButtonCancel.TabIndex = 22;
            this.amazoomButtonCancel.Text = "Cancel";
            this.amazoomButtonCancel.UseVisualStyleBackColor = false;
            this.amazoomButtonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // amazoomButtonCreate
            // 
            this.amazoomButtonCreate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(189)))), ((int)(((byte)(105)))));
            this.amazoomButtonCreate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.amazoomButtonCreate.FlatAppearance.BorderSize = 0;
            this.amazoomButtonCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.amazoomButtonCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amazoomButtonCreate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.amazoomButtonCreate.Location = new System.Drawing.Point(44, 290);
            this.amazoomButtonCreate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.amazoomButtonCreate.Name = "amazoomButtonCreate";
            this.amazoomButtonCreate.Size = new System.Drawing.Size(352, 41);
            this.amazoomButtonCreate.TabIndex = 19;
            this.amazoomButtonCreate.Text = "Create Account";
            this.amazoomButtonCreate.UseVisualStyleBackColor = false;
            this.amazoomButtonCreate.Click += new System.EventHandler(this.buttonCreate_Click);
            // 
            // SignUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(869, 595);
            this.Controls.Add(this.textBoxUsername);
            this.Controls.Add(this.textBoxCreateAccount);
            this.Controls.Add(labeldotca);
            this.Controls.Add(labelWelcome);
            this.Controls.Add(this.amazoomPanelCreateAccount);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "SignUp";
            this.Text = "Amazoom";
            this.amazoomPanelCreateAccount.ResumeLayout(false);
            this.amazoomPanelCreateAccount.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxPassword;
        private System.Windows.Forms.TextBox textBoxUsername;
        private System.Windows.Forms.TextBox textBoxRePassword;
        private System.Windows.Forms.Label labelInvalid;
        private System.Windows.Forms.Label labelNoMatch;
        private System.Windows.Forms.TextBox textBoxCreateAccount;
        private Components.AmazoomPanel amazoomPanelCreateAccount;
        private Components.AmazoomButton amazoomButtonCreate;
        private Components.AmazoomButton amazoomButtonCancel;
    }
}