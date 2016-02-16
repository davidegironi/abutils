
using System;

namespace AB.Utils.MiniReport.Test
{
    public partial class ABUtilsMiniReportSampleParameters : ABUtilsMiniReportUserControl
    {
        public ABUtilsMiniReportSampleParameters()
        {
            InitializeComponent();
        }

        public override object GetParameters()
        {
            return new ABUtilsMiniReportSampleRepository.Parameters(param1TextBox.Text, Convert.ToInt32(param2TextBox.Text));
        }
    }
}
