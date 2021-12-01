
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
            this.comboBoxItems = new System.Windows.Forms.ComboBox();
            this.buttonCheckStock = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.labelNumberInStock = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // comboBoxItems
            // 
            this.comboBoxItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxItems.FormattingEnabled = true;
            this.comboBoxItems.Location = new System.Drawing.Point(20, 67);
            this.comboBoxItems.Name = "comboBoxItems";
            this.comboBoxItems.Size = new System.Drawing.Size(296, 33);
            this.comboBoxItems.TabIndex = 0;
            this.comboBoxItems.SelectedIndexChanged += new System.EventHandler(this.comboBoxItems_SelectedIndexChanged);
            // 
            // buttonCheckStock
            // 
            this.buttonCheckStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCheckStock.Location = new System.Drawing.Point(87, 163);
            this.buttonCheckStock.Name = "buttonCheckStock";
            this.buttonCheckStock.Size = new System.Drawing.Size(175, 46);
            this.buttonCheckStock.TabIndex = 4;
            this.buttonCheckStock.Text = "Check Stock";
            this.buttonCheckStock.UseVisualStyleBackColor = true;
            this.buttonCheckStock.Click += new System.EventHandler(this.buttonCheckStock_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCancel.Location = new System.Drawing.Point(87, 220);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(175, 46);
            this.buttonCancel.TabIndex = 5;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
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
            // ViewItemCount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(340, 278);
            this.Controls.Add(this.labelNumberInStock);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonCheckStock);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxItems);
            this.Name = "ViewItemCount";
            this.Text = "Amazoom";
            this.Load += new System.EventHandler(this.ViewItemCount_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxItems;
        private System.Windows.Forms.Button buttonCheckStock;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelNumberInStock;
    }
}