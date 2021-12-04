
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
            System.Windows.Forms.Label labelAmazoom;
            System.Windows.Forms.Label labelCart;
            System.Windows.Forms.Label labeldotca;
            System.Windows.Forms.PictureBox pictureBoxBanner;
            System.Windows.Forms.Label labelDollar;
            System.Windows.Forms.Label labelTotal;
            System.Windows.Forms.Label labelItem;
            System.Windows.Forms.Label labelPrice;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Amazoom));
            this.labelLogOut = new System.Windows.Forms.Label();
            this.labelUsername = new System.Windows.Forms.Label();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.pictureBoxSearchIcon = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.amazoomPanelListBox = new AmazoomTrial.Components.AmazoomPanel();
            this.listBoxPrice = new System.Windows.Forms.ListBox();
            this.labelAmount = new System.Windows.Forms.Label();
            this.listBoxSelectedItems = new System.Windows.Forms.ListBox();
            this.buttonBuyItems = new AmazoomTrial.Components.AmazoomButton();
            this.buttonRemovefromCart = new AmazoomTrial.Components.AmazoomButton();
            this.buttonAddtoCart = new AmazoomTrial.Components.AmazoomButton();
            this.amazoomPanelCheckedListBox = new AmazoomTrial.Components.AmazoomPanel();
            this.checkedListBoxItems = new AmazoomTrial.Components.AmazoomCheckedListBox();
            this.amazoomButtonAvailability = new AmazoomTrial.Components.AmazoomButton();
            labelAmazoom = new System.Windows.Forms.Label();
            labelCart = new System.Windows.Forms.Label();
            labeldotca = new System.Windows.Forms.Label();
            pictureBoxBanner = new System.Windows.Forms.PictureBox();
            labelDollar = new System.Windows.Forms.Label();
            labelTotal = new System.Windows.Forms.Label();
            labelItem = new System.Windows.Forms.Label();
            labelPrice = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(pictureBoxBanner)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSearchIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.amazoomPanelListBox.SuspendLayout();
            this.amazoomPanelCheckedListBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelAmazoom
            // 
            labelAmazoom.AutoSize = true;
            labelAmazoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            labelAmazoom.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelAmazoom.ForeColor = System.Drawing.Color.White;
            labelAmazoom.Location = new System.Drawing.Point(13, 11);
            labelAmazoom.Name = "labelAmazoom";
            labelAmazoom.Size = new System.Drawing.Size(125, 29);
            labelAmazoom.TabIndex = 6;
            labelAmazoom.Text = "amazoom";
            // 
            // labelCart
            // 
            labelCart.AutoSize = true;
            labelCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            labelCart.Location = new System.Drawing.Point(564, 74);
            labelCart.Name = "labelCart";
            labelCart.Size = new System.Drawing.Size(94, 29);
            labelCart.TabIndex = 13;
            labelCart.Text = "My Cart";
            // 
            // labeldotca
            // 
            labeldotca.AutoSize = true;
            labeldotca.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            labeldotca.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labeldotca.ForeColor = System.Drawing.Color.White;
            labeldotca.Location = new System.Drawing.Point(137, 14);
            labeldotca.Name = "labeldotca";
            labeldotca.Size = new System.Drawing.Size(38, 25);
            labeldotca.TabIndex = 15;
            labeldotca.Text = ".ca";
            // 
            // pictureBoxBanner
            // 
            pictureBoxBanner.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            pictureBoxBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            pictureBoxBanner.Location = new System.Drawing.Point(0, 0);
            pictureBoxBanner.Margin = new System.Windows.Forms.Padding(0);
            pictureBoxBanner.Name = "pictureBoxBanner";
            pictureBoxBanner.Size = new System.Drawing.Size(934, 49);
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
            this.labelLogOut.Location = new System.Drawing.Point(852, 17);
            this.labelLogOut.Name = "labelLogOut";
            this.labelLogOut.Size = new System.Drawing.Size(65, 20);
            this.labelLogOut.TabIndex = 5;
            this.labelLogOut.Text = "Log out";
            this.labelLogOut.Click += new System.EventHandler(this.labelLogOut_Click);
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
            // textBoxSearch
            // 
            this.textBoxSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxSearch.Location = new System.Drawing.Point(12, 110);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(263, 30);
            this.textBoxSearch.TabIndex = 0;
            this.textBoxSearch.KeyUp += new System.Windows.Forms.KeyEventHandler(this.textBoxSearch_KeyUp);
            // 
            // pictureBoxSearchIcon
            // 
            this.pictureBoxSearchIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(0)))));
            this.pictureBoxSearchIcon.Image = global::AmazoomTrial.Properties.Resources.search_interface_symbol__1_;
            this.pictureBoxSearchIcon.Location = new System.Drawing.Point(282, 114);
            this.pictureBoxSearchIcon.Name = "pictureBoxSearchIcon";
            this.pictureBoxSearchIcon.Size = new System.Drawing.Size(21, 23);
            this.pictureBoxSearchIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxSearchIcon.TabIndex = 14;
            this.pictureBoxSearchIcon.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(0)))));
            this.pictureBox2.Location = new System.Drawing.Point(272, 110);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(38, 30);
            this.pictureBox2.TabIndex = 16;
            this.pictureBox2.TabStop = false;
            // 
            // amazoomPanelListBox
            // 
            this.amazoomPanelListBox.BackColor = System.Drawing.Color.White;
            this.amazoomPanelListBox.Controls.Add(labelPrice);
            this.amazoomPanelListBox.Controls.Add(labelItem);
            this.amazoomPanelListBox.Controls.Add(this.listBoxPrice);
            this.amazoomPanelListBox.Controls.Add(this.labelAmount);
            this.amazoomPanelListBox.Controls.Add(labelDollar);
            this.amazoomPanelListBox.Controls.Add(labelTotal);
            this.amazoomPanelListBox.Controls.Add(this.listBoxSelectedItems);
            this.amazoomPanelListBox.ForeColor = System.Drawing.Color.White;
            this.amazoomPanelListBox.Location = new System.Drawing.Point(559, 110);
            this.amazoomPanelListBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.amazoomPanelListBox.Name = "amazoomPanelListBox";
            this.amazoomPanelListBox.Size = new System.Drawing.Size(358, 447);
            this.amazoomPanelListBox.TabIndex = 18;
            // 
            // listBoxPrice
            // 
            this.listBoxPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listBoxPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxPrice.FormattingEnabled = true;
            this.listBoxPrice.ItemHeight = 25;
            this.listBoxPrice.Location = new System.Drawing.Point(271, 38);
            this.listBoxPrice.Name = "listBoxPrice";
            this.listBoxPrice.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.listBoxPrice.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.listBoxPrice.Size = new System.Drawing.Size(79, 350);
            this.listBoxPrice.TabIndex = 22;
            this.listBoxPrice.TabStop = false;
            // 
            // labelAmount
            // 
            this.labelAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.labelAmount.ForeColor = System.Drawing.Color.Black;
            this.labelAmount.Location = new System.Drawing.Point(256, 404);
            this.labelAmount.Name = "labelAmount";
            this.labelAmount.Size = new System.Drawing.Size(99, 29);
            this.labelAmount.TabIndex = 21;
            this.labelAmount.Text = "0.00";
            this.labelAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelDollar
            // 
            labelDollar.AutoSize = true;
            labelDollar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            labelDollar.ForeColor = System.Drawing.Color.Black;
            labelDollar.Location = new System.Drawing.Point(239, 404);
            labelDollar.Name = "labelDollar";
            labelDollar.Size = new System.Drawing.Size(26, 29);
            labelDollar.TabIndex = 20;
            labelDollar.Text = "$";
            // 
            // labelTotal
            // 
            labelTotal.AutoSize = true;
            labelTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            labelTotal.ForeColor = System.Drawing.Color.Black;
            labelTotal.Location = new System.Drawing.Point(24, 404);
            labelTotal.Name = "labelTotal";
            labelTotal.Size = new System.Drawing.Size(74, 29);
            labelTotal.TabIndex = 19;
            labelTotal.Text = "Total:";
            // 
            // listBoxSelectedItems
            // 
            this.listBoxSelectedItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listBoxSelectedItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxSelectedItems.FormattingEnabled = true;
            this.listBoxSelectedItems.ItemHeight = 25;
            this.listBoxSelectedItems.Location = new System.Drawing.Point(10, 38);
            this.listBoxSelectedItems.Name = "listBoxSelectedItems";
            this.listBoxSelectedItems.Size = new System.Drawing.Size(255, 350);
            this.listBoxSelectedItems.TabIndex = 9;
            this.listBoxSelectedItems.SelectedIndexChanged += new System.EventHandler(this.listBoxSelectedItems_SelectedIndexChanged);
            // 
            // buttonBuyItems
            // 
            this.buttonBuyItems.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(0)))));
            this.buttonBuyItems.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBuyItems.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBuyItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonBuyItems.ForeColor = System.Drawing.Color.Black;
            this.buttonBuyItems.Location = new System.Drawing.Point(337, 187);
            this.buttonBuyItems.Name = "buttonBuyItems";
            this.buttonBuyItems.Size = new System.Drawing.Size(197, 53);
            this.buttonBuyItems.TabIndex = 12;
            this.buttonBuyItems.Text = "Buy Items";
            this.buttonBuyItems.UseVisualStyleBackColor = false;
            this.buttonBuyItems.Click += new System.EventHandler(this.buttonBuyItems_Click);
            // 
            // buttonRemovefromCart
            // 
            this.buttonRemovefromCart.BackColor = System.Drawing.SystemColors.ControlDark;
            this.buttonRemovefromCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonRemovefromCart.Enabled = false;
            this.buttonRemovefromCart.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonRemovefromCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonRemovefromCart.ForeColor = System.Drawing.Color.Black;
            this.buttonRemovefromCart.Location = new System.Drawing.Point(337, 346);
            this.buttonRemovefromCart.Name = "buttonRemovefromCart";
            this.buttonRemovefromCart.Size = new System.Drawing.Size(197, 53);
            this.buttonRemovefromCart.TabIndex = 11;
            this.buttonRemovefromCart.Text = "Remove from Cart";
            this.buttonRemovefromCart.UseVisualStyleBackColor = false;
            this.buttonRemovefromCart.Click += new System.EventHandler(this.buttonRemovefromCart_Click);
            // 
            // buttonAddtoCart
            // 
            this.buttonAddtoCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(227)))), ((int)(((byte)(60)))));
            this.buttonAddtoCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonAddtoCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAddtoCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonAddtoCart.ForeColor = System.Drawing.Color.Black;
            this.buttonAddtoCart.Location = new System.Drawing.Point(337, 110);
            this.buttonAddtoCart.Name = "buttonAddtoCart";
            this.buttonAddtoCart.Size = new System.Drawing.Size(197, 53);
            this.buttonAddtoCart.TabIndex = 7;
            this.buttonAddtoCart.Text = "Add to Cart";
            this.buttonAddtoCart.UseVisualStyleBackColor = false;
            this.buttonAddtoCart.Click += new System.EventHandler(this.buttonAddtoCart_Click);
            // 
            // amazoomPanelCheckedListBox
            // 
            this.amazoomPanelCheckedListBox.BackColor = System.Drawing.Color.White;
            this.amazoomPanelCheckedListBox.Controls.Add(this.checkedListBoxItems);
            this.amazoomPanelCheckedListBox.ForeColor = System.Drawing.Color.White;
            this.amazoomPanelCheckedListBox.Location = new System.Drawing.Point(12, 144);
            this.amazoomPanelCheckedListBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.amazoomPanelCheckedListBox.Name = "amazoomPanelCheckedListBox";
            this.amazoomPanelCheckedListBox.Size = new System.Drawing.Size(298, 413);
            this.amazoomPanelCheckedListBox.TabIndex = 17;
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
            this.checkedListBoxItems.Location = new System.Drawing.Point(6, 19);
            this.checkedListBoxItems.Name = "checkedListBoxItems";
            this.checkedListBoxItems.Size = new System.Drawing.Size(283, 375);
            this.checkedListBoxItems.TabIndex = 8;
            // 
            // labelItem
            // 
            labelItem.AutoSize = true;
            labelItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelItem.ForeColor = System.Drawing.Color.Black;
            labelItem.Location = new System.Drawing.Point(5, 10);
            labelItem.Name = "labelItem";
            labelItem.Size = new System.Drawing.Size(64, 25);
            labelItem.TabIndex = 23;
            labelItem.Text = "Items";
            // 
            // labelPrice
            // 
            labelPrice.AutoSize = true;
            labelPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelPrice.ForeColor = System.Drawing.Color.Black;
            labelPrice.Location = new System.Drawing.Point(291, 10);
            labelPrice.Name = "labelPrice";
            labelPrice.Size = new System.Drawing.Size(61, 25);
            labelPrice.TabIndex = 24;
            labelPrice.Text = "Price";
            // 
            // amazoomButtonAvailability
            // 
            this.amazoomButtonAvailability.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(0)))));
            this.amazoomButtonAvailability.Cursor = System.Windows.Forms.Cursors.Hand;
            this.amazoomButtonAvailability.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.amazoomButtonAvailability.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.amazoomButtonAvailability.ForeColor = System.Drawing.Color.Black;
            this.amazoomButtonAvailability.Location = new System.Drawing.Point(337, 265);
            this.amazoomButtonAvailability.Name = "amazoomButtonAvailability";
            this.amazoomButtonAvailability.Size = new System.Drawing.Size(197, 59);
            this.amazoomButtonAvailability.TabIndex = 19;
            this.amazoomButtonAvailability.Text = "Check Item Availability";
            this.amazoomButtonAvailability.UseVisualStyleBackColor = false;
            this.amazoomButtonAvailability.Click += new System.EventHandler(this.amazoomButtonAvailability_Click);
            // 
            // Amazoom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(933, 564);
            this.Controls.Add(this.amazoomButtonAvailability);
            this.Controls.Add(this.amazoomPanelListBox);
            this.Controls.Add(labeldotca);
            this.Controls.Add(this.pictureBoxSearchIcon);
            this.Controls.Add(labelCart);
            this.Controls.Add(this.textBoxSearch);
            this.Controls.Add(this.buttonBuyItems);
            this.Controls.Add(this.buttonRemovefromCart);
            this.Controls.Add(this.labelUsername);
            this.Controls.Add(this.buttonAddtoCart);
            this.Controls.Add(labelAmazoom);
            this.Controls.Add(this.labelLogOut);
            this.Controls.Add(pictureBoxBanner);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.amazoomPanelCheckedListBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Amazoom";
            this.Text = "Amazoom";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Amazoom_FormClosing);
            this.Load += new System.EventHandler(this.Amazoom_Load);
            ((System.ComponentModel.ISupportInitialize)(pictureBoxBanner)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSearchIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.amazoomPanelListBox.ResumeLayout(false);
            this.amazoomPanelListBox.PerformLayout();
            this.amazoomPanelCheckedListBox.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label labelLogOut;
        private System.Windows.Forms.ListBox listBoxSelectedItems;
        private System.Windows.Forms.Label labelUsername;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.PictureBox pictureBoxSearchIcon;
        private Components.AmazoomButton buttonAddtoCart;
        private Components.AmazoomCheckedListBox checkedListBoxItems;
        private Components.AmazoomButton buttonRemovefromCart;
        private Components.AmazoomButton buttonBuyItems;
        private System.Windows.Forms.PictureBox pictureBox2;
        private Components.AmazoomPanel amazoomPanelCheckedListBox;
        private Components.AmazoomPanel amazoomPanelListBox;
        private System.Windows.Forms.ListBox listBoxPrice;
        private System.Windows.Forms.Label labelAmount;
        private Components.AmazoomButton amazoomButtonAvailability;
    }
}

