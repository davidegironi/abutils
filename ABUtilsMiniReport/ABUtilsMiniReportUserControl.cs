#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Windows.Forms;

namespace AB.Utils.MiniReport
{
    public class ABUtilsMiniReportUserControl : UserControl
    {
        /// <summary>
        /// Get parameters
        /// </summary>
        /// <returns></returns>
        public virtual object GetParameters()
        {
            return null;
        }
    }
}
