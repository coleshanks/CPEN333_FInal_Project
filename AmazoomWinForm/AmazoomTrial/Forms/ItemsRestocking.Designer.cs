
namespace AmazoomTrial.Forms
{
    partial class ItemsRestocking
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ItemsRestocking));
            this.labelRestockMessage = new System.Windows.Forms.Label();
            this.progressBarRestocking = new System.Windows.Forms.ProgressBar();
            this.SuspendLayout();
            // 
            // labelRestockMessage
            // 
            this.labelRestockMessage.AutoSize = true;
            this.labelRestockMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F);
            this.labelRestockMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            this.labelRestockMessage.Location = new System.Drawing.Point(38, 33);
            this.labelRestockMessage.Name = "labelRestockMessage";
            this.labelRestockMessage.Size = new System.Drawing.Size(167, 24);
            this.labelRestockMessage.TabIndex = 29;
            this.labelRestockMessage.Text = "Restocking items...";
            this.labelRestockMessage.TabIndexChanged += new System.EventHandler(this.labelRestockMessage_TabIndexChanged);
            // 
            // progressBarRestocking
            // 
            this.progressBarRestocking.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(135)))), ((int)(((byte)(0)))));
            this.progressBarRestocking.Location = new System.Drawing.Point(42, 80);
            this.progressBarRestocking.MarqueeAnimationSpeed = 50;
            this.progressBarRestocking.Name = "progressBarRestocking";
            this.progressBarRestocking.Size = new System.Drawing.Size(421, 24);
            this.progressBarRestocking.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBarRestocking.TabIndex = 0;
            this.progressBarRestocking.EnabledChanged += new System.EventHandler(this.progressBarRestocking_EnabledChanged);
            // 
            // ItemsRestocking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(513, 135);
            this.Controls.Add(this.labelRestockMessage);
            this.Controls.Add(this.progressBarRestocking);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ItemsRestocking";
            this.Text = "ItemsRestocking";
            this.Load += new System.EventHandler(this.ItemsRestocking_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ProgressBar progressBarRestocking;
        private System.Windows.Forms.Label labelRestockMessage;
    }
}