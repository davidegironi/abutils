namespace AB.Utils.MiniReport.Test
{
    partial class ABUtilsMiniReportSampleParameters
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.param1Label = new System.Windows.Forms.Label();
            this.param1TextBox = new System.Windows.Forms.TextBox();
            this.param2TextBox = new System.Windows.Forms.TextBox();
            this.param2Label = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // param1Label
            // 
            this.param1Label.AutoSize = true;
            this.param1Label.Location = new System.Drawing.Point(3, 6);
            this.param1Label.Name = "param1Label";
            this.param1Label.Size = new System.Drawing.Size(42, 13);
            this.param1Label.TabIndex = 0;
            this.param1Label.Text = "param1";
            // 
            // param1TextBox
            // 
            this.param1TextBox.Location = new System.Drawing.Point(68, 3);
            this.param1TextBox.Name = "param1TextBox";
            this.param1TextBox.Size = new System.Drawing.Size(100, 20);
            this.param1TextBox.TabIndex = 1;
            // 
            // param2TextBox
            // 
            this.param2TextBox.Location = new System.Drawing.Point(68, 29);
            this.param2TextBox.Name = "param2TextBox";
            this.param2TextBox.Size = new System.Drawing.Size(100, 20);
            this.param2TextBox.TabIndex = 2;
            // 
            // param2Label
            // 
            this.param2Label.AutoSize = true;
            this.param2Label.Location = new System.Drawing.Point(3, 32);
            this.param2Label.Name = "param2Label";
            this.param2Label.Size = new System.Drawing.Size(42, 13);
            this.param2Label.TabIndex = 3;
            this.param2Label.Text = "param2";
            // 
            // ABUtilsMiniReportSampleParameters
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.param2Label);
            this.Controls.Add(this.param2TextBox);
            this.Controls.Add(this.param1TextBox);
            this.Controls.Add(this.param1Label);
            this.Name = "ABUtilsMiniReportSampleParameters";
            this.Size = new System.Drawing.Size(244, 65);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label param1Label;
        private System.Windows.Forms.TextBox param1TextBox;
        private System.Windows.Forms.TextBox param2TextBox;
        private System.Windows.Forms.Label param2Label;
    }
}
