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

namespace AB.Utils.Installer
{
    public static class ABUtilsInstaller
    {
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

            if (new FileInfo(installerFilename).Exists &&
                new FileInfo(currentFilename).Exists &&
                new FileInfo(updatedFilename).Exists)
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

            if (new FileInfo(installerFilename).Exists &&
                new FileInfo(currentFilename).Exists &&
                new FileInfo(updatedFilename).Exists)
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
