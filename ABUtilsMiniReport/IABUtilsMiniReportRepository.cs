#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.ComponentModel;
namespace AB.Utils.MiniReport
{
    public interface IABUtilsMiniReportRepository
    {
        bool ValidateParameters(object parameters, ref string[] errors);
        ABUtilsMiniReportUserControl GetMiniReportUserControl();
        ABUtilsMiniReportReturn Runner(object sender, DoWorkEventArgs e);
    }
}
