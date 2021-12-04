
namespace AmazoomTrial
{
    partial class Manager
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
            this.buttonCreateWarehouse = new System.Windows.Forms.Button();
            this.buttonStockItems = new System.Windows.Forms.Button();
            this.labelLogOut = new System.Windows.Forms.Label();
            this.buttonViewItemCount = new System.Windows.Forms.Button();
            this.buttonViewInventory = new System.Windows.Forms.Button();
            this.buttonSendTruck = new System.Windows.Forms.Button();
            pictureBoxBanner = new System.Windows.Forms.PictureBox();
            label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(pictureBoxBanner)).BeginInit();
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
            pictureBoxBanner.Size = new System.Drawing.Size(639, 48);
            pictureBoxBanner.TabIndex = 0;
            pictureBoxBanner.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = System.Drawing.SystemColors.MenuHighlight;
            label1.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label1.Location = new System.Drawing.Point(3, 9);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(123, 31);
            label1.TabIndex = 1;
            label1.Text = "Amazoom";
            // 
            // buttonCreateWarehouse
            // 
            this.buttonCreateWarehouse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonCreateWarehouse.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonCreateWarehouse.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCreateWarehouse.Location = new System.Drawing.Point(194, 79);
            this.buttonCreateWarehouse.Name = "buttonCreateWarehouse";
            this.buttonCreateWarehouse.Size = new System.Drawing.Size(240, 53);
            this.buttonCreateWarehouse.TabIndex = 2;
            this.buttonCreateWarehouse.Text = "Create Warehouse";
            this.buttonCreateWarehouse.UseVisualStyleBackColor = true;
            this.buttonCreateWarehouse.Click += new System.EventHandler(this.buttonCreateWarehouse_Click);
            // 
            // buttonStockItems
            // 
            this.buttonStockItems.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonStockItems.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonStockItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonStockItems.Location = new System.Drawing.Point(194, 147);
            this.buttonStockItems.Name = "buttonStockItems";
            this.buttonStockItems.Size = new System.Drawing.Size(240, 53);
            this.buttonStockItems.TabIndex = 3;
            this.buttonStockItems.Text = "Restock Items";
            this.buttonStockItems.UseVisualStyleBackColor = true;
            this.buttonStockItems.Click += new System.EventHandler(this.buttonStockItems_Click);
            // 
            // labelLogOut
            // 
            this.labelLogOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelLogOut.AutoSize = true;
            this.labelLogOut.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.labelLogOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelLogOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLogOut.Location = new System.Drawing.Point(570, 17);
            this.labelLogOut.Name = "labelLogOut";
            this.labelLogOut.Size = new System.Drawing.Size(58, 18);
            this.labelLogOut.TabIndex = 4;
            this.labelLogOut.Text = "Log out";
            this.labelLogOut.Click += new System.EventHandler(this.labelLogOut_Click);
            // 
            // buttonViewItemCount
            // 
            this.buttonViewItemCount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonViewItemCount.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonViewItemCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonViewItemCount.Location = new System.Drawing.Point(194, 216);
            this.buttonViewItemCount.Name = "buttonViewItemCount";
            this.buttonViewItemCount.Size = new System.Drawing.Size(240, 53);
            this.buttonViewItemCount.TabIndex = 5;
            this.buttonViewItemCount.Text = "View Item Count";
            this.buttonViewItemCount.UseVisualStyleBackColor = true;
            this.buttonViewItemCount.Click += new System.EventHandler(this.buttonViewItemCount_Click);
            // 
            // buttonViewInventory
            // 
            this.buttonViewInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonViewInventory.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonViewInventory.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonViewInventory.Location = new System.Drawing.Point(194, 284);
            this.buttonViewInventory.Name = "buttonViewInventory";
            this.buttonViewInventory.Size = new System.Drawing.Size(240, 53);
            this.buttonViewInventory.TabIndex = 6;
            this.buttonViewInventory.Text = "View All Inventory";
            this.buttonViewInventory.UseVisualStyleBackColor = true;
            this.buttonViewInventory.Click += new System.EventHandler(this.buttonViewInventory_Click);
            // 
            // buttonSendTruck
            // 
            this.buttonSendTruck.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSendTruck.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonSendTruck.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSendTruck.Location = new System.Drawing.Point(194, 352);
            this.buttonSendTruck.Name = "buttonSendTruck";
            this.buttonSendTruck.Size = new System.Drawing.Size(240, 53);
            this.buttonSendTruck.TabIndex = 7;
            this.buttonSendTruck.Text = "Send Delivery Truck";
            this.buttonSendTruck.UseVisualStyleBackColor = true;
            this.buttonSendTruck.Click += new System.EventHandler(this.buttonSendTruck_Click);
            // 
            // Manager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 431);
            this.Controls.Add(this.buttonSendTruck);
            this.Controls.Add(this.buttonViewInventory);
            this.Controls.Add(this.buttonViewItemCount);
            this.Controls.Add(this.labelLogOut);
            this.Controls.Add(this.buttonStockItems);
            this.Controls.Add(this.buttonCreateWarehouse);
            this.Controls.Add(label1);
            this.Controls.Add(pictureBoxBanner);
            this.Name = "Manager";
            this.Text = "Amazoom Manager";
            ((System.ComponentModel.ISupportInitialize)(pictureBoxBanner)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonCreateWarehouse;
        private System.Windows.Forms.Button buttonStockItems;
        private System.Windows.Forms.Label labelLogOut;
        private System.Windows.Forms.Button buttonViewItemCount;
        private System.Windows.Forms.Button buttonViewInventory;
        private System.Windows.Forms.Button buttonSendTruck;
    }
}