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
    public partial class ABUtilsMiniReportParametersForm : Form
    {
        /// <summary>
        /// Parameters
        /// </summary>
        private object _parameters = null;

        /// <summary>
        /// UserControl loaded
        /// </summary>
        private ABUtilsMiniReportUserControl _userControl = null;

        /// <summary>
        /// Report
        /// </summary>
        private IABUtilsMiniReportRepository _miniReportRepository = null;

        /// <summary>
        /// Constructor
        /// </summary>
        public ABUtilsMiniReportParametersForm()
        {
            InitializeComponent();

            this.DialogResult = DialogResult.Cancel;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="miniReport"></param>
        public ABUtilsMiniReportParametersForm(IABUtilsMiniReportRepository miniReportRepository)
            : this()
        {
            if (miniReportRepository == null)
                throw new ArgumentNullException("miniReport can not be null");
            this._miniReportRepository = miniReportRepository;
            this._userControl = miniReportRepository.GetMiniReportUserControl();
            if (this._userControl == null)
                throw new ArgumentNullException("miniReport can not be null");


            //adjust dimensions
            int usercontrolW = _userControl.Width;
            int usercontrolH = _userControl.Height;
            if (usercontrolW < panel_usercontrol.Width)
                usercontrolW = panel_usercontrol.Width;
            if (usercontrolW < panel_usercontrol.Width)
                usercontrolW = panel_usercontrol.Width;
            this.Width = this.Width + (usercontrolW - panel_usercontrol.Width);
            this.Height = this.Height + (usercontrolH - panel_usercontrol.Height);

            //add control
            panel_usercontrol.Controls.Add(_userControl);
        }

        /// <summary>
        /// Get parameters
        /// </summary>
        /// <returns></returns>
        public object GetParameters()
        {
            return _parameters;
        }

        /// <summary>
        /// Cancel click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        /// <summary>
        /// Continue click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_continue_Click(object sender, EventArgs e)
        {
            bool getparamerrors = false;
            try
            {
                this._parameters = _userControl.GetParameters();
            }
            catch
            {
                new ABUtilsMiniReportFormErrors("Exception happened retriving parameters", true).ShowDialog();
                getparamerrors = true;
            }

            if (!getparamerrors)
            {
                string[] errors = new string[] { };
                if (!_miniReportRepository.ValidateParameters(_parameters, ref errors))
                {
                    string message = String.Join("\r\n", errors);
                    new ABUtilsMiniReportFormErrors(message, true).ShowDialog();

                    this._parameters = null;
                }
                else
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }

        /// <summary>
        /// Loader
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ABUtilsMiniReportParametersForm_Load(object sender, EventArgs e)
        {
            if (_miniReportRepository == null)
                throw new ArgumentNullException("miniReport can not be null");
            if (_userControl == null)
                throw new ArgumentNullException("miniReport can not be null");
        }
    }
}
