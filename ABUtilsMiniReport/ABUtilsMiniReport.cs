#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;

namespace AB.Utils.MiniReport
{
    public class ABUtilsMiniReport
    {
        /// <summary>
        /// Mini report repository
        /// </summary>
        private IABUtilsMiniReportRepository _miniReportRepository = null;

        /// <summary>
        /// Job runner
        /// </summary>
        private AbortableBackgroundWorker _worker = null;

        /// <summary>
        /// Running Form
        /// </summary>
        private ABUtilsMiniReportRunningForm _miniReportRunningForm = null;

        /// <summary>
        /// Return value for Run
        /// </summary>
        private ABUtilsMiniReportReturn _miniReportReturn = null;

        /// <summary>
        /// Show alert messages on running completed
        /// </summary>
        private bool _showAlertMessagesOnRunningComplete = true;

        /// <summary>
        /// Check if is UI show
        /// </summary>
        private bool _isUI = false;

        /// <summary>
        /// Set the abort mode
        /// </summary>
        private bool _forceAbortMode = false;

        /// <summary>
        /// Default force abort
        /// </summary>
        private const bool DefaultForceAbortMode = true;

        /// <summary>
        /// Force abort timeout before call the force abourt method
        /// </summary>
        public static int ForceAbortCancelTimeoutSeconds = 5;

        /// <summary>
        /// Abortable background worker
        /// </summary>
        public class AbortableBackgroundWorker : BackgroundWorker
        {
            /// <summary>
            /// Worker thread
            /// </summary>
            private Thread _workerThread;

            /// <summary>
            /// Main OnDoWork
            /// </summary>
            /// <param name="e"></param>
            protected override void OnDoWork(DoWorkEventArgs e)
            {
                _workerThread = Thread.CurrentThread;
                try
                {
                    base.OnDoWork(e);
                }
                catch (ThreadAbortException)
                {
                    e.Cancel = true;
#if NETFRAMEWORK
                    Thread.ResetAbort();
#endif
                }
            }

            /// <summary>
            /// Abort the therad
            /// </summary>
            public void Abort()
            {
                if (_workerThread != null)
                {
#if NETFRAMEWORK
                    _workerThread.Abort();
#endif
                    _workerThread = null;
                }
            }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="miniReportRepository"></param>
        public ABUtilsMiniReport(IABUtilsMiniReportRepository miniReportRepository, bool forceAbortMode)
        {
            this._miniReportRepository = miniReportRepository;
            this._forceAbortMode = forceAbortMode;
            OnRun += ABUtilsMiniReport_OnRun;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="miniReportRepository"></param>
        public ABUtilsMiniReport(IABUtilsMiniReportRepository miniReportRepository)
            : this(miniReportRepository, DefaultForceAbortMode)
        { }

        /// <summary>
        /// Event raised after an Run completed
        /// </summary>
        public event EventHandler<ABUtilsMiniReportReturnEventArgs> OnRun;

        /// <summary>
        /// EventArgs for OnRun Method
        /// </summary>
        public class ABUtilsMiniReportReturnEventArgs : EventArgs
        {
            public ABUtilsMiniReportReturn miniReportReturn;
        }

        /// <summary>
        /// Run the report
        /// </summary>
        /// <param name="parameters"></param>
        /// <param name="runasync"></param>
        private void Run(object parameters, bool runasync)
        {
            if (_miniReportRepository != null)
            {
                _isUI = false;
                string[] errors = new string[] { };
                if (_miniReportRepository.ValidateParameters(parameters, ref errors))
                {
                    //is cancelled
                    bool iscancelled = false;

                    //set running form
                    if (_miniReportRunningForm != null)
                    {
                        _miniReportRunningForm.Close();
                        _miniReportRunningForm = null;
                    }

                    //event waiter
                    AutoResetEvent doneEvent = new AutoResetEvent(false);

                    //set the worker
                    _worker = new AbortableBackgroundWorker();
                    _worker.DoWork += new DoWorkEventHandler(
                        delegate (object sender, DoWorkEventArgs e)
                        {
                            ABUtilsMiniReportReturn miniReportReturn = null;
                            try
                            {
                                if (!e.Cancel)
                                {
                                    miniReportReturn = _miniReportRepository.Runner(sender, e);
                                }
                                if (OnRun != null)
                                {
                                    OnRun(this, new ABUtilsMiniReportReturnEventArgs()
                                    {
                                        miniReportReturn = miniReportReturn
                                    });
                                }
                            }
                            catch (Exception ex)
                            {
                                if (!_worker.CancellationPending)
                                {
                                    if (OnRun != null)
                                    {
                                        OnRun(this, new ABUtilsMiniReportReturnEventArgs()
                                        {
                                            miniReportReturn = new ABUtilsMiniReportReturn()
                                            {
                                                exitStatus = ABUtilsMiniReportReturn.ExitStatus.Error,
                                                errors = new string[] {
                                                    "MESSAGE        : " + ex.Message + Environment.NewLine +
                                                    "SOURCE         : " + ex.Source + Environment.NewLine +
                                                    "TARGETSITE     : " + ex.TargetSite + Environment.NewLine +
                                                    "STACKTRACE     : " + Environment.NewLine + ex.StackTrace.ToString()
                                                },
                                                messages = new string[] { },
                                                retText = null,
                                                retDatatable = null,
                                                retFilename = null
                                            }
                                        });
                                    }
                                }
                            }
                            finally
                            {
                                if (!runasync)
                                {
                                    doneEvent.Set();
                                }
                                else
                                {
                                    if (iscancelled)
                                    {
                                        if (OnRun != null)
                                        {
                                            OnRun(this, new ABUtilsMiniReportReturnEventArgs()
                                            {
                                                miniReportReturn = new ABUtilsMiniReportReturn()
                                                {
                                                    exitStatus = ABUtilsMiniReportReturn.ExitStatus.Cancel,
                                                    errors = new string[] { },
                                                    messages = new string[] { },
                                                    retText = null,
                                                    retDatatable = null,
                                                    retFilename = null
                                                }
                                            });
                                        }
                                    }
                                }
                                iscancelled = e.Cancel;
                            }
                        });
                    _worker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(Worker_RunWorkerCompleted);
                    _worker.WorkerSupportsCancellation = true;

                    //run the worker
                    _worker.RunWorkerAsync(parameters);

                    if (!runasync)
                    {
                        //wait for the worker to stop
                        doneEvent.WaitOne();
                    }
                }
                else
                {
                    if (OnRun != null)
                    {
                        OnRun(this, new ABUtilsMiniReportReturnEventArgs()
                        {
                            miniReportReturn = new ABUtilsMiniReportReturn()
                            {
                                exitStatus = ABUtilsMiniReportReturn.ExitStatus.Error,
                                errors = errors,
                                messages = new string[] { },
                                retText = null,
                                retDatatable = null,
                                retFilename = null
                            }
                        });
                    }
                }
            }
        }

        /// <summary>
        /// Run async
        /// </summary>
        /// <param name="parameters"></param>
        public void RunAsync(object parameters)
        {
            if (OnRun == null)
            {
                throw new ArgumentNullException("OnRun event handler must be attached.");
            }
            Run(parameters, true);
        }

        /// <summary>
        /// Run sync
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public ABUtilsMiniReportReturn Run(object parameters)
        {
            _miniReportReturn = null;
            Run(parameters, false);
            return _miniReportReturn;
        }

        /// <summary>
        /// Private OnRun event handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ABUtilsMiniReport_OnRun(object sender, ABUtilsMiniReport.ABUtilsMiniReportReturnEventArgs e)
        {
            _miniReportReturn = e.miniReportReturn;
        }

        /// <summary>
        /// Stop the reports running
        /// </summary>
        /// <param name="isaborted"></param>
        public void StopRun(ref bool iscancelled, ref bool isaborted)
        {
            isaborted = false;
            if (_worker != null)
            {
                if (_forceAbortMode)
                {
                    _worker.CancelAsync();
                    TimeSpan maxDuration = TimeSpan.FromSeconds(ForceAbortCancelTimeoutSeconds);
                    Stopwatch sw = Stopwatch.StartNew();
                    while (sw.Elapsed < maxDuration && (!iscancelled && _isUI || _worker.IsBusy))
                        Thread.Sleep(100);
                    if (_isUI)
                    {
                        if (!iscancelled)
                        {
                            isaborted = true;
                            _worker.Abort();
                        }
                    }
                    else
                    {
                        if (_worker.IsBusy)
                        {
                            isaborted = true;
                            _worker.Abort();

                            if (OnRun != null)
                            {
                                OnRun(this, new ABUtilsMiniReportReturnEventArgs()
                                {
                                    miniReportReturn = new ABUtilsMiniReportReturn()
                                    {
                                        exitStatus = ABUtilsMiniReportReturn.ExitStatus.Cancel,
                                        errors = new string[] { },
                                        messages = new string[] { },
                                        retText = null,
                                        retDatatable = null,
                                        retFilename = null
                                    }
                                });
                            }
                        }
                    }
                }
                else
                    _worker.CancelAsync();
            }
        }

        /// <summary>
        /// Stop the reports running
        /// </summary>
        public void StopRun()
        {
            bool iscancelled = false;
            bool isaborted = false;
            StopRun(ref iscancelled, ref isaborted);
        }

        /// <summary>
        /// Run the report using UI
        /// </summary>
        /// <returns></returns>
        public ABUtilsMiniReportReturn RunUI()
        {
            ABUtilsMiniReportReturn ret = null;
            if (_miniReportRepository != null)
            {
                _isUI = true;

                //is cancelled
                bool iscancelled = false;

                //get parameters
                object parameters = null;
                ABUtilsMiniReportUserControl miniReportUserControl = _miniReportRepository.GetMiniReportUserControl();
                if (miniReportUserControl != null)
                {
                    using (ABUtilsMiniReportParametersForm miniReportParametersForm = new ABUtilsMiniReportParametersForm(_miniReportRepository))
                    {
                        DialogResult dialogResult = miniReportParametersForm.ShowDialog();
                        if (dialogResult == DialogResult.OK)
                        {
                            parameters = miniReportParametersForm.GetParameters();
                        }
                        else
                        {
                            iscancelled = true;
                        }
                    }
                }

                bool isaborted = false;

                if (!iscancelled)
                {
                    //set running form
                    _miniReportRunningForm = new ABUtilsMiniReportRunningForm();

                    //event waiter
                    AutoResetEvent doneEvent = new AutoResetEvent(false);

                    //set the worker
                    _worker = new AbortableBackgroundWorker();
                    _worker.DoWork += new DoWorkEventHandler(
                        delegate (object sender, DoWorkEventArgs e)
                        {
                            try
                            {
                                if (!e.Cancel)
                                {
                                    ret = _miniReportRepository.Runner(sender, e);
                                }
                            }
                            catch (Exception ex)
                            {
                                if (!_worker.CancellationPending)
                                {
                                    ret = new ABUtilsMiniReportReturn()
                                    {
                                        exitStatus = ABUtilsMiniReportReturn.ExitStatus.Error,
                                        errors = new string[] {
                                            "MESSAGE        : " + ex.Message + Environment.NewLine +
                                            "SOURCE         : " + ex.Source + Environment.NewLine +
                                            "TARGETSITE     : " + ex.TargetSite + Environment.NewLine +
                                            "STACKTRACE     : " + Environment.NewLine + ex.StackTrace.ToString()
                                        },
                                        messages = new string[] { },
                                        retText = null,
                                        retDatatable = null,
                                        retFilename = null
                                    };
                                }
                            }
                            finally
                            {
                                doneEvent.Set();
                                iscancelled = e.Cancel;
                            }
                        });
                    _worker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(Worker_RunWorkerCompleted);
                    _worker.WorkerSupportsCancellation = true;

                    //run the worker
                    _worker.RunWorkerAsync(parameters);

                    //show running form
                    DialogResult dialogResultRunning = _miniReportRunningForm.ShowDialog();
                    if (dialogResultRunning == DialogResult.Abort)
                    {
                        StopRun(ref iscancelled, ref isaborted);
                    }

                    //wait for the worker to stop
                    doneEvent.WaitOne();
                }

                //check if is cancelled
                if (iscancelled || isaborted)
                {
                    ret = new ABUtilsMiniReportReturn()
                    {
                        exitStatus = ABUtilsMiniReportReturn.ExitStatus.Cancel,
                        errors = new string[] { },
                        messages = new string[] { },
                        retText = null,
                        retDatatable = null,
                        retFilename = null
                    };
                }
            }

            return ret;
        }

        /// <summary>
        /// On complete of running report
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (_miniReportRunningForm != null)
            {
                //close the running form
                try
                {
                    _miniReportRunningForm.Invoke((MethodInvoker)delegate ()
                    {
                        _miniReportRunningForm.Close();
                    });
                }
                catch { }
            }
            if (_isUI && _showAlertMessagesOnRunningComplete)
            {
                if (e.Cancelled)
                {
                    MessageBox.Show("Task Cancelled.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (e.Error != null)
                {
                    MessageBox.Show("Task ends with errors.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
