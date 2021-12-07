
namespace AmazoomTrial
{
    partial class ViewItemCount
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewItemCount));
            this.comboBoxItems = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.labelNumberInStock = new System.Windows.Forms.Label();
            this.amazoomButtonCancel = new AmazoomTrial.Components.AmazoomButton();
            this.amazoomButtonCheckStock = new AmazoomTrial.Components.AmazoomButton();
            this.SuspendLayout();
            // 
            // comboBoxItems
            // 
            this.comboBoxItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxItems.FormattingEnabled = true;
            this.comboBoxItems.Location = new System.Drawing.Point(20, 67);
            this.comboBoxItems.Name = "comboBoxItems";
            this.comboBoxItems.Size = new System.Drawing.Size(296, 33);
            this.comboBoxItems.TabIndex = 0;
            this.comboBoxItems.SelectedIndexChanged += new System.EventHandler(this.comboBoxItems_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(16, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(246, 24);
            this.label1.TabIndex = 1;
            this.label1.Text = "Select item from the options:";
            // 
            // labelNumberInStock
            // 
            this.labelNumberInStock.AutoSize = true;
            this.labelNumberInStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNumberInStock.Location = new System.Drawing.Point(16, 117);
            this.labelNumberInStock.Name = "labelNumberInStock";
            this.labelNumberInStock.Size = new System.Drawing.Size(155, 24);
            this.labelNumberInStock.TabIndex = 6;
            this.labelNumberInStock.Text = "Number in Stock:";
            this.labelNumberInStock.Visible = false;
            // 
            // amazoomButtonCancel
            // 
            this.amazoomButtonCancel.BackColor = System.Drawing.Color.LightGray;
            this.amazoomButtonCancel.FlatAppearance.BorderSize = 0;
            this.amazoomButtonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.amazoomButtonCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amazoomButtonCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            this.amazoomButtonCancel.Location = new System.Drawing.Point(87, 209);
            this.amazoomButtonCancel.Name = "amazoomButtonCancel";
            this.amazoomButtonCancel.Size = new System.Drawing.Size(175, 40);
            this.amazoomButtonCancel.TabIndex = 8;
            this.amazoomButtonCancel.Text = "Cancel";
            this.amazoomButtonCancel.UseVisualStyleBackColor = false;
            this.amazoomButtonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // amazoomButtonCheckStock
            // 
            this.amazoomButtonCheckStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(153)))), ((int)(((byte)(0)))));
            this.amazoomButtonCheckStock.Enabled = false;
            this.amazoomButtonCheckStock.FlatAppearance.BorderSize = 0;
            this.amazoomButtonCheckStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.amazoomButtonCheckStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amazoomButtonCheckStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            this.amazoomButtonCheckStock.Location = new System.Drawing.Point(87, 163);
            this.amazoomButtonCheckStock.Name = "amazoomButtonCheckStock";
            this.amazoomButtonCheckStock.Size = new System.Drawing.Size(175, 40);
            this.amazoomButtonCheckStock.TabIndex = 7;
            this.amazoomButtonCheckStock.Text = "Check Stock";
            this.amazoomButtonCheckStock.UseVisualStyleBackColor = false;
            this.amazoomButtonCheckStock.Click += new System.EventHandler(this.buttonCheckStock_Click);
            // 
            // ViewItemCount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(340, 266);
            this.Controls.Add(this.amazoomButtonCancel);
            this.Controls.Add(this.amazoomButtonCheckStock);
            this.Controls.Add(this.labelNumberInStock);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxItems);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ViewItemCount";
            this.Text = "ItemCount";
            this.Load += new System.EventHandler(this.ViewItemCount_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxItems;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelNumberInStock;
        private Components.AmazoomButton amazoomButtonCheckStock;
        private Components.AmazoomButton amazoomButtonCancel;
    }
}