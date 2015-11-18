using NUnit.Framework;
using System.IO;

namespace AB.Utils.Installer.Test
{
    [TestFixture]
    public class ABUtilsInstallerTest
    {
        [Test]
        public void TestMethod1()
        {
            if (File.Exists("SampleInstallFolder\\ConsoleApplicationTest-install.bat"))
                File.Delete("SampleInstallFolder\\ConsoleApplicationTest-install.bat");
            Assert.IsFalse(File.Exists("SampleInstallFolder\\ConsoleApplicationTest-install.bat"));

            Assert.IsTrue(ABUtilsInstaller.HasUpdate("SampleInstallFolder\\ConsoleApplicationTest.exe", "SampleSourceFolder\\ConsoleApplicationTest.exe", "SampleSourceFolder\\ConsoleApplicationTest-install.bat"));

            Assert.IsTrue(ABUtilsInstaller.DoUpdate("SampleInstallFolder\\ConsoleApplicationTest.exe", "SampleSourceFolder\\ConsoleApplicationTest.exe", "SampleSourceFolder\\ConsoleApplicationTest-install.bat", true));
            Assert.IsTrue(File.Exists("SampleInstallFolder\\ConsoleApplicationTest-install.bat"));

            if (File.Exists("SampleInstallFolder\\ConsoleApplicationTest-install.bat"))
                File.Delete("SampleInstallFolder\\ConsoleApplicationTest-install.bat");
        }
    }
}
