using NUnit.Framework;
using System;
using System.IO;
using System.Threading;

namespace AB.Utils.Installer.Test
{
    [TestFixture]
    public class ABUtilsInstallerTest
    {
        [Test]
        public void TestMethod1()
        {
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);

            if (File.Exists("SampleInstallFolder\\ConsoleApplicationTest-install.bat"))
                File.Delete("SampleInstallFolder\\ConsoleApplicationTest-install.bat");
            Assert.That(File.Exists("SampleInstallFolder\\ConsoleApplicationTest-install.bat"), Is.EqualTo(false));

            Assert.That(ABUtilsInstaller.HasUpdate("SampleInstallFolder\\ConsoleApplicationTest.exe", "SampleSourceFolder\\ConsoleApplicationTest.exe", "SampleSourceFolder\\ConsoleApplicationTest-install.bat"), Is.EqualTo(true));

            Assert.That(ABUtilsInstaller.DoUpdate("SampleInstallFolder\\ConsoleApplicationTest.exe", "SampleSourceFolder\\ConsoleApplicationTest.exe", "SampleSourceFolder\\ConsoleApplicationTest-install.bat", true), Is.EqualTo(true));
            Assert.That(File.Exists("SampleInstallFolder\\ConsoleApplicationTest-install.bat"), Is.EqualTo(true));

            if (File.Exists("SampleInstallFolder\\ConsoleApplicationTest-install.bat"))
                File.Delete("SampleInstallFolder\\ConsoleApplicationTest-install.bat");
        }

        private bool closerStartingRaised = false;
        private void CloserStarting()
        {
            closerStartingRaised = true;
            Console.WriteLine("Closing in 5 seconds...");
        }

        private bool closerAbortedRaised = false;
        private void CloserAborted()
        {
            closerAbortedRaised = true;
            Console.WriteLine("Closing aborted!");
        }

        [Test]
        public void TestMethod2()
        {
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);

            if (File.Exists("SampleCloserChecker-closerfile.txt"))
                File.Delete("SampleCloserChecker-closerfile.txt");

            ABUtilsInstaller.InitializeCloserChecker(CloserStarting, CloserAborted, "SampleCloserChecker-closerfile.txt", 20);
            for (int i = 0; i < 10; i++)
                Thread.Sleep(1000);

            Assert.That(closerStartingRaised, Is.EqualTo(false));
            Assert.That(closerAbortedRaised, Is.EqualTo(false));
            File.Create("SampleCloserChecker-closerfile.txt").Close();
            Thread.Sleep(7000);
            Assert.That(closerStartingRaised, Is.EqualTo(true));
            Assert.That(closerAbortedRaised, Is.EqualTo(false));

            if (File.Exists("SampleCloserChecker-closerfile.txt"))
                File.Delete("SampleCloserChecker-closerfile.txt");
            Thread.Sleep(5000);

            Assert.That(closerStartingRaised, Is.EqualTo(true));
            Assert.That(closerAbortedRaised, Is.EqualTo(true));
        }
    }
}
