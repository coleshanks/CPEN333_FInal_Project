
namespace AmazoomTrial
{
    partial class Amazoom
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
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label label3;
            System.Windows.Forms.PictureBox pictureBoxBanner;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Amazoom));
            this.labelLogOut = new System.Windows.Forms.Label();
            this.buttonAddtoCart = new AmazoomTrial.Components.AmazoomButton();
            this.checkedListBoxItems = new AmazoomTrial.Components.AmazoomCheckedListBox();
            this.listBoxSelectedItems = new System.Windows.Forms.ListBox();
            this.labelUsername = new System.Windows.Forms.Label();
            this.buttonRemovefromCart = new AmazoomTrial.Components.AmazoomButton();
            this.buttonBuyItems = new AmazoomTrial.Components.AmazoomButton();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.amazoomPanel1 = new AmazoomTrial.Components.AmazoomPanel();
            this.amazoomPanel2 = new AmazoomTrial.Components.AmazoomPanel();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            pictureBoxBanner = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(pictureBoxBanner)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.amazoomPanel1.SuspendLayout();
            this.amazoomPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label1.ForeColor = System.Drawing.Color.White;
            label1.Location = new System.Drawing.Point(15, 14);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(146, 32);
            label1.TabIndex = 6;
            label1.Text = "amazoom";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            label2.Location = new System.Drawing.Point(634, 92);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(112, 32);
            label2.TabIndex = 13;
            label2.Text = "My Cart";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label3.ForeColor = System.Drawing.Color.White;
            label3.Location = new System.Drawing.Point(154, 17);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(44, 29);
            label3.TabIndex = 15;
            label3.Text = ".ca";
            // 
            // pictureBoxBanner
            // 
            pictureBoxBanner.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            pictureBoxBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            pictureBoxBanner.Location = new System.Drawing.Point(0, 0);
            pictureBoxBanner.Margin = new System.Windows.Forms.Padding(0);
            pictureBoxBanner.Name = "pictureBoxBanner";
            pictureBoxBanner.Size = new System.Drawing.Size(979, 61);
            pictureBoxBanner.TabIndex = 4;
            pictureBoxBanner.TabStop = false;
            // 
            // labelLogOut
            // 
            this.labelLogOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelLogOut.AutoSize = true;
            this.labelLogOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            this.labelLogOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelLogOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLogOut.ForeColor = System.Drawing.Color.White;
            this.labelLogOut.Location = new System.Drawing.Point(887, 21);
            this.labelLogOut.Name = "labelLogOut";
            this.labelLogOut.Size = new System.Drawing.Size(77, 25);
            this.labelLogOut.TabIndex = 5;
            this.labelLogOut.Text = "Log out";
            this.labelLogOut.Click += new System.EventHandler(this.labelLogOut_Click);
            // 
            // buttonAddtoCart
            // 
            this.buttonAddtoCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(227)))), ((int)(((byte)(60)))));
            this.buttonAddtoCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonAddtoCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAddtoCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonAddtoCart.ForeColor = System.Drawing.Color.Black;
            this.buttonAddtoCart.Location = new System.Drawing.Point(379, 138);
            this.buttonAddtoCart.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonAddtoCart.Name = "buttonAddtoCart";
            this.buttonAddtoCart.Size = new System.Drawing.Size(222, 66);
            this.buttonAddtoCart.TabIndex = 7;
            this.buttonAddtoCart.Text = "Add to Cart";
            this.buttonAddtoCart.UseVisualStyleBackColor = false;
            this.buttonAddtoCart.Click += new System.EventHandler(this.buttonAddtoCart_Click);
            // 
            // checkedListBoxItems
            // 
            this.checkedListBoxItems.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.checkedListBoxItems.BackColor = System.Drawing.Color.White;
            this.checkedListBoxItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.checkedListBoxItems.CheckOnClick = true;
            this.checkedListBoxItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkedListBoxItems.ForeColor = System.Drawing.Color.Black;
            this.checkedListBoxItems.FormattingEnabled = true;
            this.checkedListBoxItems.Location = new System.Drawing.Point(7, 24);
            this.checkedListBoxItems.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.checkedListBoxItems.Name = "checkedListBoxItems";
            this.checkedListBoxItems.Size = new System.Drawing.Size(318, 416);
            this.checkedListBoxItems.TabIndex = 8;
            // 
            // listBoxSelectedItems
            // 
            this.listBoxSelectedItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listBoxSelectedItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxSelectedItems.FormattingEnabled = true;
            this.listBoxSelectedItems.ItemHeight = 29;
            this.listBoxSelectedItems.Location = new System.Drawing.Point(11, 16);
            this.listBoxSelectedItems.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.listBoxSelectedItems.Name = "listBoxSelectedItems";
            this.listBoxSelectedItems.Size = new System.Drawing.Size(315, 464);
            this.listBoxSelectedItems.TabIndex = 9;
            this.listBoxSelectedItems.SelectedIndexChanged += new System.EventHandler(this.listBoxSelectedItems_SelectedIndexChanged);
            // 
            // labelUsername
            // 
            this.labelUsername.AutoSize = true;
            this.labelUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelUsername.Location = new System.Drawing.Point(14, 84);
            this.labelUsername.Name = "labelUsername";
            this.labelUsername.Size = new System.Drawing.Size(99, 40);
            this.labelUsername.TabIndex = 10;
            this.labelUsername.Text = "Hello";
            // 
            // buttonRemovefromCart
            // 
            this.buttonRemovefromCart.BackColor = System.Drawing.SystemColors.ControlDark;
            this.buttonRemovefromCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonRemovefromCart.Enabled = false;
            this.buttonRemovefromCart.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonRemovefromCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonRemovefromCart.ForeColor = System.Drawing.Color.Black;
            this.buttonRemovefromCart.Location = new System.Drawing.Point(379, 329);
            this.buttonRemovefromCart.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonRemovefromCart.Name = "buttonRemovefromCart";
            this.buttonRemovefromCart.Size = new System.Drawing.Size(222, 66);
            this.buttonRemovefromCart.TabIndex = 11;
            this.buttonRemovefromCart.Text = "Remove from Cart";
            this.buttonRemovefromCart.UseVisualStyleBackColor = false;
            this.buttonRemovefromCart.Click += new System.EventHandler(this.buttonRemovefromCart_Click);
            // 
            // buttonBuyItems
            // 
            this.buttonBuyItems.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(0)))));
            this.buttonBuyItems.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBuyItems.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBuyItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonBuyItems.ForeColor = System.Drawing.Color.Black;
            this.buttonBuyItems.Location = new System.Drawing.Point(379, 236);
            this.buttonBuyItems.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonBuyItems.Name = "buttonBuyItems";
            this.buttonBuyItems.Size = new System.Drawing.Size(222, 66);
            this.buttonBuyItems.TabIndex = 12;
            this.buttonBuyItems.Text = "Buy Items";
            this.buttonBuyItems.UseVisualStyleBackColor = false;
            this.buttonBuyItems.Click += new System.EventHandler(this.buttonBuyItems_Click);
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxSearch.Location = new System.Drawing.Point(14, 138);
            this.textBoxSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(295, 35);
            this.textBoxSearch.TabIndex = 0;
            this.textBoxSearch.KeyUp += new System.Windows.Forms.KeyEventHandler(this.textBoxSearch_KeyUp);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(0)))));
            this.pictureBox1.Image = global::AmazoomTrial.Properties.Resources.search_interface_symbol__1_;
            this.pictureBox1.Location = new System.Drawing.Point(319, 145);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(20, 20);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(0)))));
            this.pictureBox2.Location = new System.Drawing.Point(306, 138);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(43, 35);
            this.pictureBox2.TabIndex = 16;
            this.pictureBox2.TabStop = false;
            // 
            // amazoomPanel1
            // 
            this.amazoomPanel1.BackColor = System.Drawing.Color.White;
            this.amazoomPanel1.Controls.Add(this.checkedListBoxItems);
            this.amazoomPanel1.ForeColor = System.Drawing.Color.White;
            this.amazoomPanel1.Location = new System.Drawing.Point(14, 180);
            this.amazoomPanel1.Name = "amazoomPanel1";
            this.amazoomPanel1.Size = new System.Drawing.Size(335, 459);
            this.amazoomPanel1.TabIndex = 17;
            // 
            // amazoomPanel2
            // 
            this.amazoomPanel2.BackColor = System.Drawing.Color.White;
            this.amazoomPanel2.Controls.Add(this.listBoxSelectedItems);
            this.amazoomPanel2.ForeColor = System.Drawing.Color.White;
            this.amazoomPanel2.Location = new System.Drawing.Point(629, 138);
            this.amazoomPanel2.Name = "amazoomPanel2";
            this.amazoomPanel2.Size = new System.Drawing.Size(335, 501);
            this.amazoomPanel2.TabIndex = 18;
            // 
            // Amazoom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(978, 666);
            this.Controls.Add(this.amazoomPanel2);
            this.Controls.Add(label3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(label2);
            this.Controls.Add(this.textBoxSearch);
            this.Controls.Add(this.buttonBuyItems);
            this.Controls.Add(this.buttonRemovefromCart);
            this.Controls.Add(this.labelUsername);
            this.Controls.Add(this.buttonAddtoCart);
            this.Controls.Add(label1);
            this.Controls.Add(this.labelLogOut);
            this.Controls.Add(pictureBoxBanner);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.amazoomPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Amazoom";
            this.Text = "Amazoom";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Amazoom_FormClosing);
            this.Load += new System.EventHandler(this.Amazoom_Load);
            ((System.ComponentModel.ISupportInitialize)(pictureBoxBanner)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.amazoomPanel1.ResumeLayout(false);
            this.amazoomPanel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label labelLogOut;
        private System.Windows.Forms.ListBox listBoxSelectedItems;
        private System.Windows.Forms.Label labelUsername;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Components.AmazoomButton buttonAddtoCart;
        private Components.AmazoomCheckedListBox checkedListBoxItems;
        private Components.AmazoomButton buttonRemovefromCart;
        private Components.AmazoomButton buttonBuyItems;
        private System.Windows.Forms.PictureBox pictureBox2;
        private Components.AmazoomPanel amazoomPanel1;
        private Components.AmazoomPanel amazoomPanel2;
    }
}

