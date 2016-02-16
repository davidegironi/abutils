#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Data;

namespace AB.Utils.MiniReport
{
    public class ABUtilsMiniReportReturn
    {
        /// <summary>
        /// Exit status codes
        /// </summary>
        public enum ExitStatus { OK, Error, Cancel };

        /// <summary>
        /// Exit statu
        /// </summary>
        public ExitStatus exitStatus = ExitStatus.Error;

        /// <summary>
        /// Return errors
        /// </summary>
        public string[] errors = new string[] { };

        /// <summary>
        /// Return messages
        /// </summary>
        public string[] messages = new string[] { };

        /// <summary>
        /// Return text
        /// </summary>
        public string retText = null;

        /// <summary>
        /// Return datatable
        /// </summary>
        public DataTable retDatatable = null;

        /// <summary>
        /// Return filename
        /// </summary>
        public string retFilename = null;
    }
}
