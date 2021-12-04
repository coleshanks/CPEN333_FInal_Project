
namespace AmazoomTrial
{
    partial class WarehouseCreation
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
            this.buttonCreate = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.textBoxxDim = new System.Windows.Forms.TextBox();
            this.textBoxyDim = new System.Windows.Forms.TextBox();
            this.labelInvalidNumber = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label1.Location = new System.Drawing.Point(14, 35);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(254, 32);
            label1.TabIndex = 4;
            label1.Text = "Enter x Dimension:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label2.Location = new System.Drawing.Point(14, 92);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(254, 32);
            label2.TabIndex = 5;
            label2.Text = "Enter y Dimension:";
            // 
            // buttonCreate
            // 
            this.buttonCreate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonCreate.Enabled = false;
            this.buttonCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCreate.Location = new System.Drawing.Point(33, 194);
            this.buttonCreate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonCreate.Name = "buttonCreate";
            this.buttonCreate.Size = new System.Drawing.Size(119, 61);
            this.buttonCreate.TabIndex = 2;
            this.buttonCreate.Text = "Create";
            this.buttonCreate.UseVisualStyleBackColor = true;
            this.buttonCreate.Click += new System.EventHandler(this.buttonCreate_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCancel.Location = new System.Drawing.Point(182, 194);
            this.buttonCancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(119, 61);
            this.buttonCancel.TabIndex = 3;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // textBoxxDim
            // 
            this.textBoxxDim.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxxDim.Location = new System.Drawing.Point(253, 31);
            this.textBoxxDim.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxxDim.Name = "textBoxxDim";
            this.textBoxxDim.Size = new System.Drawing.Size(61, 39);
            this.textBoxxDim.TabIndex = 0;
            this.textBoxxDim.KeyUp += new System.Windows.Forms.KeyEventHandler(this.textBox_KeyUp);
            // 
            // textBoxyDim
            // 
            this.textBoxyDim.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxyDim.Location = new System.Drawing.Point(253, 89);
            this.textBoxyDim.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxyDim.Name = "textBoxyDim";
            this.textBoxyDim.Size = new System.Drawing.Size(61, 39);
            this.textBoxyDim.TabIndex = 1;
            this.textBoxyDim.KeyUp += new System.Windows.Forms.KeyEventHandler(this.textBox_KeyUp);
            // 
            // labelInvalidNumber
            // 
            this.labelInvalidNumber.AutoSize = true;
            this.labelInvalidNumber.ForeColor = System.Drawing.Color.Red;
            this.labelInvalidNumber.Location = new System.Drawing.Point(54, 150);
            this.labelInvalidNumber.Name = "labelInvalidNumber";
            this.labelInvalidNumber.Size = new System.Drawing.Size(224, 20);
            this.labelInvalidNumber.TabIndex = 6;
            this.labelInvalidNumber.Text = "Value has to be greater than 3";
            this.labelInvalidNumber.Visible = false;
            // 
            // WarehouseCreation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(333, 284);
            this.Controls.Add(this.labelInvalidNumber);
            this.Controls.Add(this.textBoxyDim);
            this.Controls.Add(this.textBoxxDim);
            this.Controls.Add(label2);
            this.Controls.Add(label1);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonCreate);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "WarehouseCreation";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonCreate;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.TextBox textBoxxDim;
        private System.Windows.Forms.TextBox textBoxyDim;
        private System.Windows.Forms.Label labelInvalidNumber;
    }
}