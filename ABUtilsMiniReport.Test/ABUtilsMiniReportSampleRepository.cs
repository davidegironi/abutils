using System;
using System.ComponentModel;
using System.Linq;
using System.Threading;

namespace AB.Utils.MiniReport.Test
{
    public class ABUtilsMiniReportSampleRepository : IABUtilsMiniReportRepository
    {
        public struct Parameters
        {
            public string param1;
            public int param2;

            public Parameters(string param1, int param2)
            {
                this.param1 = param1;
                this.param2 = param2;
            }
        }

        public ABUtilsMiniReportSampleRepository()
        { }

        public bool ValidateParameters(object parameters, ref string[] errors)
        {
            bool ret = true;

            errors = new string[] { };

            if (String.IsNullOrEmpty(((Parameters)parameters).param1))
            {
                ret = false;
                errors = errors.Concat(new string[] { "param1 can not be empty." }).ToArray();
            }
            if (((Parameters)parameters).param2 <= 0)
            {
                ret = false;
                errors = errors.Concat(new string[] { "param1 must be greater than 0." }).ToArray();
            }

            return ret;
        }

        public ABUtilsMiniReportUserControl GetMiniReportUserControl()
        {
            return new ABUtilsMiniReportSampleParameters();
        }

        public ABUtilsMiniReportReturn Runner(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            Parameters p = new Parameters();
            object parameters = null;

            try
            {
                parameters = e.Argument;
                p = (Parameters)e.Argument;
            }
            catch
            {
                return new ABUtilsMiniReportReturn()
                {
                    exitStatus = ABUtilsMiniReportReturn.ExitStatus.Error,
                    errors = new string[] { "Parameters can not be parsed" },
                    messages = new string[] { },
                    retDatatable = null,
                    retFilename = null,
                    retText = null
                };
            }

            if (parameters != null)
            {
                string[] errors = new string[] { };
                if (!ValidateParameters(parameters, ref errors))
                {
                    return new ABUtilsMiniReportReturn()
                    {
                        exitStatus = ABUtilsMiniReportReturn.ExitStatus.Error,
                        errors = new string[] { "Parameters can not be validated" },
                        messages = new string[] { },
                        retDatatable = null,
                        retFilename = null,
                        retText = null
                    };
                }
            }

            for (int i = 0; i < 5; i++)
            {
                Thread.Sleep(p.param2);
                Console.WriteLine("Working... " + i.ToString());

                if ((worker.CancellationPending == true))
                {
                    e.Cancel = true;
                    break;
                }
            }

            if (!e.Cancel)
            {
                return new ABUtilsMiniReportReturn()
                {
                    exitStatus = ABUtilsMiniReportReturn.ExitStatus.OK,
                    errors = new string[] { },
                    messages = new string[] { "all ok" },
                    retDatatable = null,
                    retFilename = null,
                    retText = "sample text"
                };
            }
            else
            {
                return new ABUtilsMiniReportReturn()
                {
                    exitStatus = ABUtilsMiniReportReturn.ExitStatus.Cancel,
                    errors = new string[] { },
                    messages = new string[] { "task cancelled" },
                    retDatatable = null,
                    retFilename = null,
                    retText = null
                };
            }
        }
    }
}
