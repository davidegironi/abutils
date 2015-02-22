#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Configuration;
using System.Linq;
using System.Reflection;

namespace AB.Utils.Configuration
{
    public abstract class ABAppConfig : IDisposable
    {
        public static ABAppConfig UseAppConfig(string path)
        {
            return new ABUseAppConfig(path);
        }

        public abstract void Dispose();

        private class ABUseAppConfig : ABAppConfig
        {
            private readonly string oldConfig = AppDomain.CurrentDomain.GetData("APP_CONFIG_FILE").ToString();

            private bool disposedValue;

            /// <summary>
            /// Load and use an app configuration
            /// </summary>
            /// <param name="path"></param>
            public ABUseAppConfig(string path)
            {
                AppDomain.CurrentDomain.SetData("APP_CONFIG_FILE", path);
                ResetConfigMechanism();
            }

            public override void Dispose()
            {
                if (!disposedValue)
                {
                    AppDomain.CurrentDomain.SetData("APP_CONFIG_FILE", oldConfig);
                    ResetConfigMechanism();


                    disposedValue = true;
                }
                GC.SuppressFinalize(this);
            }

            private static void ResetConfigMechanism()
            {
                typeof(ConfigurationManager).GetField("s_initState", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, 0);
                typeof(ConfigurationManager).GetField("s_configSystem", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, null);
                typeof(ConfigurationManager).Assembly.GetTypes().Where(x => x.FullName == "System.Configuration.ClientConfigPaths").First().GetField("s_current", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, null);
            }
        }
    }
}
