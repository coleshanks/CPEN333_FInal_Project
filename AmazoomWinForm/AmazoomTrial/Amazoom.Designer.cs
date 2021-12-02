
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
            System.Windows.Forms.PictureBox pictureBoxBanner;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label label2;
            this.labelLogOut = new System.Windows.Forms.Label();
            this.buttonAddtoCart = new System.Windows.Forms.Button();
            this.checkedListBoxItems = new System.Windows.Forms.CheckedListBox();
            this.listBoxSelectedItems = new System.Windows.Forms.ListBox();
            this.labelUsername = new System.Windows.Forms.Label();
            this.buttonRemovefromCart = new System.Windows.Forms.Button();
            this.buttonBuyItems = new System.Windows.Forms.Button();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            pictureBoxBanner = new System.Windows.Forms.PictureBox();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(pictureBoxBanner)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBoxBanner
            // 
            pictureBoxBanner.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            pictureBoxBanner.BackColor = System.Drawing.SystemColors.MenuHighlight;
            pictureBoxBanner.Location = new System.Drawing.Point(0, 0);
            pictureBoxBanner.Margin = new System.Windows.Forms.Padding(0);
            pictureBoxBanner.Name = "pictureBoxBanner";
            pictureBoxBanner.Size = new System.Drawing.Size(870, 48);
            pictureBoxBanner.TabIndex = 4;
            pictureBoxBanner.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = System.Drawing.SystemColors.MenuHighlight;
            label1.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label1.Location = new System.Drawing.Point(2, 9);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(123, 31);
            label1.TabIndex = 6;
            label1.Text = "Amazoom";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label2.Location = new System.Drawing.Point(690, 135);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(81, 25);
            label2.TabIndex = 13;
            label2.Text = "My Cart";
            // 
            // labelLogOut
            // 
            this.labelLogOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelLogOut.AutoSize = true;
            this.labelLogOut.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.labelLogOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelLogOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLogOut.Location = new System.Drawing.Point(799, 18);
            this.labelLogOut.Name = "labelLogOut";
            this.labelLogOut.Size = new System.Drawing.Size(58, 18);
            this.labelLogOut.TabIndex = 5;
            this.labelLogOut.Text = "Log out";
            this.labelLogOut.Click += new System.EventHandler(this.labelLogOut_Click);
            // 
            // buttonAddtoCart
            // 
            this.buttonAddtoCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonAddtoCart.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonAddtoCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAddtoCart.Location = new System.Drawing.Point(330, 132);
            this.buttonAddtoCart.Name = "buttonAddtoCart";
            this.buttonAddtoCart.Size = new System.Drawing.Size(240, 53);
            this.buttonAddtoCart.TabIndex = 7;
            this.buttonAddtoCart.Text = "Add to Cart";
            this.buttonAddtoCart.UseVisualStyleBackColor = true;
            this.buttonAddtoCart.Click += new System.EventHandler(this.buttonAddtoCart_Click);
            // 
            // checkedListBoxItems
            // 
            this.checkedListBoxItems.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.checkedListBoxItems.CheckOnClick = true;
            this.checkedListBoxItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkedListBoxItems.FormattingEnabled = true;
            this.checkedListBoxItems.Location = new System.Drawing.Point(12, 168);
            this.checkedListBoxItems.Name = "checkedListBoxItems";
            this.checkedListBoxItems.Size = new System.Drawing.Size(298, 354);
            this.checkedListBoxItems.TabIndex = 8;
            // 
            // listBoxSelectedItems
            // 
            this.listBoxSelectedItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxSelectedItems.FormattingEnabled = true;
            this.listBoxSelectedItems.ItemHeight = 25;
            this.listBoxSelectedItems.Location = new System.Drawing.Point(588, 168);
            this.listBoxSelectedItems.Name = "listBoxSelectedItems";
            this.listBoxSelectedItems.Size = new System.Drawing.Size(269, 354);
            this.listBoxSelectedItems.TabIndex = 9;
            this.listBoxSelectedItems.SelectedIndexChanged += new System.EventHandler(this.listBoxSelectedItems_SelectedIndexChanged);
            // 
            // labelUsername
            // 
            this.labelUsername.AutoSize = true;
            this.labelUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelUsername.Location = new System.Drawing.Point(12, 67);
            this.labelUsername.Name = "labelUsername";
            this.labelUsername.Size = new System.Drawing.Size(83, 36);
            this.labelUsername.TabIndex = 10;
            this.labelUsername.Text = "Hello";
            // 
            // buttonRemovefromCart
            // 
            this.buttonRemovefromCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonRemovefromCart.Enabled = false;
            this.buttonRemovefromCart.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonRemovefromCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRemovefromCart.Location = new System.Drawing.Point(330, 198);
            this.buttonRemovefromCart.Name = "buttonRemovefromCart";
            this.buttonRemovefromCart.Size = new System.Drawing.Size(240, 53);
            this.buttonRemovefromCart.TabIndex = 11;
            this.buttonRemovefromCart.Text = "Remove from Cart";
            this.buttonRemovefromCart.UseVisualStyleBackColor = true;
            this.buttonRemovefromCart.Click += new System.EventHandler(this.buttonRemovefromCart_Click);
            // 
            // buttonBuyItems
            // 
            this.buttonBuyItems.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBuyItems.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonBuyItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBuyItems.Location = new System.Drawing.Point(330, 265);
            this.buttonBuyItems.Name = "buttonBuyItems";
            this.buttonBuyItems.Size = new System.Drawing.Size(240, 53);
            this.buttonBuyItems.TabIndex = 12;
            this.buttonBuyItems.Text = "Buy Items";
            this.buttonBuyItems.UseVisualStyleBackColor = true;
            this.buttonBuyItems.Click += new System.EventHandler(this.buttonBuyItems_Click);
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxSearch.Location = new System.Drawing.Point(12, 132);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(263, 30);
            this.textBoxSearch.TabIndex = 0;
            this.textBoxSearch.KeyUp += new System.Windows.Forms.KeyEventHandler(this.textBoxSearch_KeyUp);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::AmazoomTrial.Properties.Resources.searchIcon;
            this.pictureBox1.Location = new System.Drawing.Point(275, 132);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(35, 30);
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // Amazoom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(869, 533);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(label2);
            this.Controls.Add(this.textBoxSearch);
            this.Controls.Add(this.buttonBuyItems);
            this.Controls.Add(this.buttonRemovefromCart);
            this.Controls.Add(this.labelUsername);
            this.Controls.Add(this.listBoxSelectedItems);
            this.Controls.Add(this.checkedListBoxItems);
            this.Controls.Add(this.buttonAddtoCart);
            this.Controls.Add(label1);
            this.Controls.Add(this.labelLogOut);
            this.Controls.Add(pictureBoxBanner);
            this.Name = "Amazoom";
            this.Text = "Amazoom";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Amazoom_FormClosing);
            this.Load += new System.EventHandler(this.Amazoom_Load);
            ((System.ComponentModel.ISupportInitialize)(pictureBoxBanner)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label labelLogOut;
        private System.Windows.Forms.Button buttonAddtoCart;
        private System.Windows.Forms.CheckedListBox checkedListBoxItems;
        private System.Windows.Forms.ListBox listBoxSelectedItems;
        private System.Windows.Forms.Label labelUsername;
        private System.Windows.Forms.Button buttonRemovefromCart;
        private System.Windows.Forms.Button buttonBuyItems;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

