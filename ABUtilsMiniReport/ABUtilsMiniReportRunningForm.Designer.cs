namespace AB.Utils.MiniReport
{
    partial class ABUtilsMiniReportRunningForm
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
            this.panel_usercontrol = new System.Windows.Forms.Panel();
            this.runningLabel1 = new System.Windows.Forms.Label();
            this.mainProgressBar = new System.Windows.Forms.ProgressBar();
            this.panel_buttons = new System.Windows.Forms.Panel();
            this.abortLabel = new System.Windows.Forms.Label();
            this.button_abort = new System.Windows.Forms.Button();
            this.panel_usercontrol.SuspendLayout();
            this.panel_buttons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_usercontrol
            // 
            this.panel_usercontrol.AutoScroll = true;
            this.panel_usercontrol.Controls.Add(this.runningLabel1);
            this.panel_usercontrol.Controls.Add(this.mainProgressBar);
            this.panel_usercontrol.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_usercontrol.Location = new System.Drawing.Point(0, 0);
            this.panel_usercontrol.Name = "panel_usercontrol";
            this.panel_usercontrol.Size = new System.Drawing.Size(284, 93);
            this.panel_usercontrol.TabIndex = 0;
            // 
            // runningLabel1
            // 
            this.runningLabel1.Location = new System.Drawing.Point(12, 20);
            this.runningLabel1.Name = "runningLabel1";
            this.runningLabel1.Size = new System.Drawing.Size(260, 17);
            this.runningLabel1.TabIndex = 1;
            this.runningLabel1.Text = "Your report is running, it may take a while...";
            this.runningLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // mainProgressBar
            // 
            this.mainProgressBar.Location = new System.Drawing.Point(12, 44);
            this.mainProgressBar.Name = "mainProgressBar";
            this.mainProgressBar.Size = new System.Drawing.Size(260, 23);
            this.mainProgressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.mainProgressBar.TabIndex = 0;
            // 
            // panel_buttons
            // 
            this.panel_buttons.Controls.Add(this.abortLabel);
            this.panel_buttons.Controls.Add(this.button_abort);
            this.panel_buttons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel_buttons.Location = new System.Drawing.Point(0, 93);
            this.panel_buttons.Name = "panel_buttons";
            this.panel_buttons.Size = new System.Drawing.Size(284, 38);
            this.panel_buttons.TabIndex = 1;
            // 
            // abortLabel
            // 
            this.abortLabel.AutoSize = true;
            this.abortLabel.Location = new System.Drawing.Point(12, 12);
            this.abortLabel.Name = "abortLabel";
            this.abortLabel.Size = new System.Drawing.Size(147, 13);
            this.abortLabel.TabIndex = 2;
            this.abortLabel.Text = "Press abort to stop execution.";
            // 
            // button_abort
            // 
            this.button_abort.Location = new System.Drawing.Point(198, 7);
            this.button_abort.Name = "button_abort";
            this.button_abort.Size = new System.Drawing.Size(75, 23);
            this.button_abort.TabIndex = 1;
            this.button_abort.Text = "Abort";
            this.button_abort.UseVisualStyleBackColor = true;
            this.button_abort.Click += new System.EventHandler(this.button_abort_Click);
            // 
            // ABUtilsMiniReportRunningForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 131);
            this.Controls.Add(this.panel_usercontrol);
            this.Controls.Add(this.panel_buttons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(300, 170);
            this.Name = "ABUtilsMiniReportRunningForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Running";
            this.Load += new System.EventHandler(this.ABUtilsMiniReportRunningForm_Load);
            this.panel_usercontrol.ResumeLayout(false);
            this.panel_buttons.ResumeLayout(false);
            this.panel_buttons.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_usercontrol;
        private System.Windows.Forms.Panel panel_buttons;
        private System.Windows.Forms.Button button_abort;
        private System.Windows.Forms.Label runningLabel1;
        private System.Windows.Forms.ProgressBar mainProgressBar;
        private System.Windows.Forms.Label abortLabel;
    }
}