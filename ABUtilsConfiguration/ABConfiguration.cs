#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Configuration;

namespace AB.Utils.Configuration
{
    public static class ABConfiguration
    {
        /// <summary>
        /// Read a value from the App Configuration file
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static string ReadValue(string name)
        {
            string value = "";
            value = ConfigurationManager.AppSettings[name];
            return value;
        }

        /// <summary>
        /// Write a value to the App Configuration file
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public static void WriteValue(string name, string value)
        {
            System.Configuration.Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            string t = config.AppSettings.Settings[name].Value;
            config.AppSettings.Settings[name].Value = value;
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }
    }
}
