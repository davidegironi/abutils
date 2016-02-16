#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Windows.Forms;

namespace AB.Utils.MiniReport
{
    public partial class ABUtilsMiniReportRunningForm : Form
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public ABUtilsMiniReportRunningForm()
        {
            InitializeComponent();

            this.DialogResult = DialogResult.Cancel;
        }

        /// <summary>
        /// Cancel click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_abort_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Abort;
            this.Close();
        }

        /// <summary>
        /// Loader
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ABUtilsMiniReportRunningForm_Load(object sender, EventArgs e)
        { }
    }
}
