#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace AB.Utils.Archiver
{
    public class ABUtilsArchiver
    {
        /// <summary>
        /// Build a random string of a given size
        /// </summary>
        /// <param name="size"></param>
        /// <returns></returns>
        private static string BuildRandomString(int size)
        {
            Random r = new Random();
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < size; i++)
            {
                //26 letters in the alfabet, ascii + 65 for the capital letters
                builder.Append(Convert.ToChar(Convert.ToInt32(Math.Floor(26 * r.NextDouble() + 65))));
            }
            return builder.ToString();
        }

        /// <summary>
        /// Find a random filename that does not exists on a folder
        /// </summary>
        /// <param name="folder"></param>
        /// <param name="prefix"></param>
        /// <param name="extension"></param>
        /// <returns></returns>
        private static string FindRandomFileName(string folder, string prefix, string extension)
        {
            string filename = null;
            int tries = 0;
            do
            {
                filename = folder + "\\" + prefix + "_" + String.Format("{0:yyyyMMdd-HHmm}", DateTime.Now) + "-" + BuildRandomString(12) + "." + extension;
                tries++;
            } while (File.Exists(filename) || tries < 100);
            return filename;
        }

        /// <summary>
        /// Get files older than a date
        /// </summary>
        /// <param name="inputFolder"></param>
        /// <param name="date"></param>
        /// <param name="searchPattern"></param>
        /// <returns></returns>
        public static IList<string> GetFilesOlderThan(string inputFolder, DateTime date, string searchPattern)
        {
            List<string> filesToArchive = new List<string>();

            string[] files = new string[0];
            if (String.IsNullOrEmpty(searchPattern))
            {
                files = Directory.GetFiles(inputFolder);
            }
            else
            {
                files = Directory.GetFiles(inputFolder, searchPattern);
            }
            foreach (string fis in files)
            {
                FileInfo fi = new FileInfo(fis);
                if (fi.LastWriteTime < date)
                {
                    filesToArchive.Add(fis);
                }
            }

            return filesToArchive;
        }

        /// <summary>
        /// Get files older than a date
        /// </summary>
        /// <param name="inputFolder"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public static IList<string> GetFilesOlderThan(string inputFolder, DateTime date)
        {
            return GetFilesOlderThan(inputFolder, date, null);
        }

        /// <summary>
        /// Get files between dates
        /// </summary>
        /// <param name="inputFolder"></param>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="searchPattern"></param>
        /// <returns></returns>
        public static IList<string> GetFilesBetween(string inputFolder, DateTime from, DateTime to, string searchPattern)
        {
            List<string> filesToArchive = new List<string>();

            string[] files = new string[0];
            if (String.IsNullOrEmpty(searchPattern))
            {
                files = Directory.GetFiles(inputFolder);
            }
            else
            {
                files = Directory.GetFiles(inputFolder, searchPattern);
            }
            foreach (string fis in files)
            {
                FileInfo fi = new FileInfo(fis);
                if (fi.LastWriteTime >= from && fi.LastWriteTime <= to)
                {
                    filesToArchive.Add(fis);
                }
            }

            return filesToArchive;
        }

        /// <summary>
        /// Get files between dates
        /// </summary>
        /// <param name="inputFolder"></param>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        public static IList<string> GetFilesBetween(string inputFolder, DateTime from, DateTime to)
        {
            return GetFilesBetween(inputFolder, from, to, null);
        }

        /// <summary>
        /// Archive files between two dates
        /// </summary>
        /// <param name="prefix"></param>
        /// <param name="inputFolder"></param>
        /// <param name="outputFolder"></param>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="searchPattern"></param>
        /// <param name="messages"></param>
        /// <param name="errors"></param>
        public static void ArchiveFilesBetween(string prefix, string inputFolder, string outputFolder, DateTime from, DateTime to, string searchPattern, ref string[] messages, ref string[] errors)
        {
            List<string> filesToArchive = GetFilesBetween(inputFolder, from, to, searchPattern).ToList();
            ArchiveFiles(prefix, outputFolder, filesToArchive, ref messages, ref errors);
        }

        /// <summary>
        /// Archive files between two dates
        /// </summary>
        /// <param name="prefix"></param>
        /// <param name="inputFolder"></param>
        /// <param name="outputFolder"></param>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="messages"></param>
        /// <param name="errors"></param>
        public static void ArchiveFilesBetween(string prefix, string inputFolder, string outputFolder, DateTime from, DateTime to, ref string[] messages, ref string[] errors)
        {
            List<string> filesToArchive = GetFilesBetween(inputFolder, from, to).ToList();
            ArchiveFiles(prefix, outputFolder, filesToArchive, ref messages, ref errors);
        }

        /// <summary>
        /// Archive files older than a specific date
        /// </summary>
        /// <param name="prefix"></param>
        /// <param name="inputFolder"></param>
        /// <param name="outputFolder"></param>
        /// <param name="date"></param>
        /// <param name="searchPattern"></param>
        /// <param name="messages"></param>
        /// <param name="errors"></param>
        public static void ArchiveFileOlderThan(string prefix, string inputFolder, string outputFolder, DateTime date, string searchPattern, ref string[] messages, ref string[] errors)
        {
            List<string> filesToArchive = GetFilesOlderThan(inputFolder, date, searchPattern).ToList();
            ArchiveFiles(prefix, outputFolder, filesToArchive, ref messages, ref errors);
        }

        /// <summary>
        /// Archive files older than a specific date
        /// </summary>
        /// <param name="prefix"></param>
        /// <param name="inputFolder"></param>
        /// <param name="outputFolder"></param>
        /// <param name="date"></param>
        /// <param name="messages"></param>
        /// <param name="errors"></param>
        public static void ArchiveFileOlderThan(string prefix, string inputFolder, string outputFolder, DateTime date, ref string[] messages, ref string[] errors)
        {
            List<string> filesToArchive = GetFilesOlderThan(inputFolder, date).ToList();
            ArchiveFiles(prefix, outputFolder, filesToArchive, ref messages, ref errors);
        }

        /// <summary>
        /// Archive a given file list
        /// </summary>
        /// <param name="prefix"></param>
        /// <param name="outputFolder"></param>
        /// <param name="filesToArchive"></param>
        /// <param name="messages"></param>
        /// <param name="errors"></param>
        public static void ArchiveFiles(string prefix, string outputFolder, List<string> filesToArchive, ref string[] messages, ref string[] errors)
        {
            messages = new string[] { };
            errors = new string[] { };

            if (filesToArchive.Count > 0)
            {
                //build a new file, and copy it to outputfolder, then delete the original file
                string zipname = FindRandomFileName(outputFolder, prefix, "zip");
                if (String.IsNullOrEmpty(zipname))
                {
                    errors = errors.Concat(new string[] { "Error building a valid filename for new archive file." }).ToArray();
                    return;
                }

                // Build the ZIP file using the .NET Framework compression APIs.
                List<string> archivedFiles = new List<string>();
                try
                {
                    using (FileStream zipStream = new FileStream(zipname, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
                    using (ZipArchive zip = new ZipArchive(zipStream, ZipArchiveMode.Create))
                    {
                        foreach (string fileToArchive in filesToArchive)
                        {
                            try
                            {
                                zip.CreateEntryFromFile(fileToArchive, Path.GetFileName(fileToArchive), CompressionLevel.Optimal);
                                archivedFiles.Add(fileToArchive);
                            }
                            catch
                            {
                                errors = errors.Concat(new string[] { "Error adding file \"" + fileToArchive + "\"to archive." }).ToArray();
                            }
                        }
                    }
                }
                catch
                {
                    errors = errors.Concat(new string[] { "Error saving archive file \"" + zipname + "\"." }).ToArray();
                    return;
                }

                messages = messages.Concat(new string[] { "Archive file \"" + zipname + "\" created." }).ToArray();

                // Delete only files that were successfully added to the archive.
                foreach (string fileToArchive in archivedFiles)
                {
                    try
                    {
                        File.Delete(fileToArchive);
                        messages = messages.Concat(new string[] { "Successful delete file \"" + fileToArchive + "\"." }).ToArray();
                    }
                    catch
                    {
                        errors = errors.Concat(new string[] { "Error deletein file \"" + fileToArchive + "\"." }).ToArray();
                    }
                }
            }
        }
    }
}
