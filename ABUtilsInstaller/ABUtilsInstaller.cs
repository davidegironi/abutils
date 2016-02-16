#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Timers;

namespace AB.Utils.Installer
{
    public static class ABUtilsInstaller
    {
        /// <summary>
        /// CloserChecker fimed event handler trigger info
        /// </summary>
        private static bool CloserCheckerTimedEvent_trigged = false;

        /// <summary>
        /// CloserChecker timed event handler
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        /// <param name="closingStarting"></param>
        /// <param name="closingAborted"></param>
        /// <param name="closercheckerFilename"></param>
        /// <param name="closetimersec"></param>
        private static void CloserCheckerTimedEvent(object source, ElapsedEventArgs e, Action ClosingStarting, Action ClosingAborted, string closercheckerFilename, int closetimersec)
        {
            if (File.Exists(closercheckerFilename) && !CloserCheckerTimedEvent_trigged)
            {
                CloserCheckerTimedEvent_trigged = true;
                if (ClosingStarting != null)
                    ClosingStarting();
                bool abortClosing = false;
                for (int i = 0; i < closetimersec; i++)
                {
                    Thread.Sleep(1000);
                    if (!File.Exists(closercheckerFilename))
                    {
                        abortClosing = true;
                        break;
                    }
                }
                if (!abortClosing && File.Exists(closercheckerFilename))
                    Process.GetCurrentProcess().Kill();
                else
                    if (ClosingAborted != null)
                        ClosingAborted();
                CloserCheckerTimedEvent_trigged = false;
            }
        }

        /// <summary>
        /// Initialize a CloserChecker
        /// </summary>
        /// <param name="ClosingStarting"></param>
        /// <param name="ClosingAborted"></param>
        /// <param name="closercheckerFilename"></param>
        /// <param name="closetimersec"></param>
        /// <returns></returns>
        public static bool InitializeCloserChecker(Action ClosingStarting, Action ClosingAborted, string closercheckerFilename, int closetimersec)
        {
            bool ret = false;

            System.Timers.Timer timer = new System.Timers.Timer(3000);
            timer.Elapsed += new ElapsedEventHandler((sender, e) => CloserCheckerTimedEvent(sender, e, ClosingStarting, ClosingAborted, closercheckerFilename, closetimersec));
            timer.Enabled = true;

            return ret;
        }

        /// <summary>
        /// Check if the current filename has update available
        /// </summary>
        /// <param name="currentFilename"></param>
        /// <param name="updatedFilename"></param>
        /// <param name="installerFilename"></param>
        /// <returns></returns>
        public static bool HasUpdate(string currentFilename, string updatedFilename, string installerFilename)
        {
            bool ret = false;

            if (File.Exists(installerFilename) &&
                File.Exists(currentFilename) &&
                File.Exists(updatedFilename))
            {
                string currentAssemblyVersion = null;
                try
                {
                    currentAssemblyVersion = AssemblyName.GetAssemblyName(currentFilename).Version.ToString();
                }
                catch { }

                string updatedAssemblyVersion = null;
                try
                {
                    updatedAssemblyVersion = AssemblyName.GetAssemblyName(updatedFilename).Version.ToString();
                }
                catch { }

                if (!String.IsNullOrEmpty(currentAssemblyVersion) && !String.IsNullOrEmpty(updatedAssemblyVersion))
                {
                    if (currentAssemblyVersion != updatedAssemblyVersion)
                    {
                        ret = true;
                    }
                }
            }

            return ret;
        }

        /// <summary>
        /// Do update
        /// </summary>
        /// <param name="currentFilename"></param>
        /// <param name="updatedFilename"></param>
        /// <param name="installerFilename"></param>
        /// <param name="waitForExit"></param>
        /// <returns></returns>
        public static bool DoUpdate(string currentFilename, string updatedFilename, string installerFilename, bool waitForExit)
        {
            bool ret = false;

            if (File.Exists(installerFilename) &&
                File.Exists(currentFilename) &&
                File.Exists(updatedFilename))
            {
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.CreateNoWindow = false;
                startInfo.UseShellExecute = true;
                startInfo.FileName = Path.GetFileName(installerFilename);
                startInfo.WindowStyle = ProcessWindowStyle.Normal;
                startInfo.Arguments = "";
                startInfo.WorkingDirectory = new FileInfo(Path.GetFullPath(installerFilename)).Directory.ToString();
                try
                {
                    if (waitForExit)
                    {
                        using (Process process = Process.Start(startInfo))
                        {
                            process.WaitForExit();
                        }
                    }
                    else
                    {
                        Process process = Process.Start(startInfo);
                    }
                    ret = true;
                }
                catch
                { }
            }

            return ret;
        }
    }
}
